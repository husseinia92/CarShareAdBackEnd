using AutoMapper;
using CarShareAd.Vehicles;
using CarShareAd.Advertisers;
using CarShareAd.Tablets;
using static CarShareAd.Web.Pages.Tablets.EditModalModel;
using static CarShareAd.Web.Pages.Vehicles.EditModalModel;

namespace CarShareAd.Web;

public class CarShareAdWebAutoMapperProfile : Profile
{
    public CarShareAdWebAutoMapperProfile()
    {
        //Define your AutoMapper configuration here for the Web project.
        CreateMap<AdvertiserDto, CreateUpdateAdvertiserDto>();
        CreateMap<VehicleDto, CreateUpdateVehicleDto>();
        CreateMap<TabletDto, UpdateTabletDto>();
        CreateMap<TabletDto, UpdateTabletDtoViewModel>().ForMember(dest => dest.Vehicle,
            opt => opt.MapFrom(src => src.VehicleUniqueNumber));
        CreateMap<UpdateTabletDtoViewModel, UpdateTabletDto>().ForMember(dest => dest.VehicleUniqueNumber,
            opt => opt.MapFrom(src => src.Vehicle));
        CreateMap<TabletDto, CreateUpdateTabletDto>();
    }
}
