document.addEventListener("DOMContentLoaded", function () {

    /* ================= Table Search & Pagination ================= */
    (function () {
        const tableWrapper = document.querySelector(".table-wrapper");
        if (!tableWrapper) return;

        const tableBody = tableWrapper.querySelector("table.table-custom tbody");
        const rows = Array.from(tableBody.querySelectorAll("tr"));
        const searchInput = document.querySelector(".table-search-input");
        const searchBtn = document.querySelector(".search-btn");
        const paginationContainer = tableWrapper.querySelector(".table-pagination");

        const rowsPerPage = 10;
        let currentPage = 1;
        let filteredRows = [...rows]; // clone the array

        const renderTable = () => {
            tableBody.innerHTML = "";
            const start = (currentPage - 1) * rowsPerPage;
            const end = start + rowsPerPage;

            filteredRows.slice(start, end).forEach(row => tableBody.appendChild(row));
            renderPagination();
        };

        const renderPagination = () => {
            if (!paginationContainer) return;
            paginationContainer.innerHTML = "";
            const totalPages = Math.ceil(filteredRows.length / rowsPerPage);
            if (totalPages <= 1) return;

            const ul = document.createElement("ul");
            ul.className = "pagination-custom";

            function createPageItem(num, text = num) {
                const li = document.createElement("li");
                li.className = "page-item" + (num === currentPage ? " active" : "");
                const a = document.createElement("a");
                a.href = "#";
                a.className = "page-link";
                a.innerText = text;
                a.addEventListener("click", e => {
                    e.preventDefault();
                    currentPage = num;
                    renderTable();
                });
                li.appendChild(a);
                return li;
            }

            // Prev button
            const prevLi = createPageItem(Math.max(1, currentPage - 1), "Prev");
            if (currentPage === 1) prevLi.classList.add("disabled");
            ul.appendChild(prevLi);

            // Pages
            for (let i = 1; i <= totalPages; i++) {
                ul.appendChild(createPageItem(i));
            }

            // Next button
            const nextLi = createPageItem(Math.min(totalPages, currentPage + 1), "Next");
            if (currentPage === totalPages) nextLi.classList.add("disabled");
            ul.appendChild(nextLi);

            paginationContainer.appendChild(ul);
        };

        const applySearch = () => {
            const query = searchInput.value.toLowerCase().trim();

            filteredRows = rows.filter(row => {
                const cells = Array.from(row.querySelectorAll("td"));
                return cells.some((cell, index) => {                   
                    if (index === cells.length - 1) return false;
                   
                    const textNodes = Array.from(cell.childNodes)
                        .filter(n => n.nodeType === Node.TEXT_NODE)
                        .map(n => n.textContent.trim())
                        .join(" ");

                    const cellText = textNodes || cell.textContent || "";
                    return cellText.toLowerCase().includes(query);
                });
            });

            currentPage = 1;
            renderTable();
        };

        // Events
        if (searchInput) searchInput.addEventListener("input", applySearch);
        if (searchBtn) searchBtn.addEventListener("click", applySearch);

        // Initial render
        renderTable();
    })();

    /* ================= Image Preview ================= */
    (function () {
        const fileInputs = document.querySelectorAll("input[type=file].image-preview-input");
        fileInputs.forEach(input => {
            input.addEventListener("change", (event) => {
                const targetId = input.dataset.previewTarget;
                if (!targetId) return;
                const output = document.getElementById(targetId);
                if (!output) return;

                if (event.target.files && event.target.files[0]) {
                    output.src = URL.createObjectURL(event.target.files[0]);
                } else if (output.dataset.placeholder) {
                    output.src = output.dataset.placeholder;
                }
            });
        });
    })();

});
