using System;

namespace CarShareAd.Advertisers
{
    public class AdvertiserUserDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime CreationTime { get; set; }
        public bool Active { get; set; }
    }
}
