using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace CarShareAd.Utilities
{
    public interface IGoogleCaptchaService
    {
        public Task<bool> VerifyToken(string token);
    }
}
