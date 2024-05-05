using System.IO;

namespace CarShareAd.Advertisements
{
    public class DownloadResourceDto
    {
        public bool Success { get; set; }
        public string FileName { get; set; }
        public Stream File { get; set; }
        public bool IsVideo { get; set; }
    }
}
