$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var createModal = new abp.ModalManager(abp.appPath + 'Advertisements/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Advertisements/EditModal');
    var dataTable = $('#AdvertisementsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.advertisements.advertisement.getList),
            columnDefs: [
                {
                    title: l('AdvertismentName'),
                    data: "name"
                },
                {
                    title: l('AdvertisementType'),
                    data: "advertismentType",
                    render: function (data) {
                        return l('Enum:AdvertisementTypes.' + data);
                    }
                },
                {
                    title: l('Duration'),
                    data: "duration",
                },
                {
                    title: l('StartDate'), data: "startDate",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('EndDate'), data: "endDate",
                    render: function (data) {
                        return luxon
                            .DateTime
                            .fromISO(data, {
                                locale: abp.localization.currentCulture.name
                            }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                    }
                },
                {
                    title: l('Price'),
                    data: "price"
                },
                {
                    title: l('AdvertiserId'),
                    data: "advertiserId"
                },
                {
                    title: l('Url'),
                    data: "url"
                },
                {
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisements.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisements.Delete'),
                                    confirmMessage: function (data) {
                                        return l('VehicleDeletionConfirmationMessage', data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.vehicles.vehicle
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.info(l('SuccessfullyDeleted'));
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


    $('#NewAdvertisementButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });

});
