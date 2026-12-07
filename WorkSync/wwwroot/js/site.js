document.addEventListener("DOMContentLoaded", function () {

    const themeToggle = document.getElementById("themeToggle");
    const themeIcon = document.getElementById("themeIcon");
    const themeText = document.getElementById("themeText");

    if (!themeToggle || !themeIcon || !themeText) {
        return;
    }

    // Load saved theme
    let savedTheme = localStorage.getItem("worksync-theme");

    if (savedTheme === "light") {
        document.body.classList.add("light-mode");
    }

    updateThemeButton();

    // Toggle theme
    themeToggle.addEventListener("click", function () {

        document.body.classList.toggle("light-mode");

        const currentTheme = document.body.classList.contains("light-mode")
            ? "light"
            : "dark";

        localStorage.setItem("worksync-theme", currentTheme);

        updateThemeButton();
    });

    function updateThemeButton() {

        const isLight = document.body.classList.contains("light-mode");

        if (isLight) {
            themeIcon.className = "bi bi-moon-stars-fill";
            themeText.textContent = "Dark Mode";
            themeToggle.setAttribute("aria-label", "Switch to dark mode");
        } else {
            themeIcon.className = "bi bi-sun-fill";
            themeText.textContent = "Light Mode";
            themeToggle.setAttribute("aria-label", "Switch to light mode");
        }
    }

});