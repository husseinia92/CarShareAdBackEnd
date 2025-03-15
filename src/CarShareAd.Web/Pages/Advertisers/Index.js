$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var createModal = new abp.ModalManager(abp.appPath + 'Advertisers/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Advertisers/EditModal');
    var viewAdvertiserUsersModal = new abp.ModalManager(abp.appPath + 'Advertisers/UsersModal');
    var linkUserWithAdvertiserModal = new abp.ModalManager(abp.appPath + 'Advertisers/LinkUserWithAdvertiserModal');

    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val()
        };
    };
    var dataTable = $('#AdvertisersTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[4, "desc"]],
            searching: true,
            scrollX: true,
            /*stateSave: true,*/
            ajax: abp.libs.datatables.createAjax(carShareAd.advertisers.advertiser.getList, getFilter),
            columnDefs: [
                {
                    title: l('Name'),
                    data: "name"
                },
                {
                    title: l('Email'),
                    data: "email",
                },
                {
                    title: l('CommercialNumber'),
                    data: "commercialNumber",
                },
                {
                    title: l('PhoneNumber'),
                    data: "phoneNumber"
                },
                {
                    title: l('CreationTime'), data: "creationTime",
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
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisers.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisers.Delete'), 
                                    confirmMessage: function (data) {
                                        return l(
                                            'AdvertiserDeletionConfirmationMessage',
                                            data.record.name
                                        );
                                    },
                                    action: function (data) {
                                        carShareAd.advertisers.advertiser
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.success(
                                                    l('AdvertiserSuccessfullyDeleted')
                                                );
                                                dataTable.ajax.reload();
                                            });
                                    }
                                },
                                {
                                    text: l('ViewAdvertisements'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisers.Edit'),
                                    action: function (data) {
                                        window.location.href = "Advertisements?advertiserId="
                                            + data.record.id;
                                    }
                                },
                                {
                                    text: l('ViewAdvertiserUsers'),
                                    visible: true,
                                    action: function (data) {
                                        viewAdvertiserUsersModal.open({
                                            id: data.record.id
                                        });
                                    }
                                },
                                {
                                    text: l('LinkUserWithAdvertiser'),
                                    visible: true,
                                    action: function (data) {
                                        linkUserWithAdvertiserModal.open({
                                            id: data.record.id
                                        });
                                    }
                                }
                            ]
                    }
                },
            ]
        })
    );

    $("input[name='Search'").change(function () {
        dataTable.ajax.reload();
    });
    createModal.onResult(function () {
        abp.notify.success(l('AdvertiserSuccessfullyAdded'));
        dataTable.ajax.reload();
    });
    editModal.onResult(function () {
        abp.notify.success(l('AdvertiserSuccessfullyEdited'));
        dataTable.ajax.reload();
    });
    $('#NewAdvertiserButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
    linkUserWithAdvertiserModal.onResult(function () {
        abp.notify.success(l('UserLinkedToAdvertiserSuccessfully'));
        dataTable.ajax.reload();
    });
});
