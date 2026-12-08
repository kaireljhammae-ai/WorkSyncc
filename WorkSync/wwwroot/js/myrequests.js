
document.addEventListener("DOMContentLoaded", function () {
    const statusFilter = document.getElementById("statusFilter");
    const searchInput = document.getElementById("searchRequest");
    const requestTable = document.getElementById("requestTable");
    const noRequests = document.getElementById("noRequests");

    if (
        !(statusFilter instanceof HTMLSelectElement) ||
        !(searchInput instanceof HTMLInputElement) ||
        !(requestTable instanceof HTMLTableSectionElement) ||
        !(noRequests instanceof HTMLElement)
    ) {
        console.error("My Requests elements could not be found.");
        return;
    }

    function filterRequests() {
        const selectedStatus = statusFilter.value.toLowerCase();
        const searchText = searchInput.value.toLowerCase();

        const rows = requestTable.querySelectorAll("tr");
        let visibleCount = 0;

        rows.forEach(function (row) {
            if (!(row instanceof HTMLTableRowElement)) {
                return;
            }

            const leaveType =
                row.cells[0]?.textContent?.toLowerCase() || "";

            const rowStatus =
                row.getAttribute("data-status")?.toLowerCase() || "";

            const matchesStatus =
                selectedStatus === "all" ||
                selectedStatus === rowStatus;

            const matchesSearch = leaveType.includes(searchText);

            if (matchesStatus && matchesSearch) {
                row.style.display = "";
                visibleCount++;
            } else {
                row.style.display = "none";
            }
        });

        noRequests.classList.toggle("d-none", visibleCount > 0);
    }

    statusFilter.addEventListener("change", filterRequests);
    searchInput.addEventListener("input", filterRequests);
});

/**
 * @param {string} type
 * @param {string} filed
 * @param {string} period
 * @param {string} duration
 * @param {string} status
 * @param {string} reason
 */
function showRequestDetails(type, filed, period, duration, status, reason) {
    const details = {
        detailType: type,
        detailFiled: filed,
        detailPeriod: period,
        detailDuration: duration,
        detailStatus: status,
        detailReason: reason
    };

    Object.entries(details).forEach(function ([id, value]) {
        const element = document.getElementById(id);

        if (element) {
            element.textContent = value;
        }
    });
}
