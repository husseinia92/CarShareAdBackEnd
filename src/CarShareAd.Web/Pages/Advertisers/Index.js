$(function () {
    var l = abp.localization.getResource('BookStore');

    var dataTable = $('#AdvertisersTable').DataTable(
        abp.libs.datatables.normalizeConfiguration({
            serverSide: true,
            paging: true,
            order: [[1, "asc"]],
            searching: false,
            scrollX: true,
            ajax: abp.libs.datatables.createAjax(carShareAd.advertisers.advertiser.getList),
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
                }
            ]
        })
    );
});
