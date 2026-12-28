(() => {
    const form = document.getElementById('statementForm');
    const template = document.getElementById('financialLineTemplate');
    if (!form || !template) return;

    const sections = ['Assets', 'Liabilities', 'Income', 'Expenses'];
    const recalculate = () => {
        const sum = name => [...form.querySelectorAll(`[data-rows="${name}"] [data-amount]`)]
            .reduce((total, input) => total + (Number(input.value) || 0), 0);
        const assets = sum('Assets');
        const liabilities = sum('Liabilities');
        const income = sum('Income');
        const expenses = sum('Expenses');
        const totals = {
            totalAssets: assets,
            totalLiabilities: liabilities,
            equity: assets - liabilities,
            totalIncome: income,
            totalExpenses: expenses,
            netProfit: income - expenses
        };
        Object.entries(totals).forEach(([id, value]) => {
            const output = document.getElementById(id);
            if (output) output.textContent = value.toFixed(2);
        });
    };

    const reindex = name => {
        const rows = form.querySelectorAll(`[data-rows="${name}"] tr`);
        rows.forEach((row, index) => row.querySelectorAll('[data-field]').forEach(input => {
            input.name = `${name}[${index}].${input.dataset.field}`;
        }));
    };

    sections.forEach(name => {
        const addButton = form.querySelector(`[data-add="${name}"]`);
        if (!addButton) return;
        addButton.addEventListener('click', () => {
            const row = template.content.firstElementChild?.cloneNode(true);
            if (!row) return;
            const body = form.querySelector(`[data-rows="${name}"]`);
            if (!body) return;
            body.appendChild(row);
            reindex(name);
            row.querySelector('input')?.focus();
            recalculate();
        });
    });

    form.addEventListener('click', event => {
        const remove = event.target.closest('[data-remove]');
        if (!remove) return;
        const row = remove.closest('tr');
        const body = row?.closest('[data-rows]');
        const name = body?.getAttribute('data-rows');
        if (!row || !name) return;
        row.remove();
        reindex(name);
        recalculate();
    });
    form.addEventListener('input', event => {
        if (event.target.matches('[data-amount]')) recalculate();
    });
    recalculate();
})();
