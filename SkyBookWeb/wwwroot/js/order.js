var order

function assignDataToOrderDiv(data) {
    var strHtml = "";
    data.forEach(item => {
        let strItemHtml = "<tr>";
        strItemHtml += `<td class="fw-medium">` + item.id + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.name + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.phoneNumber + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.applicationUser.email + "</td>";
        strItemHtml += `<td class="fw-medium">` +
            (function () {
            var bg = '#f1f5f9', fg = '#475569';
            var data = item.orderStatus;
            if (data === 'Approved') { bg = '#d1fae5'; fg = '#047857'; }
            else if (data === 'Processing') { bg = '#fef3c7'; fg = '#b45309'; }
            else if (data === 'Shipped') { bg = '#dbeafe'; fg = '#1d4ed8'; }
            else if (data === 'Cancelled') { bg = '#ffe4e6'; fg = '#be123c'; }
            else if (data === 'Refunded') { bg = '#fce7f3'; fg = '#9f1239'; }
            return '<span style="display:inline-flex;align-items:center;font-size:12px;font-weight:500;padding:3px 10px;border-radius:4px;background:' + bg + ';color:' + fg + '">' + data + '</span>';
            })()
        + "</td>";
        strItemHtml += `<td class="fw-medium">` + new Date(item.orderDate).toLocaleDateString() + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.orderTotal + "</td>";
        strItemHtml += `<td class="text-end">`;
        strItemHtml += `<a href="/Admin/Order/Details?OrderId=${item.id}" class="btn btn-sm btn-outline-success me-1">
                                <i class="bi bi-pencil-square me-1"></i>Details
                            </a>`;
        strItemHtml += "</td>";
        strItemHtml += "</tr>";

        strHtml += strItemHtml;
    });
    $(".table-data-order").html(strHtml);
}

function changeIconColumn(iconClassName) {
    let icon = $(this).find("i")[0];
    if (icon.classList.contains("bi-arrow-up")) {
        icon.classList.remove("bi-arrow-up")
        icon.classList.add("bi-arrow-down")
    }
    else {
        icon.classList.remove("bi-arrow-down")
        icon.classList.add("bi-arrow-up")
    }
}

function loadData(queryParams) {
    $(document).ready(function () {

        $.ajax({
            type: "GET",
            url: `${window.location.protocol}//${window.location.host}/api/order/GetAll`,
            data: {
                search: queryParams?.search,
                pageIndex: queryParams?.pageIndex,
                pageSize: queryParams?.pageSize,
                sort: queryParams?.sort,
                status: queryParams?.status
            },
            dataType: "json",
            success: function (data) {
                console.log(data);
                assignDataToOrderDiv(data)
            },
            error: function (error) {
                console.error("AJAX load order data error: ", error)
            }
        })
    })
}

loadData();

$('#submitSearch').click(function () {
    console.log($('#filterStatus').val());
    var searchValue = {
        search: $('#search-inp').val(),
        sort: $('#nameType').val() + $('#orderBy').val(),
        pageIndex: 1,
        pageSize: 10,
        status: $('#filterStatus').val()
    }

    loadData(searchValue)
})
