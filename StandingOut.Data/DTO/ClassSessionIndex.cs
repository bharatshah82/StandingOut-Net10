using System;

namespace StandingOut.Data.DTO
{
    public class ClassSessionIndex
    {
        public Guid ClassSessionId { get; set; }
        public string Name { get; set; }

        public DateTimeOffset StartDate { get; set; }
        public DateTimeOffset EndDate { get; set; }

        public Guid? TutorId { get; set; }
        public string TutorName { get; set; }
        public string EmailContents { get; set; }
        public bool Started { get; set; }

        public int Duration
        {
            get
            {
                return (int)Math.Floor((EndDate - StartDate).TotalMinutes);
            }
        }

        public bool CanEnter
        {
            get
            {
                return StartDate <= DateTimeOffset.Now.AddMinutes(10);
            }
        }
    }
}
