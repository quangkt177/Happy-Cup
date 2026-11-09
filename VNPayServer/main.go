package main

import (
	"crypto/hmac"
	"crypto/rand"
	"crypto/sha512"
	"encoding/hex"
	"encoding/json"
	"html/template"
	"io"
	"log"
	"net/http"
	"net/url"
	"os"
	"sort"
	"strconv"
	"strings"
	"sync"
	"time"

	qrcode "github.com/skip2/go-qrcode"
)

var (
	tmnCode    = env("TMN_CODE", "DEMO_TMN")
	hashSecret = env("HASH_SECRET", "DEMO_SECRET")
	publicURL  = strings.TrimRight(env("PUBLIC_URL", "http://pay.congthanh.name.vn"), "/")
	ipnURL     = env("IPN_URL", "") // vd: https://web-cua-ban/Payment/VNPAYIpn (để trống nếu web chạy localhost)
	verifySig  = env("VERIFY_SIG", "true") == "true"
	listen     = env("LISTEN", ":31416")
	ict        = time.FixedZone("ICT", 7*3600)
)

func env(k, d string) string {
	if v := os.Getenv(k); v != "" {
		return v
	}
	return d
}

type Txn struct {
	Ref, Token, Info, ReturnURL, RawAmount string
	Amount                                 int64
	Status                                 string // PENDING | SUCCESS | FAILED
	ResultURL                              string
	Created                                time.Time
}

var (
	mu   sync.Mutex
	txns = map[string]*Txn{}
)

// ---------- chữ ký (giống thuật toán VNPAY) ----------

func sign(p map[string]string) string {
	keys := make([]string, 0, len(p))
	for k, v := range p {
		if k == "vnp_SecureHash" || k == "vnp_SecureHashType" || v == "" {
			continue
		}
		keys = append(keys, k)
	}
	sort.Strings(keys)
	parts := make([]string, 0, len(keys))
	for _, k := range keys {
		parts = append(parts, k+"="+url.QueryEscape(p[k]))
	}
	m := hmac.New(sha512.New, []byte(hashSecret))
	m.Write([]byte(strings.Join(parts, "&")))
	return hex.EncodeToString(m.Sum(nil))
}

func buildQuery(p map[string]string) string {
	keys := make([]string, 0, len(p))
	for k := range p {
		keys = append(keys, k)
	}
	sort.Strings(keys)
	parts := make([]string, 0, len(keys)+1)
	for _, k := range keys {
		parts = append(parts, k+"="+url.QueryEscape(p[k]))
	}
	parts = append(parts, "vnp_SecureHash="+sign(p))
	return strings.Join(parts, "&")
}

func resultParams(t *Txn, ok bool) map[string]string {
	code, st := "00", "00"
	if !ok {
		code, st = "24", "02" // 24 = khách huỷ giao dịch
	}
	return map[string]string{
		"vnp_Amount":            t.RawAmount,
		"vnp_BankCode":          "NCB",
		"vnp_BankTranNo":        "FAKE" + strconv.FormatInt(time.Now().UnixNano()%1e9, 10),
		"vnp_CardType":          "ATM",
		"vnp_OrderInfo":         t.Info,
		"vnp_PayDate":           time.Now().In(ict).Format("20060102150405"),
		"vnp_ResponseCode":      code,
		"vnp_TmnCode":           tmnCode,
		"vnp_TransactionNo":     strconv.FormatInt(time.Now().Unix()%1e8, 10),
		"vnp_TransactionStatus": st,
		"vnp_TxnRef":            t.Ref,
	}
}

func randToken() string {
	b := make([]byte, 12)
	rand.Read(b)
	return hex.EncodeToString(b)
}

// ---------- handlers ----------

func vpcpay(w http.ResponseWriter, r *http.Request) {
	q := r.URL.Query()
	p := map[string]string{}
	for k := range q {
		p[k] = q.Get(k)
	}
	if verifySig && !strings.EqualFold(sign(p), p["vnp_SecureHash"]) {
		log.Printf("sai chữ ký. Chuỗi nhận được: %s", r.URL.RawQuery)
		http.Error(w, "Sai chữ ký (vnp_SecureHash) / Invalid signature", 400)
		return
	}
	if p["vnp_TmnCode"] != tmnCode {
		http.Error(w, "Sai vnp_TmnCode", 400)
		return
	}
	ref := p["vnp_TxnRef"]
	if ref == "" {
		http.Error(w, "Thiếu vnp_TxnRef", 400)
		return
	}
	amt, _ := strconv.ParseInt(p["vnp_Amount"], 10, 64)

	mu.Lock()
	t, ok := txns[ref]
	if !ok || t.Status != "PENDING" {
		t = &Txn{Ref: ref, Token: randToken(), Info: p["vnp_OrderInfo"], ReturnURL: p["vnp_ReturnUrl"],
			RawAmount: p["vnp_Amount"], Amount: amt / 100, Status: "PENDING", Created: time.Now()}
		txns[ref] = t
	}
	mu.Unlock()
	log.Printf("confirm link: %s/pay/confirm?token=%s", publicURL, t.Token)
	payPage.Execute(w, map[string]any{"T": t, "Amount": money(t.Amount)})
}

func money(n int64) string {
	s := strconv.FormatInt(n, 10)
	var out []byte
	for i, c := range []byte(s) {
		if i > 0 && (len(s)-i)%3 == 0 {
			out = append(out, '.')
		}
		out = append(out, c)
	}
	return string(out)
}

func getByRef(ref string) *Txn {
	mu.Lock()
	defer mu.Unlock()
	return txns[ref]
}

func qr(w http.ResponseWriter, r *http.Request) {
	t := getByRef(r.URL.Query().Get("ref"))
	if t == nil {
		http.NotFound(w, r)
		return
	}
	png, err := qrcode.Encode(publicURL+"/pay/confirm?token="+t.Token, qrcode.Medium, 320)
	if err != nil {
		http.Error(w, err.Error(), 500)
		return
	}
	w.Header().Set("Content-Type", "image/png")
	w.Header().Set("Cache-Control", "no-store")
	w.Write(png)
}

func status(w http.ResponseWriter, r *http.Request) {
	mu.Lock()
	t := txns[r.URL.Query().Get("ref")]
	var resp = map[string]string{"status": "NOTFOUND"}
	if t != nil {
		resp = map[string]string{"status": t.Status, "url": t.ResultURL}
	}
	mu.Unlock()
	w.Header().Set("Content-Type", "application/json")
	w.Header().Set("Cache-Control", "no-store")
	json.NewEncoder(w).Encode(resp)
}

func byToken(tok string) *Txn {
	mu.Lock()
	defer mu.Unlock()
	for _, t := range txns {
		if t.Token == tok {
			return t
		}
	}
	return nil
}

func confirm(w http.ResponseWriter, r *http.Request) {
	tok := r.FormValue("token")
	t := byToken(tok)
	if t == nil {
		http.Error(w, "Giao dịch không tồn tại hoặc đã hết hạn", 404)
		return
	}
	if r.Method == http.MethodPost {
		ok := r.FormValue("action") == "ok"
		mu.Lock()
		if t.Status == "PENDING" {
			p := resultParams(t, ok)
			sep := "?"
			if strings.Contains(t.ReturnURL, "?") {
				sep = "&"
			}
			q := buildQuery(p)
			t.ResultURL = t.ReturnURL + sep + q
			if ok {
				t.Status = "SUCCESS"
			} else {
				t.Status = "FAILED"
			}
			if ipnURL != "" {
				go callIPN(q)
			}
		}
		mu.Unlock()
	}
	mu.Lock()
	st := t.Status
	mu.Unlock()
	confirmPage.Execute(w, map[string]any{"T": t, "Amount": money(t.Amount), "Status": st})
}

func callIPN(q string) {
	sep := "?"
	if strings.Contains(ipnURL, "?") {
		sep = "&"
	}
	c := http.Client{Timeout: 10 * time.Second}
	resp, err := c.Get(ipnURL + sep + q)
	if err != nil {
		log.Println("IPN lỗi:", err)
		return
	}
	defer resp.Body.Close()
	b, _ := io.ReadAll(resp.Body)
	log.Printf("IPN -> %d %s", resp.StatusCode, string(b))
}

func main() {
	// dọn giao dịch cũ > 1 giờ
	go func() {
		for range time.Tick(10 * time.Minute) {
			mu.Lock()
			for k, t := range txns {
				if time.Since(t.Created) > time.Hour {
					delete(txns, k)
				}
			}
			mu.Unlock()
		}
	}()
	http.HandleFunc("/paymentv2/vpcpay.html", vpcpay)
	http.HandleFunc("/qr", qr)
	http.HandleFunc("/status", status)
	http.HandleFunc("/pay/confirm", confirm)
	http.HandleFunc("/healthz", func(w http.ResponseWriter, _ *http.Request) { w.Write([]byte("ok")) })
	log.Printf("VNGAY chạy %s | public=%s | ipn=%q", listen, publicURL, ipnURL)
	log.Fatal(http.ListenAndServe(listen, nil))
}

// ---------- giao diện ----------

const css = `<meta name=viewport content="width=device-width,initial-scale=1"><style>
body{font-family:system-ui,sans-serif;background:#f3f4f6;display:flex;justify-content:center;padding:24px}
.c{background:#fff;border-radius:12px;padding:24px;max-width:380px;width:100%;box-shadow:0 2px 12px #0002;text-align:center}
.a{font-size:28px;font-weight:700;color:#005baa;margin:8px 0}.m{color:#666;font-size:14px}
button{font-size:16px;padding:12px 20px;border:0;border-radius:8px;margin:6px;cursor:pointer;width:90%}
.ok{background:#16a34a;color:#fff}.no{background:#e5e7eb}
</style>`

var payPage = template.Must(template.New("p").Parse(`<!doctype html><html><head><meta charset=utf-8><title>VNGAY</title>` + css + `</head><body><div class=c>
<h3>Cổng thanh toán VNGAY</h3>
<div class=m>Đơn hàng {{.T.Ref}}</div><div class=m>{{.T.Info}}</div>
<div class=a>{{.Amount}} ₫</div>
<img src="/qr?ref={{.T.Ref}}" width=260 height=260 alt=QR>
<p class=m>Dùng điện thoại quét mã QR để thanh toán</p><p id=s class=m>Đang chờ thanh toán…</p>
</div><script>
const ref={{.T.Ref}};
(function poll(){fetch('/status?ref='+encodeURIComponent(ref)).then(r=>r.json()).then(d=>{
 if(d.status==='SUCCESS'||d.status==='FAILED'){document.getElementById('s').textContent='Đang chuyển về cửa hàng…';location.href=d.url;}
 else setTimeout(poll,1500)}).catch(()=>setTimeout(poll,3000))})();
</script></body></html>`))

var confirmPage = template.Must(template.New("c").Parse(`<!doctype html><html><head><meta charset=utf-8><title>Xác nhận</title>` + css + `</head><body><div class=c>
<h3>VNGAY – Xác nhận thanh toán</h3><div class=m>Đơn {{.T.Ref}} · {{.T.Info}}</div><div class=a>{{.Amount}} ₫</div>
{{if eq .Status "PENDING"}}
<form method=post><input type=hidden name=token value="{{.T.Token}}">
<button class=ok name=action value=ok>Xác nhận chuyển tiền</button>
<button class=no name=action value=cancel>Huỷ</button></form>
{{else if eq .Status "SUCCESS"}}<h2 style="color:#16a34a">✔ Đã thanh toán</h2><p class=m>Bạn có thể quay lại máy tính.</p>
{{else}}<h2 style="color:#dc2626">✘ Đã huỷ</h2>{{end}}
</div></body></html>`))
