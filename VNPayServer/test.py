import hmac, hashlib, sys, time
import urllib.parse as u

BASE   = "https://pay.congthanh.name.vn/paymentv2/vpcpay.html"
TMN    = "DEMO_TMN"
SECRET = "DEMO_SECRET"
RETURN = "https://example.com/return"   # chỉ cần xem tham số trên thanh địa chỉ

def sign(p):
    s = "&".join(f"{k}={u.quote_plus(str(v))}"
                 for k, v in sorted(p.items())
                 if v and k not in ("vnp_SecureHash", "vnp_SecureHashType"))
    return hmac.new(SECRET.encode(), s.encode(), hashlib.sha512).hexdigest()

def create():
    ref = str(int(time.time()))
    p = {
        "vnp_Version": "2.1.0", "vnp_Command": "pay", "vnp_TmnCode": TMN,
        "vnp_Amount": str(150000 * 100), "vnp_CurrCode": "VND",
        "vnp_CreateDate": time.strftime("%Y%m%d%H%M%S"),
        "vnp_IpAddr": "127.0.0.1", "vnp_Locale": "vn",
        "vnp_OrderInfo": "Thanh toan don hang " + ref, "vnp_OrderType": "other",
        "vnp_ReturnUrl": RETURN, "vnp_TxnRef": ref,
    }
    q = "&".join(f"{k}={u.quote_plus(v)}" for k, v in sorted(p.items()))
    print(f"{BASE}?{q}&vnp_SecureHash={sign(p)}")

def verify(url):
    q = dict(u.parse_qsl(u.urlparse(url).query))
    ok = sign(q).lower() == q.get("vnp_SecureHash", "").lower()
    print("Chữ ký:", "HỢP LỆ" if ok else "SAI")
    print("ResponseCode:", q.get("vnp_ResponseCode"), "| TxnRef:", q.get("vnp_TxnRef"),
          "| Amount:", q.get("vnp_Amount"))

if len(sys.argv) > 2 and sys.argv[1] == "verify":
    verify(sys.argv[2])
else:
    create()