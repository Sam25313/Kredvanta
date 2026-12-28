(function () {
    var shell = document.getElementById("borrowerShell");
    var sidebar = document.getElementById("borrowerSidebar");
    var backdrop = document.getElementById("borrowerSidebarBackdrop");
    var toggle = document.getElementById("borrowerSidebarToggle");
    var search = document.getElementById("borrowerSearch");

    if (!shell || !sidebar || !backdrop || !toggle) return;

    var mobileQuery = window.matchMedia("(max-width: 991.98px)");

    function setDrawerOpen(open) {
        sidebar.classList.toggle("is-open", open);
        backdrop.classList.toggle("is-visible", open);
        toggle.setAttribute("aria-expanded", open ? "true" : "false");
        document.body.classList.toggle("borrower-drawer-open", open);
    }

    toggle.setAttribute("aria-expanded", mobileQuery.matches ? "false" : "true");

    toggle.addEventListener("click", function () {
        if (mobileQuery.matches) {
            setDrawerOpen(!sidebar.classList.contains("is-open"));
        } else {
            shell.classList.toggle("is-collapsed");
            toggle.setAttribute("aria-expanded", shell.classList.contains("is-collapsed") ? "false" : "true");
        }
    });

    backdrop.addEventListener("click", function () { setDrawerOpen(false); });

    sidebar.querySelectorAll("a").forEach(function (link) {
        link.addEventListener("click", function () {
            if (mobileQuery.matches) setDrawerOpen(false);
        });
    });

    document.addEventListener("keydown", function (event) {
        if (event.ctrlKey && event.key === "/") {
            event.preventDefault();
            search?.focus();
        }
        if (event.key === "Escape") setDrawerOpen(false);
    });

    mobileQuery.addEventListener("change", function () {
        setDrawerOpen(false);
        shell.classList.remove("is-collapsed");
        toggle.setAttribute("aria-expanded", mobileQuery.matches ? "false" : "true");
    });
})();
