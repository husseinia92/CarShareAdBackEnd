namespace CarShareAd.Permissions;

public static class CarShareAdPermissions
{
    public const string GroupName = "CarShareAd";

    //public static class Dashboard
    //{
    //    public const string DashboardGroup = GroupName + ".Dashboard";
    //    public const string Host = DashboardGroup + ".Host";
    //    public const string Tenant = GroupName + ".Tenant";
    //}

    public static class Advertisers
    {
        public const string Default = GroupName + ".Advertisers";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Vehicles
    {
        public const string Default = GroupName + ".Vehicles";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }
    public static class Advertisements
    {
        public const string Default = GroupName + ".Advertisements";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class Tablets
    {
        public const string Default = GroupName + ".Tablets";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class AdvertisementsSettings
    {
        public const string Default = GroupName + ".AdvertisementsSettings";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class AdvertisementsLeads
    {
        public const string Default = GroupName + ".AdvertisementsLeads";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }

    public static class TabletsHealth
    {
        public const string Default = GroupName + ".TabletsHealth";
    }

    public static class BlockedUnlockModeTablets
    {
        public const string Default = GroupName + ".BlockedUnlockModeTablets";
        public const string UnblockUnlockModeTablet = Default + ".UnblockUnlockModeTablet";
    }

    public static class TabletsAnalyzeUsage
    {
        public const string Default = GroupName + ".TabletsAnalyzeUsage";
    }

    public static class MyAdvertisements
    {
        public const string Default = GroupName + ".MyAdvertisement";
    }
}
