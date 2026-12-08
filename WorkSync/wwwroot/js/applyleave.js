
document.addEventListener("DOMContentLoaded", function () {
    const form = document.getElementById("leaveApplicationForm");
    const startDate = document.getElementById("startDate");
    const endDate = document.getElementById("endDate");
    const duration = document.getElementById("leaveDuration");
    const reason = document.getElementById("reason");
    const characterCount = document.getElementById("characterCount");
    const formMessage = document.getElementById("formMessage");

    if (
        !(form instanceof HTMLFormElement) ||
        !(startDate instanceof HTMLInputElement) ||
        !(endDate instanceof HTMLInputElement) ||
        !(duration instanceof HTMLElement) ||
        !(reason instanceof HTMLTextAreaElement) ||
        !(characterCount instanceof HTMLElement) ||
        !(formMessage instanceof HTMLElement)
    ) {
        console.error("Some leave form elements are missing.");
        return;
    }

    const today = new Date();
    const localToday = new Date(
        today.getTime() - today.getTimezoneOffset() * 60000
    ).toISOString().split("T")[0];

    startDate.min = localToday;
    endDate.min = localToday;

    function updateDuration() {
        if (!startDate.value || !endDate.value) {
            duration.textContent = "Not selected";
            return;
        }

        const start = new Date(startDate.value + "T00:00:00");
        const end = new Date(endDate.value + "T00:00:00");

        const difference = Math.round(
            (end.getTime() - start.getTime()) / 86400000
        ) + 1;

        if (difference <= 0) {
            duration.textContent = "Invalid date range";
            return;
        }

        duration.textContent =
            difference + (difference === 1 ? " day" : " days");
    }

    startDate.addEventListener("change", function () {
        endDate.min = startDate.value || localToday;

        if (endDate.value && endDate.value < startDate.value) {
            endDate.value = "";
        }

        updateDuration();
    });

    endDate.addEventListener("change", updateDuration);

    reason.addEventListener("input", function () {
        characterCount.textContent = reason.value.length.toString();
    });

    form.addEventListener("submit", function (event) {
        event.preventDefault();

        formMessage.classList.add("d-none");

        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        if (endDate.value < startDate.value) {
            endDate.setCustomValidity(
                "End date cannot be earlier than start date."
            );
            endDate.reportValidity();
            endDate.setCustomValidity("");
            return;
        }

        formMessage.classList.remove("d-none");

        formMessage.scrollIntoView({
            behavior: "smooth",
            block: "nearest"
        });
    });

    form.addEventListener("reset", function () {
        setTimeout(function () {
            duration.textContent = "Not selected";
            characterCount.textContent = "0";
            endDate.min = localToday;
            formMessage.classList.add("d-none");
        }, 0);
    });
});
