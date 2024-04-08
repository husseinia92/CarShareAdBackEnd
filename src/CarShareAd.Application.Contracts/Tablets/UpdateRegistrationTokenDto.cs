using System;
using System.Collections.Generic;
using System.Text;

namespace CarShareAd.Tablets
{
    public class UpdateRegistrationTokenDto
    {
        public Guid TabletId { get; set; }
        public string FireBaseRegistrationToken { get; set; }
    }
}
