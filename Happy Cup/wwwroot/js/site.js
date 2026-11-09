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
