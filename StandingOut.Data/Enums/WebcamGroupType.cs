using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StandingOut.Data.Enums
{
    public enum WebcamGroupType
    {
        All = 0,
        Group = 1,
        Individual = 2,
        [Display(Name = "Call all users")]
        CallAllUsers = 3, //Add by Wizcraft
    }
}
