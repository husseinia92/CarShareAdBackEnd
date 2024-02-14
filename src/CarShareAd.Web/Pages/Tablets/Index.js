$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var editModal = new abp.ModalManager(abp.appPath + 'Tablets/EditModal');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val(),
        };
    };

    var dataTable = $('#TabletsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[0, "desc"]],
            searching: true,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.tablets.tablet.getList, getFilter),
            columnDefs: [
                {
                    title: l('UniqueNumber'),
                    data: "uniqueNumber"
                },
                {
                    title: l('BrandName'),
                    data: "brandName"
                },
                {
                    title: l('DriverName'),
                    data: "driverName"
                },
                {
                    title: l('InstallationPlacement'),
                    data: "installationPlacement",
                    render: function (data) {
                        return l('Enum:InstallationPlacement.' + data);
                    }
                },
                {
                    title: l('AdvertisementsLastSyncDate'), data: "advertisementsLastSyncDate",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('Status'),
                    data: "status",
                    render: function (data) {
                        return l('Enum:TabletStatus.' + data);
                    }
                },
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('CarShareAd.Tablets.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('CarShareAd.Tablets.Delete'),
                                    confirmMessage: function (data) {
                                        return l('TabletDeletionConfirmationMessage',
                                            data.record.installationPlacement,
                                            data.record.uniqueNumber,
                                            data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.vehicles.vehicle
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.info(l('TabletsSuccessfullyDeleted'));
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

    editModal.onResult(function () {
        abp.notify.info(l('TabletsSuccessfullyEdited'));
        dataTable.ajax.reload();
    });

    $('#NewVehicleButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});
