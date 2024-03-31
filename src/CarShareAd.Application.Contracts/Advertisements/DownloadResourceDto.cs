using System.IO;

namespace CarShareAd.Advertisements
{
    public class DownloadResourceDto
    {
        public string FileName { get; set; }
        public Stream File { get; set; }
    }
}
