using CarShareAd.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace CarShareAd.Permissions;

public class CarShareAdPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CarShareAdPermissions.GroupName, L("Permission:CarShareAd"));
        //myGroup.AddPermission(CarShareAdPermissions.Dashboard.Host, L("Permission:Dashboard"), MultiTenancySides.Host);
        //myGroup.AddPermission(CarShareAdPermissions.Dashboard.Tenant, L("Permission:Dashboard"), MultiTenancySides.Tenant);

        var vehiclesPermission = myGroup.AddPermission(CarShareAdPermissions.Vehicles.Default, L("Permission:Vehicles"));
        vehiclesPermission.AddChild(CarShareAdPermissions.Vehicles.Create, L("Permission:Vehicles.Create"));
        vehiclesPermission.AddChild(CarShareAdPermissions.Vehicles.Edit, L("Permission:Vehicles.Edit"));
        vehiclesPermission.AddChild(CarShareAdPermissions.Vehicles.Delete, L("Permission:Vehicles.Delete"));

        var advertiserPermission = myGroup.AddPermission(CarShareAdPermissions.Advertisers.Default, L("Permission:Advertisers"));
        advertiserPermission.AddChild(CarShareAdPermissions.Advertisers.Create, L("Permission:Advertisers.Create"));
        advertiserPermission.AddChild(CarShareAdPermissions.Advertisers.Edit, L("Permission:Advertisers.Edit"));
        advertiserPermission.AddChild(CarShareAdPermissions.Advertisers.Delete, L("Permission:Advertisers.Delete"));

        var tabletPermission = myGroup.AddPermission(CarShareAdPermissions.Tablets.Default, L("Permission:Tablets"));
        tabletPermission.AddChild(CarShareAdPermissions.Tablets.Create, L("Permission:Tablets.Create"));
        tabletPermission.AddChild(CarShareAdPermissions.Tablets.Edit, L("Permission:Tablets.Edit"));
        tabletPermission.AddChild(CarShareAdPermissions.Tablets.Delete, L("Permission:Tablets.Delete"));

        var advertisementsPermission = myGroup.AddPermission(CarShareAdPermissions.Advertisements.Default, L("Permission:Advertisements"));
        advertisementsPermission.AddChild(CarShareAdPermissions.Advertisements.Create, L("Permission:Advertisements.Create"));
        advertisementsPermission.AddChild(CarShareAdPermissions.Advertisements.Edit, L("Permission:Advertisements.Edit"));
        advertisementsPermission.AddChild(CarShareAdPermissions.Advertisements.Delete, L("Permission:Advertisements.Delete"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CarShareAdResource>(name);
    }
}
