using CarShareAd.AdvertisementCounts;
using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisers;
using CarShareAd.LockModeFailedTrials;
using CarShareAd.ScanCounts;
using CarShareAd.Tablets;
using CarShareAd.TabletsHealth;
using CarShareAd.VehicleGeolocations;
using CarShareAd.Vehicles;
using CarShareAd.Voucher;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;

namespace CarShareAd.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class CarShareAdDbContext :
    AbpDbContext<CarShareAdDbContext>,
    IIdentityDbContext,
    ITenantManagementDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityDbContext and ITenantManagementDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityDbContext and ITenantManagementDbContext.
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    //Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    public DbSet<Advertisement> Advertisements { get; set; }
    public DbSet<AdvertisementLead> AdvertisementLeads { get; set; }
    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<Tablet> Tablets { get; set; }
    public DbSet<VehicleGeolocation> VehicleGeolocations { get; set; }
    public DbSet<AdvertisementCount> AdvertisementCounts { get; set; }
    public DbSet<AdvertisementSetting> AdvertisementsSettings { get; set; }
    public DbSet<Advertiser> Advertisers { get; set; }
    public DbSet<TabletHealth> TabletsHealth { get; set; }
    public DbSet<ScanCount> ScanCounts { get; set; }
    public DbSet<VoucherDownload> VoucherDownloads { get; set; }
    public DbSet<LockModeFailedTrial> LockModeFailedTrials { get; set; }
    #endregion

    public CarShareAdDbContext(DbContextOptions<CarShareAdDbContext> options)
        : base(options)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureFeatureManagement();
        builder.ConfigureTenantManagement();

        /* Configure your own tables/entities inside here */

        builder.Entity<Advertisement>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "Advertisements", CarShareAdConsts.DbSchema);
            b.HasMany(s => s.AdvertisementLeads).WithOne().HasForeignKey(x => x.AdvertisementId).OnDelete(DeleteBehavior.NoAction);
            b.Property(e => e.VoucherScanCount).HasDefaultValue(0);
            b.Property(e => e.LeadScanCount).HasDefaultValue(0);
            b.HasOne(s => s.Advertiser);
            b.ConfigureByConvention(); //auto configure for the base class props
        });
        builder.Entity<AdvertisementLead>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "AdvertisementLeads", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
        });
        builder.Entity<Vehicle>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "Vehicles", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(e => e.UniqueNumber).ValueGeneratedOnAdd();
            b.HasMany(s => s.Tablets).WithOne().HasForeignKey(f => f.VehicleId).OnDelete(DeleteBehavior.NoAction);
            b.HasOne(s => s.VehicleGeolocation).WithOne().HasForeignKey<VehicleGeolocation>(f => f.VehicleId).OnDelete(DeleteBehavior.NoAction);
        });
        builder.Entity<Tablet>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "Tablets", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(e => e.UniqueNumber).ValueGeneratedOnAdd();
            b.HasMany(m => m.Advertisements).WithMany(x => x.Tablets);
        });
        builder.Entity<VehicleGeolocation>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "VehicleGeolocations", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
        });

        builder.Entity<Advertiser>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "Advertisers", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.HasMany(x => x.Users);
        });
        builder.Entity<AdvertisementCount>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "AdvertisementCounts", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
        });
        builder.Entity<TabletHealth>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "TabletsHealth", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
        });

        builder.Entity<ScanCount>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "ScanCount", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.HasOne(s => s.Advertisement);
        });

        builder.Entity<VoucherDownload>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "VoucherDownloads", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.HasOne(s => s.Advertisement);
        });

        builder.Entity<LockModeFailedTrial>(b =>
        {
            b.ToTable(CarShareAdConsts.DbTablePrefix + "LockModeFailedTrials", CarShareAdConsts.DbSchema);
            b.ConfigureByConvention();
        });
    }
}
