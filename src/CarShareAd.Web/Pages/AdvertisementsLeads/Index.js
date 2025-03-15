$(function () {
    var l = abp.localization.getResource('CarShareAd');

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
                order: [[4, "desc"]],
                searching: true,
                scrollX: true,
                /*stateSave: true,*/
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
                        title: l('LeadAdditionTime'), data: "creationTime",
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

    $('#AdvertisementId').select2({
        language: {
            noResults: function () {
                return l('Select2NoResultsFoundMessage');
            }
        },
        escapeMarkup: function (markup) {
            return markup;
        }
    });

    $('#AdvertisementId').on('select2:open', function () {
        let searchField = document.querySelector('.select2-container--open .select2-search__field');
        if (searchField) {
            searchField.focus();
        }
    });
});



