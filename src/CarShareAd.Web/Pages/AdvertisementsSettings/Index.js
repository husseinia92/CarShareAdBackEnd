document.getElementById('saveAdvertisementsSettings').addEventListener('click', function () {
    handleFormSubmissionSuccess();
});

function handleFormSubmissionSuccess() {
    var l = abp.localization.getResource('CarShareAd');
    var successMessage = l('SuccessSaveAdvertisementsSettingsMessage')
    abp.notify.success(successMessage);
}