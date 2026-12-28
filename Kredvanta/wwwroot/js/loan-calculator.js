(() => {
    const page = document.querySelector(".loan-calculator-page");
    const form = document.getElementById("loanCalculatorForm");
    if (!page || !form) return;

    const productInput = document.getElementById("productId");
    const amountInput = document.getElementById("loanAmount");
    const termInput = document.getElementById("termMonths");
    const submitButton = document.getElementById("calculateLoan");
    const errorSummary = document.getElementById("calculatorError");
    const scheduleCard = document.getElementById("scheduleCard");
    const scheduleRows = document.getElementById("scheduleRows");
    const scheduleTotals = document.getElementById("scheduleTotals");
    const applyLink = document.getElementById("applyForLoan");
    const downloadButton = document.getElementById("downloadCsv");
    const productHelp = document.getElementById("productHelp");
    const emptyState = document.getElementById("calculatorEmptyState");
    const resultList = document.getElementById("calculatorResultList");
    const estimateNote = document.getElementById("calculatorEstimateNote");
    let lastResult = null;

    const fieldErrors = {
        productId: document.getElementById("productError"),
        amount: document.getElementById("amountError"),
        termMonths: document.getElementById("termError")
    };

    const money = value => `KSh ${Number(value).toLocaleString("en-KE", { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`;
    const rawAmount = () => amountInput.value.replace(/,/g, "").trim();
    const selectedProduct = () => productInput.options[productInput.selectedIndex];
    const formatRate = (rate, basis) => `${Number(rate).toLocaleString("en-KE", { maximumFractionDigits: 4 })}% ${basis === "PerMonth" || Number(basis) === 1 ? "per month" : "per annum"}`;
    const formatMethod = method => method === "ReducingBalance" ? "Reducing balance" : "Flat";

    function setFieldError(field, message) {
        const element = fieldErrors[field];
        const input = field === "productId" ? productInput : field === "amount" ? amountInput : termInput;
        if (element) element.textContent = message || "";
        if (input) {
            if (message) input.setAttribute("aria-invalid", "true");
            else input.removeAttribute("aria-invalid");
        }
    }

    function clearErrors() {
        Object.keys(fieldErrors).forEach(field => setFieldError(field, ""));
        errorSummary.textContent = "";
    }

    function updateProductHelp() {
        const option = selectedProduct();
        if (!option?.value) {
            productHelp.hidden = true;
            productHelp.textContent = "";
            return;
        }

        productHelp.textContent = `${formatRate(option.dataset.rate, option.dataset.rateBasis)} · ${formatMethod(option.dataset.method)} · Amount KSh ${Number(option.dataset.minAmount).toLocaleString("en-KE")}–KSh ${Number(option.dataset.maxAmount).toLocaleString("en-KE")} · ${option.dataset.minTerm}–${option.dataset.maxTerm} months`;
        productHelp.hidden = false;
    }

    function validate() {
        clearErrors();
        let valid = true;
        const option = selectedProduct();
        const amount = Number(rawAmount());
        const term = Number(termInput.value);

        if (!productInput.value) {
            setFieldError("productId", "Please select a loan product.");
            valid = false;
        }

        if (!rawAmount() || !Number.isFinite(amount) || amount <= 0) {
            setFieldError("amount", "Enter an amount greater than zero.");
            valid = false;
        } else if (option?.dataset.minAmount &&
            (amount < Number(option.dataset.minAmount) || amount > Number(option.dataset.maxAmount))) {
            setFieldError("amount", `Enter an amount from ${money(option.dataset.minAmount)} to ${money(option.dataset.maxAmount)}.`);
            valid = false;
        }

        if (!termInput.value || !Number.isInteger(term) || term <= 0) {
            setFieldError("termMonths", "Enter a whole number of months greater than zero.");
            valid = false;
        } else if (option?.dataset.minTerm &&
            (term < Number(option.dataset.minTerm) || term > Number(option.dataset.maxTerm))) {
            setFieldError("termMonths", `Enter a repayment period from ${option.dataset.minTerm} to ${option.dataset.maxTerm} months.`);
            valid = false;
        }

        return valid;
    }

    function invalidateResults() {
        lastResult = null;
        resultList.hidden = true;
        emptyState.hidden = false;
        estimateNote.hidden = true;
        scheduleCard.hidden = true;
    }

    function updateSchedule(result) {
        scheduleRows.replaceChildren();
        result.schedule.forEach(row => {
            const tr = document.createElement("tr");
            [row.month, money(row.openingBalance), money(row.interest), money(row.principal), money(row.instalment), money(row.closingBalance)]
                .forEach(value => {
                    const td = document.createElement("td");
                    td.textContent = value;
                    tr.appendChild(td);
                });
            scheduleRows.appendChild(tr);
        });

        const totalPrincipal = result.schedule.reduce((total, row) => total + Number(row.principal), 0);
        const totalsRow = document.createElement("tr");
        const label = document.createElement("th");
        label.colSpan = 2;
        label.textContent = "Totals";
        totalsRow.appendChild(label);
        [result.totalInterest, totalPrincipal, result.totalAmountPayable, 0].forEach(value => {
            const cell = document.createElement("td");
            cell.textContent = money(value);
            totalsRow.appendChild(cell);
        });
        scheduleTotals.replaceChildren(totalsRow);
        document.getElementById("scheduleDescription").textContent = `${result.productName} · ${result.repaymentPeriodMonths} monthly repayments`;
        scheduleCard.hidden = false;

        const url = new URL(applyLink.href, window.location.origin);
        url.searchParams.set("loanProductId", result.productId);
        url.searchParams.set("requestedAmount", result.loanAmount);
        url.searchParams.set("requestedTermPeriods", result.repaymentPeriodMonths);
        applyLink.href = url.toString();
    }

    productInput.addEventListener("change", () => {
        setFieldError("productId", "");
        updateProductHelp();
        invalidateResults();
        validate();
    });

    amountInput.addEventListener("input", () => {
        const value = amountInput.value.replace(/,/g, "");
        if (!/^\d*\.?\d*$/.test(value)) return;
        const [integerPart, ...fractionParts] = value.split(".");
        const grouped = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ",");
        amountInput.value = fractionParts.length ? `${grouped}.${fractionParts.join("").slice(0, 2)}` : grouped;
        setFieldError("amount", "");
        invalidateResults();
    });

    termInput.addEventListener("input", () => {
        setFieldError("termMonths", "");
        invalidateResults();
    });

    form.addEventListener("submit", async event => {
        event.preventDefault();
        if (!validate()) return;

        errorSummary.textContent = "";
        submitButton.disabled = true;
        const buttonLabel = submitButton.querySelector("span");
        const originalLabel = buttonLabel.textContent;
        buttonLabel.textContent = "Calculating...";

        try {
            const response = await fetch(form.action, {
                method: "POST",
                headers: {
                    "Content-Type": "application/x-www-form-urlencoded;charset=UTF-8",
                    "RequestVerificationToken": form.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: new URLSearchParams({
                    productId: productInput.value,
                    amount: rawAmount(),
                    termMonths: termInput.value
                })
            });
            const payload = await response.json();

            if (!response.ok) {
                if (payload.errors) {
                    Object.entries(payload.errors).forEach(([field, messages]) => setFieldError(field, messages.join(" ")));
                } else {
                    errorSummary.textContent = "We could not calculate this loan. Check your entries and try again.";
                }
                return;
            }

            lastResult = payload;
            document.getElementById("resultLoanAmount").textContent = money(payload.loanAmount);
            document.getElementById("resultRate").textContent = formatRate(payload.interestRate, payload.interestRateBasis);
            document.getElementById("resultTerm").textContent = `${payload.repaymentPeriodMonths} ${payload.repaymentPeriodMonths === 1 ? "Month" : "Months"}`;
            document.getElementById("resultMonthly").textContent = money(payload.monthlyRepayment);
            document.getElementById("resultTotal").textContent = money(payload.totalAmountPayable);
            emptyState.hidden = true;
            resultList.hidden = false;
            estimateNote.hidden = false;
            updateSchedule(payload);
        } catch {
            errorSummary.textContent = "A network error prevented the calculation. Please try again.";
        } finally {
            submitButton.disabled = false;
            buttonLabel.textContent = originalLabel;
        }
    });

    downloadButton.addEventListener("click", () => {
        if (!lastResult) return;
        const rows = [
            ["Month", "Opening Balance", "Interest", "Principal", "Instalment", "Closing Balance"],
            ...lastResult.schedule.map(row => [row.month, row.openingBalance, row.interest, row.principal, row.instalment, row.closingBalance]),
            ["Totals", "", lastResult.totalInterest,
                lastResult.schedule.reduce((total, row) => total + Number(row.principal), 0),
                lastResult.totalAmountPayable, 0]
        ];
        const csv = rows.map(row => row.map(value => `"${String(value).replace(/"/g, '""')}"`).join(",")).join("\r\n");
        const blob = new Blob(["\uFEFF", csv], { type: "text/csv;charset=utf-8" });
        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.download = "loan-amortization-schedule.csv";
        link.click();
        URL.revokeObjectURL(url);
    });

    updateProductHelp();
})();
