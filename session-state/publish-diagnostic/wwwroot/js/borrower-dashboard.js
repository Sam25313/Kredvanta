(function () {
    var productSelect = document.getElementById("calculatorProduct");
    var amountInput = document.getElementById("calculatorAmount");
    var termInput = document.getElementById("calculatorTerm");
    var installmentOutput = document.getElementById("calculatorInstallment");
    var totalOutput = document.getElementById("calculatorTotal");

    if (!productSelect || !amountInput || !termInput || !installmentOutput || !totalOutput) return;

    function updateEstimate() {
        var selectedProduct = productSelect.options[productSelect.selectedIndex];
        var principal = Number(amountInput.value);
        var periods = Number(termInput.value);
        var annualRate = Number(selectedProduct.dataset.rate);
        var frequency = selectedProduct.dataset.frequency;
        var method = selectedProduct.dataset.method;
        var periodsPerYear = frequency === "Weekly" ? 52 : frequency === "BiWeekly" ? 26 : 12;
        var minTerm = Number(selectedProduct.dataset.minTerm);
        var maxTerm = Number(selectedProduct.dataset.maxTerm);

        var minAmount = Number(selectedProduct.dataset.minAmount);
        var maxAmount = Number(selectedProduct.dataset.maxAmount);
        termInput.min = String(minTerm);
        termInput.max = String(maxTerm);
        amountInput.min = String(minAmount || 1);
        amountInput.max = String(maxAmount || "");

        if (!amountInput.value && minAmount > 0) amountInput.value = String(minAmount);
        if (!termInput.value || periods < minTerm || periods > maxTerm) termInput.value = String(minTerm);
        principal = Number(amountInput.value);
        periods = Number(termInput.value);

        if (!Number.isFinite(principal) || principal < minAmount || principal > maxAmount || !Number.isInteger(periods) || periods < minTerm || periods > maxTerm || !Number.isFinite(annualRate) || annualRate < 0) {
            installmentOutput.textContent = "Enter a valid amount and term";
            totalOutput.textContent = "-";
            return;
        }

        var totalRepayable;
        if (method === "Flat") {
            totalRepayable = principal * (1 + annualRate / 100 * periods / periodsPerYear);
        } else {
            var periodicRate = annualRate / periodsPerYear / 100;
            var payment = periodicRate === 0
                ? principal / periods
                : principal * periodicRate * Math.pow(1 + periodicRate, periods) / (Math.pow(1 + periodicRate, periods) - 1);
            totalRepayable = payment * periods;
        }

        var estimatedInstallment = totalRepayable / periods;
        var formatMoney = function (value) {
            return "KES " + value.toLocaleString("en-KE", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
        };
        installmentOutput.textContent = formatMoney(estimatedInstallment) + " / " + frequency;
        totalOutput.textContent = formatMoney(totalRepayable);
    }

    [productSelect, amountInput, termInput].forEach(function (element) {
        element.addEventListener("input", updateEstimate);
        element.addEventListener("change", updateEstimate);
    });

    updateEstimate();
})();
