(() => {
    const card = document.querySelector('[data-status-url]');
    const statusElement = document.getElementById('statementPaymentStatus');
    if (!card || !statusElement || card.dataset.paymentStatus !== 'Pending') return;

    const refresh = async () => {
        try {
            const response = await fetch(card.dataset.statusUrl, { credentials: 'same-origin' });
            if (!response.ok) return;
            const payment = await response.json();
            statusElement.textContent = payment.message || `Payment status: ${payment.status}`;
            statusElement.className = `alert ${payment.status === 'Paid' ? 'alert-success' : payment.status === 'Failed' ? 'alert-danger' : 'alert-info'}`;
            const receipt = document.getElementById('statementReceipt');
            if (receipt) receipt.textContent = payment.receipt ? `M-Pesa receipt: ${payment.receipt}` : '';
            if (payment.status === 'Paid' || payment.status === 'Failed') window.location.reload();
        } catch {
            statusElement.textContent = 'Unable to refresh payment status. You can try again shortly.';
        }
    };

    window.setInterval(refresh, 5000);
})();
