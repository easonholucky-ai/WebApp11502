using System.ComponentModel.DataAnnotations;

namespace MyController.Models
{
    //4.1.2 撰寫Member類別的屬性(MemberID、MemberName、MemberEmail、MemberPassword)
    public class Member
    {
        [Key]
        public string MemberID { get; set; } = null!;
        public string MemberName { get; set; } = null!;
        public string MemberEmail { get; set; } = null!;
        public string MemberPassword { get; set; } = null!;

    }
}
