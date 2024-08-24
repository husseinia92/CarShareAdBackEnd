using AutoMapper;
using CarShareAd.Vehicles;
using CarShareAd.Advertisers;
using CarShareAd.Tablets;
using static CarShareAd.Web.Pages.Tablets.EditModalModel;
using CarShareAd.AdvertisementsSettings;
using CarShareAd.Advertisements;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;

namespace CarShareAd.Web;

public class CarShareAdWebAutoMapperProfile : Profile
{
    public CarShareAdWebAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Web project.
        CreateMap<AdvertiserDto, CreateUpdateAdvertiserDto>();
        CreateMap<AdvertisementDto, CreateAdvertisementDto>();
        CreateMap<AdvertisementDto, UpdateAdvertisementDto>()
            .ForMember(dest => dest.IsDemoAdvertisement, opt => opt.MapFrom(src => src.IsDemo));
        CreateMap<VehicleDto, UpdateVehicleDto>();
        CreateMap<TabletDto, UpdateTabletDto>();
        CreateMap<TabletDto, UpdateTabletDtoViewModel>()
            .ForMember(dest => dest.Vehicle,opt => opt.MapFrom(src => src.VehicleUniqueNumber))
            .ForMember(dest => dest.IsDemoTablet, opt => opt.MapFrom(src => src.IsDemo));
        CreateMap<UpdateTabletDtoViewModel, UpdateTabletDto>().ForMember(dest => dest.VehicleUniqueNumber,
            opt => opt.MapFrom(src => src.Vehicle));
        CreateMap<AdvertisementSetting, CreateUpdateAdvertisementSettingDto>()
            .ForMember(
                dest => dest.NewsFeedUrl1,
                opt => opt.MapFrom(src => GetNthUrl(src.NewsFeedUrls, 1)))
            .ForMember(
                dest => dest.NewsFeedUrl2,
                opt => opt.MapFrom(src => GetNthUrl(src.NewsFeedUrls, 2)))
            .ForMember(
                dest => dest.NewsFeedUrl3,
                opt => opt.MapFrom(src => GetNthUrl(src.NewsFeedUrls, 3)))
             .ForMember(
                dest => dest.WeatherUrl1,
                opt => opt.MapFrom(src => GetNthUrl(src.WeatherUrls, 1)))
            .ForMember(
                dest => dest.WeatherUrl2,
                opt => opt.MapFrom(src => GetNthUrl(src.WeatherUrls, 2)))
            .ForMember(
                dest => dest.WeatherUrl3,
                opt => opt.MapFrom(src => GetNthUrl(src.WeatherUrls, 3)))
             .ForMember(
                dest => dest.EntertainmentUrl1,
                opt => opt.MapFrom(src => GetNthUrl(src.EntertainmentUrls, 1)))
            .ForMember(
                dest => dest.EntertainmentUrl2,
                opt => opt.MapFrom(src => GetNthUrl(src.EntertainmentUrls, 2)))
             .ForMember(
                dest => dest.EntertainmentUrl3,
                opt => opt.MapFrom(src => GetNthUrl(src.EntertainmentUrls, 3)))
            .ReverseMap();

        CreateMap<Tenant, TenantConfiguration>()
            .ForMember(dest => dest.NormalizedName, opt => opt.Ignore());
    }

    private static string GetNthUrl(string urls, int n)
    {
        var urlArray = urls?.Split(',');
        return urlArray != null && n > 0 && n <= urlArray.Length ? urlArray[n - 1].Trim() : string.Empty;
    }
}
