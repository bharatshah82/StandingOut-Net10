namespace StandingOut.Data.DTO
{
    public class LiveViewData 
    {
        public LiveViewData()
        {
        }

        public bool IsOneToOne { get; set; }
        public string StudentUserId{ get; set; }
        public string TutorUserId { get; set; }
        public bool IsLessonStarted { get; set; }
        public bool IsLessonEnded { get; set; }
        public bool IsLiveViewModeOn { get; set; }
        public bool IsHaveEventHistory { get; set; }
        public int AttendeeCount { get; set; }

    }
}
