$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var showTabletOffPeriods = new abp.ModalManager(abp.appPath + 'TabletsAnalyzeUsage/ShowTabletOffPeriods');
    var showTabletOnPeriods = new abp.ModalManager(abp.appPath + 'TabletsAnalyzeUsage/ShowTabletOnPeriods');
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
            order: [[0, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.tabletsAnalyzeUsage.tabletAnalyzeUsage.getList, getFilter),
            columnDefs: [
                {
                    title: l('TabletUniqueNumber'),
                    data: "tabletUniqueNumber"
                },
                {
                    title: l('Date'), data: "date",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString({
                                weekday: 'long', 
                                month: 'numeric',
                                day: 'numeric',
                                year: 'numeric'
                            });
                    }
                },
                {
                    title: l('CheckIn'),
                    data: "checkIn",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            })
                            .toLocaleString({
                                hour: 'numeric',
                                minute: 'numeric'
                            });
                    }
                },
                {
                    title: l('CheckOut'), data: "checkOut",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            })
                            .toLocaleString({
                                hour: 'numeric',
                                minute: 'numeric'
                            });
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
                },
                {
                    title: l('TabletOperationStatus'),
                    data: "tabletOperationStatus",
                    render: function (data) {
                        var statusText = l('Enum:TabletOperationStatus.' + data);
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
                },
                {
                    title: l('TotalDistance'),
                    data: "totalDistance"
                },
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('ShowTabletOnPeriods'),
                                    visible: true,
                                    action: function (data) {
                                        showTabletOnPeriods.open({
                                            tabletUniqueNumber: data.record.tabletUniqueNumber,
                                            date: data.record.date
                                        });
                                    }
                                },
                                {
                                    text: l('ShowTabletOffPeriods'),
                                    visible: true,
                                    action: function (data) {
                                        showTabletOffPeriods.open({
                                            tabletUniqueNumber: data.record.tabletUniqueNumber,
                                            date: data.record.date
                                        });
                                    }
                                }
                            ]
                    }
                }
            ]
        })
    );

    $("#StartDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#EndDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#Tablet_DDL").change(function () {
        dataTable.ajax.reload();
    });

    $('#TabletId').select2({
        language: {
            noResults: function () {
                return l('Select2NoResultsFoundMessage');
            }
        },
        escapeMarkup: function (markup) {
            return markup;
        }
    });

    $('#TabletId').on('select2:open', function () {
        let searchField = document.querySelector('.select2-container--open .select2-search__field');
        if (searchField) {
            searchField.focus();
        }
    });
});
