using AutoMapper;
using CarShareAd.Vehicles;
using CarShareAd.Advertisers;

namespace CarShareAd.Web;

public class CarShareAdWebAutoMapperProfile : Profile
{
    public CarShareAdWebAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Web project.
        CreateMap<AdvertiserDto, CreateUpdateAdvertiserDto>();
        CreateMap<VehicleDto, CreateUpdateVehicleDto>();
    }
}
