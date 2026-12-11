using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyModelDBFirst.Models;

public partial class tStudent
{
    //4.1.1 把每個屬性顯示在View上的欄位名稱都改成中文
    [Key]
    [Display(Name ="學號")]
    [Required(ErrorMessage ="必填")]
    [RegularExpression("1[1-9][0-9][0-9]{3}", ErrorMessage ="格式錯誤")]
    public string fStuId { get; set; } = null!;

    [Display(Name = "學生姓名")]
    [Required(ErrorMessage ="必填")]
    [StringLength(30,ErrorMessage ="長度不可超過30個字元")]
    public string fName { get; set; } = null!;


    [Display(Name = "電子郵件")]
    [EmailAddress(ErrorMessage ="格式錯誤")]
    [StringLength(40,ErrorMessage ="長度不可超過40個字元")]
    public string? fEmail { get; set; }


    [Display(Name = "成績")]
    [Range(0,100,ErrorMessage ="值超出範圍")]
    public int? fScore { get; set; }


    //5.1.4 在tStudnet.cs裡撰寫[Display(Name = "科系")]
    [Display(Name = "科系")]
    //5.1.7 在tStudnet.cs裡撰寫DeptID驗證器
    [Required(ErrorMessage ="必填")]
    [StringLength(2,ErrorMessage ="長度不可超過2個字元")]
    //5.2.3 修改tStudent Class以建立與Department的關聯，內容如下
    [ForeignKey("Department")] 
    public string DeptID { get; set; } = null!;

    //5.1.2 在tStudent Class中增加一個屬性 public string DeptID { get; set; }
    public virtual Department? Department { get; set; }
}
