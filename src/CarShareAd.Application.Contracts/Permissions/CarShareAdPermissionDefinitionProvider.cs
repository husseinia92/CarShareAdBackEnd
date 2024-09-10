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

        var vehiclePermission = myGroup.AddPermission(CarShareAdPermissions.Vehicles.Default, L("Permission:Vehicles"));
        vehiclePermission.AddChild(CarShareAdPermissions.Vehicles.Create, L("Permission:Vehicles.Create"));
        vehiclePermission.AddChild(CarShareAdPermissions.Vehicles.Edit, L("Permission:Vehicles.Edit"));
        vehiclePermission.AddChild(CarShareAdPermissions.Vehicles.Delete, L("Permission:Vehicles.Delete"));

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

        var advertisementSettingPermission = myGroup.AddPermission(CarShareAdPermissions.AdvertisementsSettings.Default, L("Permission:AdvertisementsSettings"));
        advertisementSettingPermission.AddChild(CarShareAdPermissions.AdvertisementsSettings.Create, L("Permission:AdvertisementsSettings.Create"));
        advertisementSettingPermission.AddChild(CarShareAdPermissions.AdvertisementsSettings.Edit, L("Permission:AdvertisementsSettings.Edit"));
        advertisementSettingPermission.AddChild(CarShareAdPermissions.AdvertisementsSettings.Delete, L("Permission:AdvertisementsSettings.Delete"));

        var advertisementLeadPermission = myGroup.AddPermission(CarShareAdPermissions.AdvertisementsLeads.Default, L("Permission:AdvertisementsLeads"));
        advertisementLeadPermission.AddChild(CarShareAdPermissions.AdvertisementsLeads.Create, L("Permission:AdvertisementsLeads.Create"));
        advertisementLeadPermission.AddChild(CarShareAdPermissions.AdvertisementsLeads.Edit, L("Permission:AdvertisementsLeads.Edit"));
        advertisementLeadPermission.AddChild(CarShareAdPermissions.AdvertisementsLeads.Delete, L("Permission:AdvertisementsLeads.Delete"));

        myGroup.AddPermission(CarShareAdPermissions.TabletsHealth.Default, L("Permission:TabletsHealth"));   
        
        var blockedUnlockModeTablets = myGroup.AddPermission(CarShareAdPermissions.BlockedUnlockModeTablets.Default, L("Permission:BlockedUnlockModeTablets"));
        blockedUnlockModeTablets.AddChild(CarShareAdPermissions.BlockedUnlockModeTablets.UnblockUnlockModeTablet, L("Permission:BlockedUnlockModeTablets.UnblockUnlockModeTablet"));

        myGroup.AddPermission(CarShareAdPermissions.TabletsAnalyzeUsage.Default, L("Permission:TabletsAnalyzeUsage"));

        myGroup.AddPermission(CarShareAdPermissions.MyAdvertisements.Default, L("Permission:MyAdvertisements"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CarShareAdResource>(name);
    }
}
