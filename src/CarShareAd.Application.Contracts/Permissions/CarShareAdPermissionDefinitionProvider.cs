using CarShareAd.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace CarShareAd.Permissions;

public class CarShareAdPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(CarShareAdPermissions.GroupName);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(CarShareAdPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<CarShareAdResource>(name);
    }
}
