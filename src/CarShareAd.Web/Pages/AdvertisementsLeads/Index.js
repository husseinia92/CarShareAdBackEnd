$(function () {
    var l = abp.localization.getResource('CarShareAd');
    var getFilter = function () {
        return {
            filter: $("input[name='Search']").val(),
            advertisementId: $("#AdvertisementId").val(),
            advertiserId: $("#AdvertiserId").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val()
        };
    };
    function updateEmptyTableMessage(customMessage) {
        var emptyTableElement = document.querySelector('.dataTables_empty');

        if (emptyTableElement) {
            emptyTableElement.textContent = customMessage;
        }
    }
    function initializeDataTable() {
        var dataTable = $('#AdvertisementsLeadsTable').DataTable(
            abp.libs.datatables.normalizeConfiguration({
                serverSide: true,
                paging: true,
                order: [[0, "desc"]],
                searching: true,
                scrollX: true,
                ajax: abp.libs.datatables.createAjax(carShareAd.advertisementsLeads.advertisementLead.getList, getFilter),
                columnDefs: [
                    {
                        title: l('LeadName'),
                        data: "leadName"
                    },
                    {
                        title: l('EmailAddress'),
                        data: "emailAddress"
                    },
                    {
                        title: l('PhoneNumber'),
                        data: "phoneNumber"
                    },
                    {
                        title: l('Notes'),
                        data: "notes"
                    },
                    {
                        title: l('LeadAdditionTime'), data: "leadAdditionTime",
                        render: function (data) {
                            return luxon
                                .DateTime
                                .fromISO(data, {
                                    locale: abp.localization.currentCulture.name
                                }).toLocaleString(luxon.DateTime.DATETIME_SHORT);
                        }
                    }
                ]
            })
        );

        $('#AdvertisementsLeadsTable').on('draw.dt', function () {
            updateEmptyTableMessage(l('NoDataFound'));
        });

        $("select[name='AdvertisementId']").change(function () {
            dataTable.ajax.reload();
        });

        $("#StartDate").change(function () {
            dataTable.ajax.reload();
        });

        $("#EndDate").change(function () {
            dataTable.ajax.reload();
        });
    }

    initializeDataTable();

    $("input[name='Search'").change(function () {
        dataTable.ajax.reload();
    });
});



