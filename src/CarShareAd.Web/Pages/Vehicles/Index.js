$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var createModal = new abp.ModalManager(abp.appPath + 'Vehicles/CreateModal');
    var editModal = new abp.ModalManager(abp.appPath + 'Vehicles/EditModal');
    var showVehicleInfoModal = new abp.ModalManager(abp.appPath + 'Vehicles/ShowVehicleInfoModal');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val()
        };
    };

    var dataTable = $('#VehiclesTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[5, "desc"]],
            searching: true,
            scrollX: true,
            /*stateSave: true,*/
            ajax: abp.libs.datatables.createAjax(carShareAd.vehicles.vehicle.getList, getFilter),
            columnDefs: [
                {
                    title: l('UniqueNumber'),
                    data: "uniqueNumber"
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
                    title: l('TabletsCount'),
                    data: "tabletsCount"
                },
                {
                    title: l('AvgDailyWorkingHours'),
                    data: "avgDailyWorkingHours"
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
                    title: l('VehicleStatus'),
                    data: "status",
                    render: function (data) {
                        var statusText = l('Enum:DriverStatus.' + data);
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
                    title: l('Actions'),
                    rowAction: {
                        items:
                            [
                                {
                                    text: l('Edit'),
                                    visible: abp.auth.isGranted('CarShareAd.Vehicles.Edit'),
                                    action: function (data) {
                                        editModal.open({ id: data.record.id });
                                    }
                                },
                                {
                                    text: l('Delete'),
                                    visible: abp.auth.isGranted('CarShareAd.Vehicles.Delete'),
                                    confirmMessage: function (data) {
                                        return l('VehicleDeletionConfirmationMessage', data.record.driverName);
                                    },
                                    action: function (data) {
                                        carShareAd.vehicles.vehicle
                                            .delete(data.record.id)
                                            .then(function () {
                                                abp.notify.success(l('SuccessfullyDeleted'));
                                                dataTable.ajax.reload();
                                            });
                                    }
                                },
                                {
                                    text: l('ViewVehicleTablets'),
                                    visible: abp.auth.isGranted('CarShareAd.Vehicles.Edit'),
                                    action: function (data) {
                                        window.location.href = "Tablets?vehicleId="
                                            + data.record.id;
                                    }
                                },
                                {
                                    text: l('ViewTabletsHealthData'),
                                    visible: abp.auth.isGranted('CarShareAd.TabletsHealth'),
                                    action: function (data) {
                                        window.location.href = "TabletsHealth?vehicleId="
                                            + data.record.id;
                                    }
                                },
                                {
                                    text: l('ShowVehicleInformation'),
                                    visible: true,
                                    action: function (data) {
                                        showVehicleInfoModal.open({ id: data.record.id });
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

    createModal.onResult(function () {
        abp.notify.success(l('SuccessfullyAdded'));
        dataTable.ajax.reload();
    });

    editModal.onResult(function () {
        abp.notify.success(l('SuccessfullyEdited'));
        dataTable.ajax.reload();
    });

    $('#NewVehicleButton').click(function (e) {
        e.preventDefault();
        createModal.open();
    });
});
