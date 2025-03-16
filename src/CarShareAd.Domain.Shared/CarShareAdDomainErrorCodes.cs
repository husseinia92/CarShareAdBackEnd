namespace CarShareAd;

public static class CarShareAdDomainErrorCodes
{
    public const string WrongVehicleUniqueNumber = "CarShareAd:00001";
    public const string WrongTabletStatusForNewVehicle = "CarShareAd:00002";
    public const string WrongVehicleTabletsStatus = "CarShareAd:00003";
    public const string InvalidURL = "CarShareAd:00004";
    public const string NotAuthorized = "CarShareAd:00005";
    public const string EndDateMustBeGreaterThanStartDate = "CarShareAd:00006";
    public const string LeadDoesNotBelongsToAdvertiser = "CarShareAd:00007";
    public const string AdvertiserHasActiveAdvertisement = "CarShareAd:00008";
    public const string InvalidAdvertisementVideoMimeType = "CarShareAd:00009";
    public const string InvalidAdvertisementImageMimeType = "CarShareAd:00010";
    public const string AdvertisementEndDateMustBeGreaterThanStartDate = "CarShareAd:00011";
    public const string InvalidAdvertisementDates = "CarShareAd:00012";
    public const string InvalidAdvertisementVoucherImageMimeType = "CarShareAd:00013";
    public const string UpdateAdvertisementVoucherRollback = "CarShareAd:00014";
    public const string WrongTabletInstallationPlacement = "CarShareAd:00015";
    public const string WrongInstallationPlacementValue = "CarShareAd:00016";
    public const string InvalidTabletId = "CarShareAd:00017";
    public const string WrongTabletHealthValue = "CarShareAd:00018";
    public const string UnlockTabletModeIsBlocked = "CarShareAd:00019";
    public const string UnlockTabletModeIsDisabled = "CarShareAd:00020";
    public const string InvalidAdvertisementSettings = "CarShareAd:00021";
    public const string InvalidVehicleGeolocationLatitude = "CarShareAd:00022";
    public const string InvalidVehicleGeolocationLongitude = "CarShareAd:00023";
    public const string InvalidVehicleId = "CarShareAd:00024";
    public const string InvalidVehicleStatus = "CarShareAd:00025";
    public const string InvalidAdvertiserLogoImageMimeType = "CarShareAd:00026";
    public const string StartDateRequired = "CarShareAd:00027";
    public const string StartDateMustNotBeforeCreationDate = "CarShareAd:00028";
    public const string EndDateMustNotGreaterThanCurrentDate = "CarShareAd:00029";
    public const string InvalidFCMTabletId = "CarShareAd:00030";
    public const string InvalidAdvertiserPhoneNumberFormat = "CarShareAd:00031";
    public const string AdvertiserEmailAlreadyUsed = "CarShareAd:00032";
    public const string ChooseUser = "CarShareAd:00033";
    public const string ChooseAdvertisementDuration = "CarShareAd:00034";
}
