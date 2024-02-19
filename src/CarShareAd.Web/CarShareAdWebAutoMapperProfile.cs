using AutoMapper;
using CarShareAd.Vehicles;
using CarShareAd.Advertisers;
using CarShareAd.Tablets;

namespace CarShareAd.Web;

public class CarShareAdWebAutoMapperProfile : Profile
{
    public CarShareAdWebAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Web project.
        CreateMap<AdvertiserDto, CreateUpdateAdvertiserDto>();
        CreateMap<VehicleDto, CreateUpdateVehicleDto>();
        CreateMap<TabletDto, CreateUpdateTabletDto>();
    }
}
