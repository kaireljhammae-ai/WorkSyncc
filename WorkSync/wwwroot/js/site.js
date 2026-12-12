
document.addEventListener("DOMContentLoaded", function () {

    const themeKey = "worksync-theme";
    const toggle = document.getElementById("themeToggle");
    const icon = document.getElementById("themeIcon");
    const text = document.getElementById("themeText");

    function applyTheme(theme) {

        document.documentElement.setAttribute("data-theme", theme);

        document.body.classList.toggle(
            "light-mode",
            theme === "light"
        );

        if (icon) {
            icon.className = theme === "dark"
                ? "bi bi-sun-fill"
                : "bi bi-moon-fill";
        }

        if (text) {
            text.textContent = theme === "dark"
                ? "Light Mode"
                : "Dark Mode";
        }

        if (toggle) {
            toggle.setAttribute(
                "aria-label",
                theme === "dark"
                    ? "Switch to light mode"
                    : "Switch to dark mode"
            );
        }
    }

    let savedTheme = "dark";

    try {
        savedTheme = localStorage.getItem(themeKey) || "dark";
    } catch (error) {
        savedTheme = "dark";
    }

    applyTheme(savedTheme);

    if (toggle) {
        toggle.addEventListener("click", function () {

            const currentTheme =
                document.documentElement.getAttribute("data-theme") || "dark";

            const newTheme =
                currentTheme === "dark" ? "light" : "dark";

            applyTheme(newTheme);

            try {
                localStorage.setItem(themeKey, newTheme);
            } catch (error) {
                console.warn("Unable to save theme preference.");
            }
        });
    }

});
