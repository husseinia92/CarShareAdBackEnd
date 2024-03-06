$(document).ready(function () {
    var successMessage = $('#successMessage').val();
    if (successMessage === 'Success') {
        var l = abp.localization.getResource('CarShareAd');
        var message = l('SuccessSaveAdvertisementsSettingsMessage')
        abp.notify.success(message);
    }
});