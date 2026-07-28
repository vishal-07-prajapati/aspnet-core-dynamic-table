$(document).ready(function () {
    let currentPage = 1;
    let pageSize = parseInt($("#ddlPageSize").val()) || 10;
    let sortBy = "createdat";
    let isAscending = false;

    // Initial load
    loadItems();
    addRow();

    // Add row click handler
    $("#btnAddRow").on("click", function () {
        addRow();
    });

    // Remove row click handler
    $("#tblDynamicItems tbody").on("click", ".btn-remove-row", function () {
        removeRow($(this));
    });

    // Calculate row on input change using backend
    $("#tblDynamicItems tbody").on("input", ".calc-input", function () {
        const $row = $(this).closest("tr");
        calculateRow($row);
    });

    // Search button click
    $("#btnSearch").on("click", function () {
        currentPage = 1;
        loadItems();
    });

    // Reset filters
    $("#btnResetFilters").on("click", function () {
        $("#txtSearchItemCode").val("");
        $("#txtStartDate").val("");
        $("#txtEndDate").val("");
        $("#ddlPageSize").val("10");
        pageSize = 10;
        currentPage = 1;
    });

    // Page size change handler
    $("#ddlPageSize").on("change", function () {
        pageSize = parseInt($(this).val()) || 10;
        currentPage = 1;
        loadItems();
    });

    // Pagination link click
    $(document).on("click", ".page-link-btn", function (e) {
        e.preventDefault();
        const targetPage = $(this).data("page");
        if (targetPage && targetPage !== currentPage) {
            currentPage = targetPage;
            loadItems();
        }
    });

    // Sorting header click
    $(document).on("click", ".sortable-header", function () {
        const requestedSort = $(this).data("sort");
        if (sortBy === requestedSort) {
            isAscending = !isAscending;
        } else {
            sortBy = requestedSort;
            isAscending = true;
        }
        loadItems();
    });

    // Submit new rows
    $("#btnSubmit").on("click", function () {
        saveItems();
    });

    // Open Edit Modal and load details
    $(document).on("click", ".btn-edit-item", function () {
        const id = $(this).data("id");
        
        $.ajax({
            url: "/Item/GetItem",
            type: "GET",
            data: { id: id },
            dataType: "json",
            success: function (item) {
                $("#editItemId").val(item.id);
                $("#editItemCode").val(item.itemCode);
                $("#editQty").val(item.qty);
                $("#editPrice").val(item.price.toFixed(2));
                $("#editGst").val(item.gst.toFixed(1));

                calculateEditModal();

                const editModal = new bootstrap.Modal(document.getElementById("mdlEditItem"));
                editModal.show();
            },
            error: function () {
                showToast("error", "Unable to load item details.");
            }
        });
    });

    // Delete item click handler
    $(document).on("click", ".btn-delete-item", function () {
        const id = $(this).data("id");
        
        Swal.fire({
            title: "Are you sure?",
            text: "This record will be permanently deleted.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#d33",
            cancelButtonColor: "#3085d6",
            confirmButtonText: "Yes, delete it!"
        }).then((result) => {
            if (result.isConfirmed) {
                $.ajax({
                    url: `/Item/Delete?id=${id}`,
                    type: "POST",
                    dataType: "json",
                    success: function (response) {
                        if (response.success) {
                            showToast("success", response.message || "Record deleted.");
                            loadItems();
                        } else {
                            showToast("error", response.message || "Could not delete.");
                        }
                    },
                    error: function () {
                        showToast("error", "Failed to delete item.");
                    }
                });
            }
        });
    });

    // Live calculation inside Edit Modal
    $(".calc-edit-input").on("input", function () {
        calculateEditModal();
    });

    // Calculate edit modal totals on backend
    function calculateEditModal() {
        const qty = parseInt($("#editQty").val()) || 0;
        const price = parseFloat($("#editPrice").val()) || 0.0;
        const gst = parseFloat($("#editGst").val()) || 0.0;

        $.ajax({
            url: "/Item/CalculateRow",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ qty: qty, price: price, gst: gst }),
            dataType: "json",
            success: function (res) {
                $("#editSubtotal").val(res.subtotal.toFixed(2));
                $("#editGstTotal").val(res.gstTotal.toFixed(2));
                $("#editTotal").val(res.total.toFixed(2));
            }
        });
    }

    // Submit modal updates
    $("#btnUpdateItem").on("click", function () {
        const id = parseInt($("#editItemId").val());
        const itemCode = $("#editItemCode").val().trim();
        const qty = parseInt($("#editQty").val());
        const price = parseFloat($("#editPrice").val());
        const gst = parseFloat($("#editGst").val());

        if (!itemCode) {
            showToast("error", "Item Code is required.");
            $("#editItemCode").addClass("is-invalid");
            return;
        }
        $("#editItemCode").removeClass("is-invalid");

        if (isNaN(qty) || qty <= 0) {
            showToast("error", "Quantity must be greater than 0.");
            $("#editQty").addClass("is-invalid");
            return;
        }
        $("#editQty").removeClass("is-invalid");

        if (isNaN(price) || price < 0) {
            showToast("error", "Price cannot be negative.");
            $("#editPrice").addClass("is-invalid");
            return;
        }
        $("#editPrice").removeClass("is-invalid");

        if (isNaN(gst) || gst < 0 || gst > 100) {
            showToast("error", "GST must be between 0 and 100.");
            $("#editGst").addClass("is-invalid");
            return;
        }
        $("#editGst").removeClass("is-invalid");

        $.ajax({
            url: "/Item/Update",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({
                id: id,
                itemCode: itemCode,
                qty: qty,
                price: price,
                gst: gst
            }),
            dataType: "json",
            success: function (response) {
                if (response.success) {
                    showToast("success", response.message || "Item updated successfully.");
                    
                    const modalElement = document.getElementById("mdlEditItem");
                    const modalInstance = bootstrap.Modal.getInstance(modalElement);
                    if (modalInstance) {
                        modalInstance.hide();
                    }

                    loadItems();
                } else {
                    showToast("error", response.message || "Failed to update item.");
                }
            },
            error: function (xhr) {
                let errorMsg = "Unable to save item changes.";
                if (xhr.responseJSON && xhr.responseJSON.message) {
                    errorMsg = xhr.responseJSON.message;
                }
                showToast("error", errorMsg);
            }
        });
    });

    // Add empty row to input table using Partial View from backend
    function addRow() {
        $.ajax({
            url: "/Item/GetEntryRow",
            type: "GET",
            dataType: "html",
            success: function (rowHtml) {
                $("#tblDynamicItems tbody").append(rowHtml);
                $("#tblDynamicItems tbody tr:last .txt-item-code").focus();
                calculateGrandTotal();
            },
            error: function () {
                showToast("error", "Failed to retrieve entry row structure.");
            }
        });
    }

    // Remove row from input table
    function removeRow($button) {
        const rowCount = $("#tblDynamicItems tbody tr").length;
        if (rowCount <= 1) {
            showToast("warning", "You must have at least one row in the entry table.");
            return;
        }

        $button.closest("tr").remove();
        calculateGrandTotal();
    }

    // Recalculate single row totals calling backend
    function calculateRow($row) {
        const qty = parseInt($row.find(".txt-qty").val()) || 0;
        const price = parseFloat($row.find(".txt-price").val()) || 0.0;
        const gst = parseFloat($row.find(".txt-gst").val()) || 0.0;

        $.ajax({
            url: "/Item/CalculateRow",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ qty: qty, price: price, gst: gst }),
            dataType: "json",
            success: function (res) {
                $row.find(".txt-subtotal").val(res.subtotal.toFixed(2));
                $row.find(".txt-gst-total").val(res.gstTotal.toFixed(2));
                $row.find(".txt-total").val(res.total.toFixed(2));
                
                calculateGrandTotal();
            }
        });
    }

    // Recalculate dynamic entry grand totals
    function calculateGrandTotal() {
        let grandSubtotal = 0.0;
        let grandGst = 0.0;
        let grandTotal = 0.0;

        $("#tblDynamicItems tbody tr").each(function () {
            const subtotal = parseFloat($(this).find(".txt-subtotal").val()) || 0.0;
            const gstTotal = parseFloat($(this).find(".txt-gst-total").val()) || 0.0;
            const total = parseFloat($(this).find(".txt-total").val()) || 0.0;

            grandSubtotal += subtotal;
            grandGst += gstTotal;
            grandTotal += total;
        });

        $("#lblGrandSubtotal").text(grandSubtotal.toFixed(2));
        $("#lblGrandGst").text(grandGst.toFixed(2));
        $("#lblGrandTotal").text(grandTotal.toFixed(2));
    }

    // Retrieve saved records via AJAX
    function loadItems() {
        const search = $("#txtSearchItemCode").val();
        const startDate = $("#txtStartDate").val();
        const endDate = $("#txtEndDate").val();

        $.ajax({
            url: "/Item/GetItems",
            type: "GET",
            data: {
                page: currentPage,
                pageSize: pageSize,
                search: search,
                startDate: startDate,
                endDate: endDate,
                sortBy: sortBy,
                isAscending: isAscending
            },
            dataType: "html",
            success: function (htmlResponse) {
                $("#savedItemsContainer").html(htmlResponse);
            },
            error: function () {
                showToast("error", "Failed to retrieve saved records.");
            }
        });
    }

    // Save dynamic entries via AJAX POST
    function saveItems() {
        const items = [];
        let isValid = true;
        let validationMessage = "";

        $("#tblDynamicItems tbody tr").each(function (index) {
            const itemCode = $(this).find(".txt-item-code").val().trim();
            const qtyStr = $(this).find(".txt-qty").val();
            const priceStr = $(this).find(".txt-price").val();
            const gstStr = $(this).find(".txt-gst").val();

            if (!itemCode) {
                isValid = false;
                validationMessage = `Row ${index + 1}: Item Code is required.`;
                $(this).find(".txt-item-code").addClass("is-invalid");
                return false;
            } else {
                $(this).find(".txt-item-code").removeClass("is-invalid");
            }

            const qty = parseInt(qtyStr);
            if (isNaN(qty) || qty <= 0) {
                isValid = false;
                validationMessage = `Row ${index + 1}: Quantity must be greater than 0.`;
                $(this).find(".txt-qty").addClass("is-invalid");
                return false;
            } else {
                $(this).find(".txt-qty").removeClass("is-invalid");
            }

            const price = parseFloat(priceStr);
            if (isNaN(price) || price < 0) {
                isValid = false;
                validationMessage = `Row ${index + 1}: Price cannot be negative.`;
                $(this).find(".txt-price").addClass("is-invalid");
                return false;
            } else {
                $(this).find(".txt-price").removeClass("is-invalid");
            }

            const gst = parseFloat(gstStr);
            if (isNaN(gst) || gst < 0 || gst > 100) {
                isValid = false;
                validationMessage = `Row ${index + 1}: GST must be between 0 and 100.`;
                $(this).find(".txt-gst").addClass("is-invalid");
                return false;
            } else {
                $(this).find(".txt-gst").removeClass("is-invalid");
            }

            items.push({
                itemCode: itemCode,
                qty: qty,
                price: price,
                gst: gst
            });
        });

        if (!isValid) {
            showToast("error", validationMessage);
            return;
        }

        if (items.length === 0) {
            showToast("warning", "Please add at least one item row to submit.");
            return;
        }

        $.ajax({
            url: "/Item/Save",
            type: "POST",
            contentType: "application/json",
            data: JSON.stringify({ items: items }),
            dataType: "json",
            success: function (response) {
                if (response.success) {
                    showToast("success", response.message || "Items saved successfully.");
                    $("#tblDynamicItems tbody").empty();
                    addRow();
                    loadItems();
                } else {
                    showToast("error", response.message || "Unable to save items.");
                }
            },
            error: function (xhr) {
                let errorMsg = "Unable to save items.";
                if (xhr.responseJSON && xhr.responseJSON.message) {
                    errorMsg = xhr.responseJSON.message;
                    if (xhr.responseJSON.errors && xhr.responseJSON.errors.length > 0) {
                        errorMsg += " " + xhr.responseJSON.errors.join(", ");
                    }
                }
                showToast("error", errorMsg);
            }
        });
    }

    // Toast helper
    function showToast(icon, message) {
        Swal.fire({
            toast: true,
            position: 'top-end',
            icon: icon,
            title: message,
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true
        });
    }
});
