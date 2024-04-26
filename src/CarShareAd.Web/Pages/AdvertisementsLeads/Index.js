$(function () {
    var l = abp.localization.getResource('CarShareAd');

    var getFilter = function () {
        var idVal = "00000000-0000-0000-0000-000000000000"
        var hasQueryString = window.location.search !== '';
        if (hasQueryString) {
            var urlParams = new URLSearchParams(window.location.search);
            $('#Advertiser_DDL').hide();
            $('#Search_Start_Date').hide();
            $('#Search_End_Date').hide();
            $('#AdvertisementsLeadsTable_filter').hide();
            $('.dataTable_footer').hide();
            idVal = urlParams.get('id');
        }
        else {
            $('#btn-showAll').hide();
        }

        return {
            filter: $("input[name='Search']").val(),
            advertisementId: $("#AdvertisementId").val(),
            advertiserId: $("#AdvertiserId").val(),
            startDate: $("#StartDate").val(),
            endDate: $("#EndDate").val(),
            id: idVal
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

    document.getElementById("btn-showAll").addEventListener("click", function () {
        window.location.href = "/AdvertisementsLeads";
    });
});



