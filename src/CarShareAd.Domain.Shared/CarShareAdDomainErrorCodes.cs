namespace CarShareAd;

public static class CarShareAdDomainErrorCodes
{
    public const string WrongVehicleUniqueNumber = "CarShareAd:00001";
    public const string WrongTabletStatusForNewVehicle = "CarShareAd:00002";
    public const string WrongVehicleTabletsStatus = "CarShareAd:00003";
    public const string InvalidURL = "CarShareAd:00004";
    public const string NotAuthorizedToViewLeads = "CarShareAd:00005";
    public const string EndDateMustBeGreaterThanStartDate = "CarShareAd:00006";
    public const string LeadDoesNotBelongsToAdvertiser = "CarShareAd:00007";
    public const string AdvertiserHasActiveAdvertisement = "CarShareAd:00008";
}
