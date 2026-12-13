// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Cập nhật số lượng giỏ hàng trên tất cả badge
window.updateCartBadge = function (count) {
    if (count !== undefined && count !== null) {
        document.querySelectorAll('.cart-badge').forEach(function (el) {
            el.textContent = count;
        });
        return;
    }

    fetch('/Cart/Count')
        .then(function (res) {
            if (!res.ok) throw new Error('Network error');
            return res.json();
        })
        .then(function (data) {
            if (data && typeof data.count === 'number') {
                document.querySelectorAll('.cart-badge').forEach(function (el) {
                    el.textContent = data.count;
                });
            }
        })
        .catch(function (err) {
            console.debug('Lỗi lấy số lượng giỏ hàng:', err);
        });
};

document.addEventListener('DOMContentLoaded', function () {
    // Đảm bảo số lượng giỏ hàng trên badge luôn đồng bộ
    window.updateCartBadge();
});

window.ezNotify = function (message) {
    const notice = document.getElementById('ez-notice');
    const text = document.getElementById('ez-notice-message');
    if (!notice || !text) return;
    text.textContent = message;
    notice.hidden = false;
};

window.ezFilterOrders = function () {
    const search = document.getElementById('orderSearch');
    const status = document.getElementById('statusFilter');
    if (!search || !status) return;
    const keyword = search.value.toLowerCase().trim();
    document.querySelectorAll('#ordersTable tr').forEach(row => {
        row.hidden = !(row.dataset.code || '').toLowerCase().includes(keyword) ||
            Boolean(status.value && row.dataset.status !== status.value);
    });
};
['input', 'change'].forEach(name => document.addEventListener(name, event => {
    if (event.target.matches('#orderSearch, #statusFilter')) window.ezFilterOrders();
}));

document.addEventListener('click', async function (event) {
    if (event.target.closest('#ez-dismiss')) {
        document.getElementById('ez-notice').hidden = true;
        return;
    }
    const button = event.target.closest('[data-copy-voucher]');
    if (!button) return;
    const code = button.dataset.copyVoucher;
    try {
        await navigator.clipboard.writeText(code);
        window.ezNotify('Đã sao chép mã ' + code + '. Áp dụng tại bước thanh toán.');
    } catch {
        window.ezNotify('Mã ưu đãi: ' + code + '. Bạn có thể nhập mã này tại bước thanh toán.');
    }
});
