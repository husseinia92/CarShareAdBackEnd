using AutoMapper;
using CarShareAd.Advertisements;
using CarShareAd.Advertisers;
using CarShareAd.Vehicles;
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
        CreateMap<CreateUpdateVehicleDto, Vehicle>()
            .Ignore(x => x.Tablets)
            .Ignore(x => x.VehicleGeolocation);

        CreateMap<Advertisement, AdvertisementDto>();
        CreateMap<CreateAdvertisementDto, Advertisement>()
            .Ignore(x => x.Tablets)
            .Ignore(x => x.AdvertisementLeads);

    }
}
