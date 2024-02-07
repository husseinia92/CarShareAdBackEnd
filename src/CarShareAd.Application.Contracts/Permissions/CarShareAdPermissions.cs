namespace CarShareAd.Permissions;

public static class CarShareAdPermissions
{
    public const string GroupName = "CarShareAd";

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";

    public static class Advertisers
    {
        public const string Default = GroupName + ".Advertisers";
        public const string Create = Default + ".Create";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
    }
}
