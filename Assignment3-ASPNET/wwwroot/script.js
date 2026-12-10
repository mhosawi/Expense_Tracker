// =========================================
// Personal Expense Tracker - External JavaScript
// Used by all pages (loaded in _Layout.cshtml)
// =========================================

// ---------- Image mapping ----------
// Makes the clickable area cover the whole image at any screen size
function updateMap() {

    var image = document.getElementById("projectImage");
    var area = document.getElementById("projectArea");

    if (!image || !area || image.naturalWidth === 0) {
        return;
    }

    area.coords = "0,0," + image.clientWidth + "," + image.clientHeight;
}

// ---------- Highlight the current page in the menu ----------
function markCurrentPage() {

    var links = document.querySelectorAll("nav a");
    var path = window.location.pathname.toLowerCase();

    // First part of the address, e.g. "/transactions/edit/5" -> "/transactions"
    var section = "/" + (path.split("/")[1] || "");

    for (var i = 0; i < links.length; i++) {

        var href = (links[i].getAttribute("href") || "").toLowerCase();

        // Same page, or a sub-page of Transactions / Dashboard
        var samePage = href === path;
        var subPage = (section === "/transactions" || section === "/dashboard") &&
                      href === section;

        if (samePage || subPage) {
            links[i].setAttribute("aria-current", "page");
        }
    }
}

// ---------- Categories based on the transaction type ----------
function updateCategories() {

    var typeInput = document.getElementById("Type");
    var categoryInput = document.getElementById("Category");

    if (!typeInput || !categoryInput) {
        return;
    }

    // Keep the chosen category when the list is rebuilt
    var selected = categoryInput.value || categoryInput.getAttribute("data-selected") || "";
    categoryInput.setAttribute("data-selected", "");

    var categories;

    if (typeInput.value === "income") {
        categories = ["Salary", "Other"];
    } else if (typeInput.value === "expense") {
        categories = ["Food", "Shopping", "Bills", "Transportation", "Other"];
    } else {
        categories = [];
    }

    // Remove the old options, then create the new ones
    categoryInput.innerHTML = '<option value="">Select Category</option>';

    categories.forEach(function (category) {

        var option = document.createElement("option");

        option.value = category;
        option.textContent = category;

        if (category === selected) {
            option.selected = true;
        }

        categoryInput.appendChild(option);
    });
}

// ---------- Transaction form validation ----------
// Returns false when the form must not be sent to the server
function validateTransaction() {

    var message = document.getElementById("transactionMessage");
    var date = document.getElementById("Date").value;
    var type = document.getElementById("Type").value;
    var category = document.getElementById("Category").value;
    var amountText = document.getElementById("Amount").value;
    var amount = Number(amountText);

    function showError(text) {
        message.textContent = text;
        message.style.color = "red";
        return false;
    }

    if (!date || !type || !category || amountText === "") {
        return showError("Please fill in all fields.");
    }

    if (!Number.isFinite(amount)) {
        return showError("Amount must be a number.");
    }

    // Round to 2 decimal places before checking
    amount = Math.round(amount * 100) / 100;

    if (amount <= 0) {
        return showError("Amount must be at least 0.01.");
    }

    return true;
}

// ---------- View All / Show Less (transaction table) ----------
var showAll = false;
var visibleRows = 5;

function updateTableRows() {

    var table = document.getElementById("transactionList");
    var viewButton = document.getElementById("viewAllButton");

    if (!table || !viewButton) {
        return;
    }

    var rows = table.getElementsByTagName("tr");

    for (var i = 0; i < rows.length; i++) {
        rows[i].hidden = !showAll && i >= visibleRows;
    }

    viewButton.hidden = rows.length <= visibleRows;
    viewButton.textContent = showAll ? "Show Less" : "View All Transactions";
    viewButton.setAttribute("aria-expanded", String(showAll));
}

// ---------- Run when the page is ready ----------
document.addEventListener("DOMContentLoaded", function () {

    markCurrentPage();

    // Image map
    var image = document.getElementById("projectImage");

    if (image) {
        image.addEventListener("load", updateMap);
        window.addEventListener("resize", updateMap);

        if (image.complete) {
            updateMap();
        }
    }

    // Transaction form (Create and Edit pages)
    var typeInput = document.getElementById("Type");
    var transactionForm = document.getElementById("transactionForm");

    if (typeInput) {
        typeInput.addEventListener("change", updateCategories);
        updateCategories();
    }

    if (transactionForm) {
        transactionForm.addEventListener("submit", function (event) {
            if (!validateTransaction()) {
                event.preventDefault();
            }
        });
    }

    // Transaction table
    var viewButton = document.getElementById("viewAllButton");

    if (viewButton) {
        viewButton.addEventListener("click", function () {
            showAll = !showAll;
            updateTableRows();
        });

        updateTableRows();
    }
});
