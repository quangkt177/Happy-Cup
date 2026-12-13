(() => {
    'use strict';
    const status = document.getElementById('ez-connection');
    if (!status) return;
    if (!window.signalR) {
        status.textContent = 'Chưa tải được cập nhật trực tiếp. Bạn có thể tải lại trang.';
        return;
    }
    const labels = {
        PENDING: 'Chờ xác nhận', CONFIRMED: 'Đã xác nhận', PREPARING: 'Đang pha chế',
        READY_FOR_PICKUP: 'Sẵn sàng nhận tại quầy', READY_FOR_DELIVERY: 'Sẵn sàng giao',
        ASSIGNED: 'Đã phân công giao hàng', DELIVERING: 'Đang giao hàng',
        COMPLETED: 'Hoàn thành', DELIVERY_FAILED: 'Giao hàng thất bại'
    };
    const connection = new signalR.HubConnectionBuilder().withUrl('/hubs/orders')
        .withAutomaticReconnect([0, 2000, 5000, 10000, 30000]).build();
    let refreshing = false;
    let pending = false;
    let retryTimer;
    let refreshTimer;
    let stopped = false;
    const recent = new Map();
    const live = status.dataset.liveOrders === 'true';
    const setStatus = (state, message) => {
        status.dataset.state = state;
        status.textContent = message;
    };
    // Fetch only the current authorized page. No order data endpoint is exposed publicly.
    async function refreshOrders() {
        if (!live || refreshing || !pending || document.hidden) return;
        const main = document.getElementById('main-content');
        if (!main) return;
        // Never erase form edits, an open dialog, or an active submission.
        if ((main.contains(document.activeElement) && document.activeElement.matches('input,textarea,select,button')) ||
            main.dataset.dirty === 'true' || document.querySelector('.modal.show')) {
            document.getElementById('ez-refresh').hidden = false;
            return;
        }
        refreshing = true;
        pending = false;
        try {
            const response = await fetch(location.href, { headers: { 'X-EZ-Live': '1' }, cache: 'no-store' });
            if (!response.ok || response.redirected) throw new Error('Page no longer available');
            const doc = new DOMParser().parseFromString(await response.text(), 'text/html');
            const fresh = doc.getElementById('main-content');
            // Screens with inline scripts may require initialization: use the explicit reload button there.
            if (!fresh || fresh.querySelector('script')) throw new Error('Full reload required');
            const filters = ['orderSearch', 'statusFilter'].map(id => [id, document.getElementById(id)?.value]);
            main.replaceChildren(...Array.from(fresh.childNodes));
            for (const [id, value] of filters) {
                const input = document.getElementById(id);
                if (input && value !== undefined) input.value = value;
            }
            window.ezFilterOrders?.();
            document.getElementById('ez-refresh').hidden = true;
        } catch {
            pending = true;
            document.getElementById('ez-refresh').hidden = false;
        } finally {
            refreshing = false;
            if (pending) clearTimeout(refreshTimer);
        }
    }
    function scheduleRefresh() {
        pending = true;
        clearTimeout(refreshTimer);
        refreshTimer = setTimeout(refreshOrders, 400);
    }
    document.addEventListener('input', event => {
        const main = document.getElementById('main-content');
        if (main?.contains(event.target) && event.target.closest('form')) main.dataset.dirty = 'true';
    });
    document.addEventListener('visibilitychange', () => {
        if (!document.hidden) refreshOrders();
    });
    document.addEventListener('focusout', () => {
        if (pending) {
            clearTimeout(refreshTimer);
            refreshTimer = setTimeout(refreshOrders, 400);
        }
    });
    document.getElementById('ez-refresh').addEventListener('click', () => location.reload());
    connection.on('OrderChanged', event => {
        const fingerprint = `${event.orderStatus}:${event.paymentStatus}`;
        if (recent.get(event.orderId) === fingerprint) return;
        recent.set(event.orderId, fingerprint);
        if (recent.size > 100) recent.delete(recent.keys().next().value);
        const text = `Đơn #${event.orderId}: ${labels[event.orderStatus] || event.orderStatus}. ${event.paymentStatus === 'PAID' ? 'Đã thanh toán' : 'Chưa thanh toán'}.`;
        window.ezNotify?.(text);
        window.dispatchEvent(new CustomEvent('ez:order-changed', { detail: event }));
        scheduleRefresh();
    });
    connection.onreconnecting(() => setStatus('reconnecting', 'Mất kết nối. Đang kết nối lại…'));
    connection.onreconnected(() => {
        setStatus('connected', '● Cập nhật đơn hàng trực tiếp');
        recent.clear();
        scheduleRefresh();
    });
    async function start() {
        if (stopped) return;
        try {
            await connection.start();
            setStatus('connected', '● Cập nhật đơn hàng trực tiếp');
            scheduleRefresh();
        } catch {
            setStatus('offline', 'Chưa kết nối trực tiếp. Đang thử lại…');
            if (!stopped) retryTimer = setTimeout(start, 30000);
        }
    }
    connection.onclose(() => {
        setStatus('offline', 'Kết nối đã ngắt. Đang thử lại…');
        if (!stopped) retryTimer = setTimeout(start, 30000);
    });
    window.addEventListener('pagehide', () => {
        stopped = true;
        clearTimeout(retryTimer);
        clearTimeout(refreshTimer);
        connection.stop();
    });
    start();
})();
