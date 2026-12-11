using System.ComponentModel.DataAnnotations;

namespace MyView.Models
{
    //1.1.2 撰寫NightMarket.cs類別檔
    public class NightMarket
    {
        //1.2 撰寫NightMarket類別的屬性(NightMarketID、NightMarketName、NightMarketAddress、NightMarketDescription)
        //屬性封裝

        //1.5.9 在NightMarket.cs各屬性上加入[Display(Name = "XXXX")]
        [Key]
        [Display(Name = "夜市編號ID")]
        public string NightMarketID { get; set; } = null!;

        [Display(Name = "夜市名稱")]
        public string NightMarketName { get; set; } = null!;

        [Display(Name = "夜市地址")]
        public string NightMarketAddress { get; set; } = null!;

    }
}
