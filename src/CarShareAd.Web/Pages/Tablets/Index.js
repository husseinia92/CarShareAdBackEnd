$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var editModal = new abp.ModalManager(abp.appPath + 'Tablets/EditModal');

    var getFilter = function () {
        var vehicleIdVal = "00000000-0000-0000-0000-000000000000"
        var hasQueryString = window.location.search !== '';
        if (hasQueryString) {
            var urlParams = new URLSearchParams(window.location.search);
            vehicleIdVal = urlParams.get('vehicleId');
        }
        else {
            $('#btn-showAll').hide();
        }

        return {
            filter: $("input[name='Search']").val(),
            vehicleId: vehicleIdVal,
            tabletNatureType: $("#TabletNatureType").val()
        };
    };

    var dataTable = $('#TabletsTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[3, "desc"]],
            searching: true,
            scrollX: true,
            stateSave: true,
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
                    title: l('InstallationPlacement'),
                    data: "installationPlacement",
                    render: function (data) {
                        return l('Enum:InstallationPlacement.' + data);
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
                    title: l('HoursSinceLastAdvertisementsSync'),
                    data: "hoursSinceLastAdvertisementsSync"
                },
                {
                    title: l('AdvertisementsSyncStatus'),
                    data: "advertisementsSyncStatus",
                    render: function (data) {
                        var statusText = l('Enum:AdvertisementsSyncStatus.' + data);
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
                            case 4: // WaitingFirstSync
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
                    title: l('TabletStatus'),
                    data: "status",
                    render: function (data) {
                        var statusText = l('Enum:TabletStatus.' + data);
                        var statusStyle = '';
                        var backgroundColor = '';
                        switch (data) {
                            case 1: // Active
                                backgroundColor = 'green';
                                break;
                            case 2: // InActive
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
                    title: l('DriverName'),
                    data: "driverName"
                },
                {
                    title: l('DriverPhoneNumber'),
                    data: "driverPhoneNumber"
                },
                {
                    title: l('VehicleUniqueNumber'),
                    data: "vehicleUniqueNumber"
                },
                {
                    title: l('TabletLockModeStatus'),
                    data: "lockModeStatus",
                    render: function (data) {
                        var statusText = l('Enum:TabletLockModeStatus.' + data);
                        var statusStyle = '';
                        var backgroundColor = '';
                        switch (data) {
                            case 0: // Unknown
                                backgroundColor = 'orange';
                                break;
                            case 1: // Locked
                                backgroundColor = 'green';
                                break;
                            case 2: // Unlocked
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
                    title: l('LockUnlockModeDate'), data: "lockUnlockModeDate",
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
                                },
                                {
                                    text: l('ViewTabletHealthData'),
                                    visible: abp.auth.isGranted('CarShareAd.TabletsHealth'),
                                    action: function (data) {
                                        window.location.href = "TabletsHealth?tabletId="
                                            + data.record.id;
                                    }
                                },
                                {
                                    text: l('ViewRunningAdvertisements'),
                                    visible: abp.auth.isGranted('CarShareAd.Advertisements'),
                                    action: function (data) {
                                        window.location.href = "Advertisements?tabletId="
                                            + data.record.id + "&advertisementStatus=2";
                                    }
                                },
                                {
                                    text: l('FlushTabletAdvertisements'),
                                    visible: abp.auth.isGranted('CarShareAd.Tablets.Delete'),
                                    confirmMessage: function (data) {
                                        return l('FlushTabletAdvertisementsConfirmationMessage',
                                            l('Enum:InstallationPlacement.' + data.record.installationPlacement),
                                            data.record.uniqueNumber,
                                            data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.tablets.tablet
                                            .flushTabletAdvertisements(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('TabletsSuccessfullyFlushed'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                },
                                {
                                    text: l('ResetTablet'),
                                    visible: abp.auth.isGranted('CarShareAd.Tablets.Delete'),
                                    confirmMessage: function (data) {
                                        return l('ResetTabletConfirmationMessage',
                                            l('Enum:InstallationPlacement.' + data.record.installationPlacement),
                                            data.record.uniqueNumber,
                                            data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.tablets.tablet
                                            .reset(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('TabletsSuccessfullyReseted'));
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
        abp.notify.success(l('TabletsSuccessfullyEdited'));
        dataTable.ajax.reload();
    });

    document.getElementById("btn-showAll").addEventListener("click", function () {
        window.location.href = "/Tablets";
    });

    $("select[name='TabletNatureType']").change(function () {
        dataTable.ajax.reload();
    });
});
