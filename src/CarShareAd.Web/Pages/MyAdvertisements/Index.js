$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var showAdvertisementModal = new abp.ModalManager(abp.appPath + 'Advertisements/ShowAdvertisementModal');
    var showVoucherModal = new abp.ModalManager(abp.appPath + 'Advertisements/ShowVoucherModal');
    var showStatisticsModal = new abp.ModalManager(abp.appPath + 'MyAdvertisements/ShowStatisticsModal');

    var getFilter = function () {
        var idVal = "00000000-0000-0000-0000-000000000000";
        var hasQueryString = window.location.search !== '';
        if (hasQueryString) {
            var urlParams = new URLSearchParams(window.location.search);
            idVal = urlParams.get('id');
        }
        else {
            $('#btn-showAll').hide();
        }

        return {
            filter: $("input[name='Search']").val(),
            advertiserId: $("#AdvertiserId").val(),
            advertisementStatus: $("#AdvertisementStatus").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val(),
            id: idVal
        };
    };

    var dataTable = $('#MyAdvertisementsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[6, "desc"]],
            searching: true,
            scrollX: true,
            /*stateSave: true,*/
            ajax: abp.libs.datatables.createAjax(carShareAd.advertisements.myAdvertisement.getList, getFilter),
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
                                },
                                {
                                    text: l('ViewStatistics'),
                                    visible: true,
                                    action: function (data) {
                                        showStatisticsModal.open({
                                            id: data.record.id, name: data.record.name, status: data.record.advertisementStatus,
                                            startDate: data.record.startDate, endDate: data.record.endDate
                                        });
                                    }
                                }
                            ]
                    }
                }
            ]
        })
    );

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

    document.getElementById("btn-showAll").addEventListener("click", function () {
        window.location.href = "/MyAdvertisements";
    });
});
