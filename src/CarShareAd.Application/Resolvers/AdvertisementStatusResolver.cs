using AutoMapper;
using CarShareAd.Advertisements;
using CarShareAd.Enums;
using System;

namespace CarShareAd.Resolvers
{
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
