$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var createModal = new abp.ModalManager(abp.appPath + 'Advertisements/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Advertisements/EditModal');
    var showAdvertisementModal = new abp.ModalManager(abp.appPath + 'Advertisements/ShowAdvertisementModal');
    var showVoucherModal = new abp.ModalManager(abp.appPath + 'Advertisements/ShowVoucherModal');
    var getFilter = function () {
        var defaultId = "00000000-0000-0000-0000-000000000000";
        var advertiserIdVal = defaultId;
        var tabletIdVal = defaultId;
        var hasQueryString = window.location.search !== '';
        if (hasQueryString) {
            var urlParams = new URLSearchParams(window.location.search);
            advertiserIdVal = urlParams.get('advertiserId') || defaultId;
            tabletIdVal = urlParams.get('tabletId') || defaultId;
        }
        else {
            $('#btn-showAll').hide();
        }

        return {
            filter: $("input[name='Search']").val(),
            advertiserId: advertiserIdVal,
            tabletId: tabletIdVal,
            advertisementStatus: $("#AdvertisementStatus").val(),
            advertisementNatureType: $("#AdvertisementNatureType").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val()
        };
    };

    var dataTable = $('#AdvertisementsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[7, "desc"]],
            searching: true,
            scrollX: true,
            /*stateSave: true,*/
            ajax: abp.libs.datatables.createAjax(carShareAd.advertisements.advertisement.getList, getFilter),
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
                    title: l('AdvertisementStatus'),
                    data: "advertisementStatus",
                    render: function (data) {
                        var statusText = l('Enum:AdvertisementStatus.' + data);
                        var statusStyle = '';
                        var backgroundColor = '';
                        switch (data) {
                            case 1: // Not Started
                                backgroundColor = 'purple';
                                break;
                            case 2: // Active
                                backgroundColor = 'green';
                                break;
                            case 3: // Expired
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
                    title: l('Price'),
                    data: "price"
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
                    title: l('AdvertiserName'),
                    data: "advertiserName"
                },
                {
                    title: l('AdvertiserPhoneNumber'),
                    data: "advertiserPhoneNumber"
                },
                {
                    title: l('AdvertiserEmail'),
                    data: "advertiserEmail"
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
                                },
                                {
                                    text: l('ShowAdvertisement'),
                                    visible: true,
                                    action: function (data) {
                                        $('#loader').show();
                                        showAdvertisementModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('ShowVoucher'),
                                    visible: true,
                                    action: function (data) {
                                        $('#loader').show();
                                        showVoucherModal.open({ id: data.record.id });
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

    document.getElementById("btn-showAll").addEventListener("click", function () {
        window.location.href = "/Advertisements";
    });

    $("select[name='AdvertisementNatureType']").change(function () {
        dataTable.ajax.reload();
    });

    $("select[name='AdvertisementStatus']").change(function () {
        dataTable.ajax.reload();
    });

    $("#StartDate").change(function () {
        dataTable.ajax.reload();
    });

    $("#EndDate").change(function () {
        dataTable.ajax.reload();
    });

    showAdvertisementModal.onOpen(function () {
        $('#loader').hide(); 
    });

    showVoucherModal.onOpen(function () {
        $('#loader').hide(); 
    });
});
