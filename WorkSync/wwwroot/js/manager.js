
(function () {

    const themeKey = "worksync-theme";

    const toggle = document.getElementById("themeToggle");
    const icon = document.getElementById("themeIcon");
    const text = document.getElementById("themeText");

    function applyTheme(theme) {

        document.documentElement.setAttribute("data-theme", theme);

        if (icon) {
            icon.className = theme === "dark"
                ? "bi bi-moon-fill"
                : "bi bi-sun-fill";
        }

        if (text) {
            text.textContent = theme === "dark"
                ? "Dark Mode"
                : "Light Mode";
        }
    }

    let savedTheme = "light";

    try {
        savedTheme = localStorage.getItem(themeKey) || "light";
    } catch (error) {
        savedTheme = "light";
    }

    applyTheme(savedTheme);

    if (toggle) {

        toggle.addEventListener("click", function () {

            const currentTheme =
                document.documentElement.getAttribute("data-theme");

            const newTheme =
                currentTheme === "dark" ? "light" : "dark";

            applyTheme(newTheme);

            try {
                localStorage.setItem(themeKey, newTheme);
            } catch (error) {
                // Theme still works on the current page.
            }

        });

    }

})();
