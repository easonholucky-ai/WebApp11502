using System.ComponentModel.DataAnnotations;

namespace MyController.Models
{
    public class Product
    {
        //1.2 撰寫Product類別的屬性(ProductID、ProductName、ProductPrice、Description)

        //屬性封裝

        //1.3 模型裡一定要有主鍵，主鍵的命名規則:類別名稱+ID或直接用ID(不分大小寫)或使用[Key]標註主鍵(Data Annotations)
        [Key]
        public string ProductID { get; set; } = null!;
        public string ProductName { get; set; } = null!;
        public int ProductPrice { get; set; }
        public string Description { get; set; } = null!;          


    }

    
}
