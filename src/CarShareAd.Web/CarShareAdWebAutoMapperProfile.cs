using AutoMapper;
using CarShareAd.Vehicles;

namespace CarShareAd.Web;

public class CarShareAdWebAutoMapperProfile : Profile
{
    public CarShareAdWebAutoMapperProfile()
    {
        CreateMap<VehicleDto, CreateUpdateVehicleDto>();
    }
}
