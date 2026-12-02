namespace StandingOut.Data.DTO
{
    public class SessionAttendeeFileUploaderShare : SessionAttendeeFileUploader
    {
        public string SessionAttendeeFolder { get; set; }
        
    }
    public class CopiedFile : SessionAttendeeFileUploader
    {
        public string MasterFileId { get; set; }
        public string CopiedFileId { get; set; }
    }
}
