$(function () {
    var l = abp.localization.getResource('CarShareAd');

    var getFilter = function () {
        var tabletIdVal = "00000000-0000-0000-0000-000000000000"
        var vehicleIdVal = "00000000-0000-0000-0000-000000000000"
        var hasQueryString = window.location.search !== '';
        if (hasQueryString) {
            var urlParams = new URLSearchParams(window.location.search);
            $('#Search_Start_Date').hide();
            $('#Search_End_Date').hide();
            $('#HealthType_DDL').hide();
            $('#TabletsHealthTable_filter').hide();
            $('.dataTable_footer').hide();
            tabletIdVal = urlParams.get('tabletId');
            vehicleIdVal = urlParams.get('vehicleId');
        }
        else {
            $('#btn-showAll').hide();
        }

        return {
            filter: $("input[name='Search']").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val(),
            healthType: $("#HealthType").val(),
            tabletId: tabletIdVal,
            vehicleId: vehicleIdVal
        };
    };

    function initializeDataTable() {
        var dataTable = $('#TabletsHealthTable').DataTable(
            abp.libs.datatables.normalizeConfiguration({
                serverSide: true,
                paging: true,
                order: [[0, "desc"]],
                searching: true,
                scrollX: true,
                ajax: abp.libs.datatables.createAjax(carShareAd.tabletsHealth.tabletHealth.getList, getFilter),
                columnDefs: [
                    {
                        title: l('TabletUniqueNumber'),
                        data: "tabletUniqueNumber"
                    },
                    {
                        title: l('VehicleUniqueNumber'),
                        data: "vehicleUniqueNumber"
                    },
                    {
                        title: l('DriverName'),
                        data: "driverName"
                    },
                    {
                        title: l('DriverPhoneNumber'),
                        data: "driverPhoneNumber"
                    },
                    {
                        title: l('RecentUpdateDate'), data: "recentUpdateDate",
                        render: function (data) {
                            return luxon
                                .DateTime
                                .fromISO(data, {
                                    locale: abp.localization.currentCulture.name
                                }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                        }
                    },
                    {
                        title: l('SecondsSinceLastUpdate'),
                        data: "secondsSinceLastUpdate"
                    },
                    {
                        title: l('HealthType'),
                        data: "healthType",
                        render: function (data) {
                            return l('Enum:HealthType.' + data);
                        }
                    },
                    {
                        title: l('HealthValue'),
                        data: "healthValue"
                    },
                    {
                        title: l('HealthUpdateStatus'),
                        data: "healthUpdateStatus",
                        render: function (data) {
                            var statusText = l('Enum:HealthUpdateStatus.' + data);
                            var statusStyle = '';
                            var backgroundColor = '';
                            switch (data) {
                                case 1: // Normally
                                    backgroundColor = 'green';
                                    break;
                                case 2: // Overdue
                                    backgroundColor = 'orange';
                                    break;
                                case 3: // Abnormally
                                    backgroundColor = 'red';
                                    break;
                                default:
                                    break;
                            }
                            statusStyle = 'background-color: ' + backgroundColor + '; color: #fff; padding: 4px 8px; border-radius: 10px; display: inline-block; font-weight: bold;';
                            return '<span style="' + statusStyle + '">' + statusText + '</span>';
                        }
                    },
                    {
                        title: l('HealthValueStatus'),
                        data: "healthValueStatus",
                        render: function (data) {
                            var statusText = l('Enum:HealthValueStatus.' + data);
                            var statusStyle = '';
                            var backgroundColor = '';
                            switch (data) {
                                case 1: // Good
                                    backgroundColor = 'green';
                                    break;
                                case 2: // Neutral
                                    backgroundColor = 'orange';
                                    break;
                                case 3: // Bad
                                    backgroundColor = 'red';
                                    break;
                                default:
                                    break;
                            }
                            statusStyle = 'background-color: ' + backgroundColor + '; color: #fff; padding: 4px 8px; border-radius: 10px; display: inline-block; font-weight: bold;';
                            return '<span style="' + statusStyle + '">' + statusText + '</span>';
                        }
                    }
                ]
            })
        );

        $("select[name='HealthType']").change(function () {
            dataTable.ajax.reload();
        });

        $("#StartDate").change(function () {
            dataTable.ajax.reload();
        });

        $("#EndDate").change(function () {
            dataTable.ajax.reload();
        });
    }

    initializeDataTable();

    $("input[name='Search'").change(function () {
        dataTable.ajax.reload();
    });

    document.getElementById("btn-showAll").addEventListener("click", function () {
        window.location.href = "/TabletsHealth";
    });
});



