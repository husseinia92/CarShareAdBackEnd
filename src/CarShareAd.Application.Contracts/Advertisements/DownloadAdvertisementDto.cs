using System.IO;

namespace CarShareAd.Advertisements
{
    public class DownloadAdvertisementDto
    {
        public string FileName { get; set; }
        public Stream File { get; set; }
    }
}
