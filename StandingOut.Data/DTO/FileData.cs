using System;

namespace StandingOut.Data.DTO
{
    public class FileData
    {

        public FileData()
        {

        }
        public string OriginalFilename { get; set; }
        public string FileName { get; set; }
        public int NoOfPages { get; set; }
        public string FileType { get; set; }

    }
}
