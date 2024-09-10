using System.Threading.Tasks;
using CarShareAd.Localization;
using CarShareAd.MultiTenancy;
using CarShareAd.Permissions;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Identity.Web.Navigation;
using Volo.Abp.SettingManagement.Web.Navigation;
using Volo.Abp.TenantManagement.Web.Navigation;
using Volo.Abp.UI.Navigation;

namespace CarShareAd.Web.Menus;

public class CarShareAdMenuContributor : IMenuContributor
{
    public async Task ConfigureMenuAsync(MenuConfigurationContext context)
    {
        if (context.Menu.Name == StandardMenus.Main)
        {
            await ConfigureMainMenuAsync(context);
        }
    }

    private Task ConfigureMainMenuAsync(MenuConfigurationContext context)
    {
        var administration = context.Menu.GetAdministration();
        var l = context.GetLocalizer<CarShareAdResource>();

        context.Menu.Items.Insert(
            0,
            new ApplicationMenuItem(
                CarShareAdMenus.Home,
                l["Menu:Home"],
                "~/",
                icon: "fas fa-home",
                order: 0
            )
        );

        context.Menu.AddItem(
            new ApplicationMenuItem(
            "Advertisers",
            l["Menu:Advertisers"],
            icon: "fas fa-user-tie"
                ).AddItem(
                new ApplicationMenuItem(
                "Advertiser.Advertisers",
                l["Menu:Advertisers"],
                url: "/Advertisers"
                    ).RequirePermissions(CarShareAdPermissions.Advertisers.Default)
                )
          );

        context.Menu.AddItem(
            new ApplicationMenuItem(
            name: "Advertisements",
            displayName: l["Menu:Advertisements"],
            icon: "fas fa-image"
                ).AddItem(
                new ApplicationMenuItem(
                "Advertisement.Advertisements",
                l["Menu:Advertisements"],
                url: "/Advertisements"
                    )
                      ).RequirePermissions(CarShareAdPermissions.Advertisements.Default)

          );

        context.Menu.AddItem(
           new ApplicationMenuItem(
           name: "MyAdvertisements",
           displayName: l["Menu:MyAdvertisements"],
           icon: "fas fa-image"
               ).AddItem(
               new ApplicationMenuItem(
               "MyAdvertisement.MyAdvertisements",
               l["Menu:MyAdvertisements"],
               url: "/MyAdvertisements"
                   )
                     ).RequirePermissions(CarShareAdPermissions.MyAdvertisements.Default)

         );

        context.Menu.AddItem(
            new ApplicationMenuItem(
        "Vehicles",
        l["Menu:Vehicles"],
        icon: "fas fa-car"
        ).AddItem(
            new ApplicationMenuItem(
            "Vehicle.Vehicles",
            l["Menu:Vehicles"],
            url: "/Vehicles"
        ).RequirePermissions(CarShareAdPermissions.Vehicles.Default)
    )
);

        context.Menu.AddItem(
           new ApplicationMenuItem(
       "Tablets",
       l["Menu:Tablets"],
       icon: "fas fa-tablet"
       ).AddItem(
           new ApplicationMenuItem(
           "Tablet.Tablets",
           l["Menu:Tablets"],
           url: "/Tablets"
       ).RequirePermissions(CarShareAdPermissions.Vehicles.Default)
   )
);

        context.Menu.AddItem(
          new ApplicationMenuItem(
      "AdvertisementsSettings",
      l["Menu:AdvertisementsSettings"],
      icon: "fas fa-bars"
      ).AddItem(
          new ApplicationMenuItem(
          "AdvertisementSetting.AdvertisementsSettings",
          l["Menu:AdvertisementsSettings"],
          url: "/AdvertisementsSettings"
      ).RequirePermissions(CarShareAdPermissions.AdvertisementsSettings.Default)
  )
);

        context.Menu.AddItem(
          new ApplicationMenuItem(
      "AdvertisementsLeads",
      l["Menu:AdvertisementsLeads"],
      icon: "fas fa-magnet"
      ).AddItem(
          new ApplicationMenuItem(
          "AdvertisementLead.AdvertisementsLeads",
          l["Menu:AdvertisementsLeads"],
          url: "/AdvertisementsLeads"
      ).RequirePermissions(CarShareAdPermissions.AdvertisementsLeads.Default)
  )
);

        context.Menu.AddItem(
          new ApplicationMenuItem(
      "Monitoring",
      l["Menu:Monitoring"],
      icon: "fas fa-tv"
      ).AddItem(
          new ApplicationMenuItem(
          "Monitoring.TabletsHealth",
          l["Menu:TabletsHealth"],
          url: "/TabletsHealth"
      ).RequirePermissions(CarShareAdPermissions.TabletsHealth.Default)
      ).AddItem(
          new ApplicationMenuItem(
          "Monitoring.BlockedUnlockModeTablets",
          l["Menu:BlockedUnlockModeTablets"],
          url: "/BlockedUnlockModeTablets"
      ).RequirePermissions(CarShareAdPermissions.BlockedUnlockModeTablets.Default)
      )
      .AddItem(
          new ApplicationMenuItem(
          "Monitoring.TabletsAnalyzeUsage",
          l["Menu:TabletsAnalyzeUsage"],
          url: "/TabletsAnalyzeUsage"
      ).RequirePermissions(CarShareAdPermissions.TabletsAnalyzeUsage.Default)
      )
);

        if (MultiTenancyConsts.IsEnabled)
        {
            administration.SetSubItemOrder(TenantManagementMenuNames.GroupName, 1);
        }
        else
        {
            administration.TryRemoveMenuItem(TenantManagementMenuNames.GroupName);
        }

        administration.SetSubItemOrder(IdentityMenuNames.GroupName, 2);
        administration.SetSubItemOrder(SettingManagementMenuNames.GroupName, 3);

        return Task.CompletedTask;
    }
}
