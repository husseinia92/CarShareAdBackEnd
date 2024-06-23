$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val()
        };
    };

    var dataTable = $('#BlockedUnlockModeTabletsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[0, "desc"]],
            searching: true,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.tablets.tablet.getList, getFilter),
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
                    title: l('BlockDate'), data: "blockDate",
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
                                    visible: abp.auth.isGranted('CarShareAd.Tablets.Delete'),
                                    confirmMessage: function (data) {
                                        return l('TabletDeletionConfirmationMessage',
                                            l('Enum:InstallationPlacement.' + data.record.installationPlacement),
                                            data.record.uniqueNumber,
                                            data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.tablets.tablet
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('TabletsSuccessfullyDeleted'));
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
});
