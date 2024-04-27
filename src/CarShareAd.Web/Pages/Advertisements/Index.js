$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var createModal = new abp.ModalManager(abp.appPath + 'Advertisements/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Advertisements/EditModal');
    var dataTable = $('#AdvertisementsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[0, "desc"]],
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
                        return l('Enum:AdvertisementType.' + data);
                    }
                },
                {
                    title: l('AdvertiserName'),
                    data: "advertiser.name"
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
                                        return l('AdvertisementDeletionConfirmationMessage', data.record.name);
                                    },
                                    action: function (data) {
                                        carShareAd.advertisements.advertisement
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('AdvertisementSuccessfullyDeleted'));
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

    createModal.onResult(function () {
        abp.notify.success(l('AdvertisementSuccessfullyAdded'));
        dataTable.ajax.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('AdvertisementSuccessfullyEdited'));
        dataTable.ajax.reload();
    });
});
