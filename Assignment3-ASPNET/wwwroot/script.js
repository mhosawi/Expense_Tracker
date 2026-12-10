// External JavaScript - used by all pages

// image map: make the link cover the whole image
function updateMap() {
    var image = document.getElementById("projectImage");
    var area = document.getElementById("projectArea");

    if (image && area) {
        area.coords = "0,0," + image.clientWidth + "," + image.clientHeight;
    }
}

// change categories when the type changes
function updateCategories() {
    var type = document.getElementById("Type").value;
    var categorySelect = document.getElementById("Category");
    var selected = categorySelect.value || categorySelect.getAttribute("data-selected");

    var categories = [];

    if (type === "income") {
        categories = ["Salary", "Other"];
    } else if (type === "expense") {
        categories = ["Food", "Shopping", "Bills", "Transportation", "Other"];
    }

    categorySelect.innerHTML = '<option value="">Select Category</option>';

    for (var i = 0; i < categories.length; i++) {
        var option = document.createElement("option");
        option.value = categories[i];
        option.textContent = categories[i];

        if (categories[i] === selected) {
            option.selected = true;
        }

        categorySelect.appendChild(option);
    }
}

// check the transaction form before sending it
function validateTransaction(event) {
    var date = document.getElementById("Date").value;
    var type = document.getElementById("Type").value;
    var category = document.getElementById("Category").value;
    var amount = document.getElementById("Amount").value;
    var message = document.getElementById("transactionMessage");

    if (date === "" || type === "" || category === "" || amount === "") {
        message.textContent = "Please fill in all fields.";
        message.style.color = "red";
        event.preventDefault();
    } else if (Number(amount) <= 0) {
        message.textContent = "Amount must be more than 0.";
        message.style.color = "red";
        event.preventDefault();
    }
}

// show only the first 5 rows, View All shows the rest
var showAll = false;

function updateTableRows() {
    var rows = document.getElementById("transactionList").getElementsByTagName("tr");
    var button = document.getElementById("viewAllButton");

    for (var i = 0; i < rows.length; i++) {
        rows[i].hidden = !showAll && i >= 5;
    }

    button.hidden = rows.length <= 5;

    if (showAll) {
        button.textContent = "Show Less";
    } else {
        button.textContent = "View All Transactions";
    }
}

// run when the page loads
window.addEventListener("load", function () {

    updateMap();
    window.addEventListener("resize", updateMap);

    var typeSelect = document.getElementById("Type");
    if (typeSelect) {
        updateCategories();
        typeSelect.addEventListener("change", updateCategories);
        document.getElementById("transactionForm").addEventListener("submit", validateTransaction);
    }

    var viewAllButton = document.getElementById("viewAllButton");
    if (viewAllButton) {
        updateTableRows();
        viewAllButton.addEventListener("click", function () {
            showAll = !showAll;
            updateTableRows();
        });
    }
});
