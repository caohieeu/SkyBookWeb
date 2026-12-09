var order

function assignDataToOrderDiv(data) {
    var strHtml = "";
    data.forEach(item => {
        let strItemHtml = "<tr>";
        strItemHtml += `<td class="fw-medium">` + item.name + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.email + "</td>";
        strItemHtml += `<td class="fw-medium">` + item.phoneNumber + "</td>";
        strItemHtml += `<td><span class="badge bg-light text-dark border">` + item.role + "</td>";
        strItemHtml += `<td class="text-end">`;
        strItemHtml += `<a href="/Admin/Order/Details?OrderId=${item.id}" class="btn btn-sm bg-success me-1" style="color:white">
                                <i class="bi bi-unlock-fill me-1"></i>Unlock
                            </a>`;
        strItemHtml += `<a href="/Admin/User/RoleManagement?userId=${item.id}" class="btn btn-sm bg-secondary me-1" style="color:white">
                                <i class="bi bi-person-badge me-1"></i>Role
                            </a>`;
        strItemHtml += `<a href="/Admin/User/ChangePassword?userId=${item.id}" class="btn btn-sm bg-warning me-1">
                                <i class="bi bi-key-fill me-1"></i>Password
                            </a>`;
        strItemHtml += "</td>";
        strItemHtml += "</tr>";

        strHtml += strItemHtml;
    });
    $(".table-data-user").html(strHtml);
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
            url: `${window.location.protocol}//${window.location.host}/api/user/GetAll`,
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
                console.error("AJAX load user data error: ", error)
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
