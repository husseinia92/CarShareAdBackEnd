using AutoMapper;
using CarShareAd.AdvertisementLeads;
using CarShareAd.Advertisements;
using CarShareAd.AdvertisementsLeads;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisers;
using CarShareAd.Enums;
using CarShareAd.Tablets;
using CarShareAd.TabletsHealth;
using CarShareAd.Vehicles;
using System;
using System.Linq;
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


        CreateMap<Tablet, TabletDto>()
                        .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src => src.VehicleId));
        CreateMap<UpdateTabletDto, Tablet>().Ignore(x => x.Advertisements);
        CreateMap<TabletSearchFilterDto, VehicleSearchFilterDto>();
        CreateMap<AdvertisementSetting, AdvertisementSettingDto>();
        CreateMap<AdvertisementLead, AdvertisementLeadDto>()
            .ForMember(d => d.LeadAdditionTime,
            opt => opt.MapFrom(s => s.CreationTime));
        CreateMap<AdvertisementSetting, AdvertisementSettingMobileDto>()
            .Ignore(e => e.NewsFeedUrls)
            .Ignore(e => e.WeatherUrls)
            .Ignore(e => e.EntertainmentUrls);
        CreateMap<TabletsHealthCreateDto, TabletHealth>();
        CreateMap<AddLeadDto, AdvertisementLead>()
           .ForMember(d => d.EmailAddress,
           opt => opt.MapFrom(s => s.LeadEmailAddress))
           .ForMember(d => d.PhoneNumber,
            opt => opt.MapFrom(s => s.LeadPhoneNumber));
        CreateMap<AdvertisementSearchFilterDto, AdvertiserSearchFilterDto>();
        CreateMap<Advertisement, AdvertisementMobileDto>();
        CreateMap<Tablet, TabletMobileDto>();
    }

    public class AdvertisementStatusResolver
        : IValueResolver<Advertisement, object, AdvertisementStatus>
    {
        public AdvertisementStatus Resolve(Advertisement source, object destination,
            AdvertisementStatus destMember, ResolutionContext context)
        {
            DateTime currentDate = DateTime.Now;

            if (currentDate >= source.StartDate && currentDate <= source.EndDate)
            {
                return AdvertisementStatus.Active;
            }
            else if (currentDate < source.StartDate)
            {
                return AdvertisementStatus.NotStarted;
            }
            else if (currentDate > source.EndDate)
            {
                return AdvertisementStatus.Expired;
            }
            else
            {
                return AdvertisementStatus.None;
            }
        }
    }
}
