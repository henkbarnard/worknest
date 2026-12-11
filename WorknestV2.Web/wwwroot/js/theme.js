// Light/dark theme toggle. The initial theme is applied by an inline script in App.razor
// before first paint; this file wires up the toggle button and keeps its icon in sync.
(function () {
    function currentTheme() {
        return document.documentElement.getAttribute("data-theme") === "dark" ? "dark" : "light";
    }

    function syncIcons() {
        var icon = currentTheme() === "dark" ? "light_mode" : "dark_mode";
        document.querySelectorAll("[data-theme-icon]").forEach(function (el) {
            if (el.textContent !== icon) el.textContent = icon;
        });
    }

    document.addEventListener("click", function (e) {
        var toggle = e.target.closest("[data-theme-toggle]");
        if (toggle) {
            var next = currentTheme() === "dark" ? "light" : "dark";
            document.documentElement.setAttribute("data-theme", next);
            localStorage.setItem("theme", next);
            syncIcons();
            return;
        }

        // Close the mobile nav menu after choosing a link.
        if (e.target.closest(".app-nav-link")) {
            var navToggle = document.getElementById("app-nav-toggle");
            if (navToggle) navToggle.checked = false;
        }
    });

    // Follow the OS theme while the user hasn't picked one explicitly.
    window.matchMedia("(prefers-color-scheme: dark)").addEventListener("change", function (e) {
        if (!localStorage.getItem("theme")) {
            document.documentElement.setAttribute("data-theme", e.matches ? "dark" : "light");
            syncIcons();
        }
    });

    // Blazor enhanced navigation can re-render the layout; keep the icon correct.
    document.addEventListener("DOMContentLoaded", syncIcons);
    new MutationObserver(syncIcons).observe(document.body, { childList: true, subtree: true });
})();
