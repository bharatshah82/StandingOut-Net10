using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class UserIntercom
    {
        public string LastCourseCreated { get; set; }
        public string LastClassroomSession { get; set; }
        public string LastDemoClassroom { get; set; }
        public string SignedUpDate { get; set; }
        public bool IsGoogleAuthenticated { get; set; }
        public bool IsProfileApproved { get; set; }
        public string SubscriptionType { get; set; }
        public bool IsDBSCertified { get; set; }
    }
}
