$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val(),
            tabletId: $("#TabletId").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val()
        };
    };

    var dataTable = $('#TabletsAnalyzeUsageTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[0, "desc"]],
            searching: true,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.tabletsAnalyzeUsage.tabletAnalyzeUsage.getList, getFilter),
            columnDefs: [
                {
                    title: l('Date'), data: "date",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('CheckIn'), data: "checkIn",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('CheckOut'), data: "checkOut",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('TotalWorkingHours'),
                    data: "totalWorkingHours"
                },
                {
                    title: l('TotalWorkingMinutes'),
                    data: "totalWorkingMinutes"
                },
                {
                    title: l('TotalOnHours'),
                    data: "totalOnHours"
                },
                {
                    title: l('TotalOnMinutes'),
                    data: "totalOnMinutes"
                },
                {
                    title: l('TotalOffHours'),
                    data: "totalOffHours"
                },
                {
                    title: l('TotalOffMinutes'),
                    data: "totalOffMinutes"
                }
            ]
        })
    );

    document.getElementById("btn-ResetFilter").addEventListener("click", function () {
        window.location.href = "/TabletsAnalyzeUsage";
    });

    $("#StartDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#EndDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#Tablet_DDL").change(function () {
        dataTable.ajax.reload();
    });
});
