using AutoMapper;
using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsLeads;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisers;
using CarShareAd.LockModeFailedTrials;
using CarShareAd.Resolvers;
using CarShareAd.Tablets;
using CarShareAd.TabletsAnalyzeUsage;
using CarShareAd.TabletsHealth;
using CarShareAd.TabletsLockMode;
using CarShareAd.VehicleGeolocations;
using CarShareAd.Vehicles;
using System;
using Volo.Abp.AutoMapper;

namespace CarShareAd;

public class CarShareAdApplicationAutoMapperProfile : Profile
{
    public CarShareAdApplicationAutoMapperProfile()
    {
        /* You can configure your AutoMapper mapping configuration here.
         * Alternatively, you can split your mapping configurations
         * into multiple profile classes for a better organization. */

        CreateMap<Advertiser, AdvertiserDto>();
        CreateMap<CreateUpdateAdvertiserDto, Advertiser>()
            .Ignore(x => x.Users);

        CreateMap<Vehicle, VehicleDto>();
        CreateMap<CreateVehicleDto, Vehicle>()
            .Ignore(x => x.Tablets)
            .Ignore(x => x.VehicleGeolocation);

        CreateMap<Advertisement, AdvertisementDto>()
            .ForMember(dest => dest.AdvertisementStatus,
            opt => opt.MapFrom<AdvertisementStatusResolver>());

        CreateMap<CreateAdvertisementDto, Advertisement>()
            .Ignore(x => x.Tablets)
            .Ignore(x => x.AdvertisementLeads);

        CreateMap<UpdateAdvertisementDto, Advertisement>()
            .Ignore(x => x.Tablets)
            .Ignore(x => x.AdvertisementLeads);


        CreateMap<Tablet, TabletDto>();
        CreateMap<UpdateTabletDto, Tablet>().Ignore(x => x.Advertisements);
        CreateMap<TabletSearchFilterDto, VehicleSearchFilterDto>();
        CreateMap<AdvertisementSetting, AdvertisementSettingDto>();
        CreateMap<AdvertisementLead, AdvertisementLeadDto>()
            .ForMember(d => d.LeadAdditionTime,
            opt => opt.MapFrom(s => s.CreationTime));
        CreateMap<AdvertisementSetting, AdvertisementSettingMobileDto>()
            .Ignore(e => e.NewsFeedUrls)
            .Ignore(e => e.WeatherUrls)
            .Ignore(e => e.EntertainmentUrls)
            .ForMember(e => e.DefaultAdvertisementId, opt => opt.MapFrom(s => s.Id));
        CreateMap<TabletsHealthCreateDto, TabletHealth>();
        CreateMap<AddLeadDto, AdvertisementLead>()
           .ForMember(d => d.EmailAddress,
           opt => opt.MapFrom(s => s.LeadEmailAddress))
           .ForMember(d => d.PhoneNumber,
            opt => opt.MapFrom(s => s.LeadPhoneNumber));
        CreateMap<AdvertisementSearchFilterDto, AdvertiserSearchFilterDto>();
        CreateMap<Advertisement, AdvertisementMobileDto>();
        CreateMap<Tablet, TabletMobileDto>();
        CreateMap<TabletHealth, TabletHealthDto>()
     .ForMember(d => d.RecentUpdateDate,
                opt => opt.MapFrom(s =>
                    s.LastModificationTime > s.CreationTime ?
                    s.LastModificationTime : s.CreationTime))
     .ForMember(d => d.SecondsSinceLastUpdate,
                opt => opt.MapFrom(s =>
                    (DateTime.Now - (s.LastModificationTime > s.CreationTime ?
                                          s.LastModificationTime :
                                          s.CreationTime)).Value.TotalSeconds))
     .ForMember(d => d.HealthValue, opt => opt.MapFrom(s => s.Value))
     .ForMember(d => d.HealthType, opt => opt.MapFrom(s => s.Type));
        CreateMap<TabletHealthSearchFilterDto, TabletSearchFilterDto>();
        CreateMap<TabletDto, TabletHealthDto>()
            .ForMember(d => d.TabletUniqueNumber, opt => opt.MapFrom(s => s.UniqueNumber))
            .ForMember(d => d.TabletId, opt => opt.MapFrom(s => s.Id));
        CreateMap<LockModeFailedTrial, TabletsUnlockModeBlockedDto>();
        CreateMap<TabletsUnlockModeBlockSearchFilterDto, TabletSearchFilterDto>();
        CreateMap<UpdateVehicleGeolocationDto, VehicleGeolocation>();
        CreateMap<UpdateVehicleGeolocationDto, VehicleGeolocationDto>();
        CreateMap<TabletAnalyzeUsageSearchFilterDto, TabletUsageInputDto>();
    }
}
