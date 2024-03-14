namespace CarShareAd;

public static class CarShareAdDomainErrorCodes
{
    /* You can add your business exception error codes here, as constants */
    public const string WrongVehicleUniqueNumber = "CarShareAd:00001";
    public const string WrongTabletStatusForNewVehicle = "CarShareAd:00002";
    public const string WrongVehicleTabletsStatus = "CarShareAd:00003";
    public const string InvalidURL = "CarShareAd:00004";
    public const string NotAuthorizedToViewLeads = "CarShareAd:00005";
    public const string EndDateMustBeGreaterThanStartDate = "CarShareAd:00006";
}
