$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val()
        };
    };

    var dataTable = $('#BlockedUnlockModeTabletsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[4, "desc"]],
            searching: true,
            scrollX: true,
            /*stateSave: true,*/
            ajax: abp.libs.datatables.createAjax(carShareAd.tabletsLockMode.tabletLockMode.getList, getFilter),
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
                    title: l('TabletBlockDate'), data: "blockDate",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('UnblockTabletUnlock'),
                                    visible: abp.auth.isGranted('CarShareAd.BlockedUnlockModeTablets.UnblockUnlockModeTablet'),
                                    confirmMessage: function (data) {
                                        return l('TabletUnblockConfirmationMessage',
                                            data.record.tabletUniqueNumber,
                                            data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.tabletsLockMode.tabletLockMode
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('TabletsSuccessfullyUnblocked'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                }
                            ]
                    }
                }
            ]
        })
    );

    $("input[name='Search'").change(function () {
        dataTable.ajax.reload();
    });

    $("#StartDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#EndDate").change(function () {
        dataTable.ajax.reload();
    });
});
