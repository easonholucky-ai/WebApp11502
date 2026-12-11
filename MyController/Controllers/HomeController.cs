using Microsoft.AspNetCore.Mvc;
using MyController.Models;
using System.Diagnostics;

namespace MyController.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}



// 表單資料取得：複雜繫結法(ComplexBind)
//1. 建立一個Product類別做為模型
//1.1 在Models資料夾下建立一個Product.cs類別(在Models資料夾上按右鍵->加入->類別->命名為Product.cs)
//1.2 撰寫Product類別的屬性(ProductID、ProductName、ProductPrice、Description)
//1.3 模型裡一定要有主鍵，主鍵的命名規則:類別名稱+ID或直接用ID(不分大小寫)或使用[Key]標註主鍵(Data Annotations)
//    Data Annotations範例
//    [Key]
//    public string Abc { get; set; } = null!; 

//2. 建立Create View
//2.1 在Views資料夾上按右鍵->加入->檢視->選擇Razor檢視
//2.2 對話方塊設定：
//    檢視名稱:Create
//    範本:Create
//    模型類別:Product(MyController.Models)
//    此時會自動產生一個Create.cshtml的檢視，並放在Views/Product資料夾下
//2.3 修改Views/Product資料夾名稱為ComplexBind(資料夾名稱要與控制器名稱一致)
//2.4 在Create.cshtml裡的加上ProductID欄位(Scaffold建立的View會排除掉主鍵欄位)
//2.5 加入前端表單驗證的功能


//3. 撰寫ComplexBindController控制器
//3.1 在原本的Create Action下再寫一個相同的Create Action，而這個Action的參數宣告一個Product類別的物件，並命名為p
//3.2 測試在Create Action裡使用ViewData["Result"]將Product物件的屬性值組合成一個字串，並傳遞給檢視
//    (這裡其實是要寫入資料庫,不過目前先用ViewData來測試看看是否有成功取得表單資料)
//3.3 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求
//3.4 在Create.cshtml裡加入一段程式碼來顯示ViewData["result"]的內容
//    執行專案，測試Create View的表單資料是否有成功傳遞到Create Action裡的Product物件


//4. 會員資料的表單傳遞範例(使用ComplexBind)
//4.1 建立一個Member類別做為模型，並撰寫Member類別的屬性(MemberID、MemberName、MemberEmail、MemberPassword)
//4.1.1 在Models資料夾下建立一個Member.cs類別(在Models資料夾上按右鍵->加入->類別->命名為Member.cs)
//4.1.2 撰寫Member類別的屬性(MemberID、MemberName、MemberEmail、MemberPassword)
//      (模型裡一定要有主鍵，主鍵的命名規則:類別名稱+ID或直接用ID(不分大小寫)或使用[Key]標註主鍵(Data Annotations))
//4.1.3 假設E-mail 是非必填的欄位，則可以在MemberEmail屬性上加上?來表示這個屬性是可為null的

//4.2 撰寫MemberController控制器
//4.2.1 在Controllers資料夾下建立一個MemberController.cs控制器(在Controllers資料夾上按右鍵->加入->控制器->MVC控制器-空白->命名為MemberController.cs)
//4.2.2 在MemberController裡建立兩個Create Action
//      一個用來return Create View，另一個用來處理表單提交的POST請求，並在POST的Create Action裡使用ViewData["Result"]將Member物件的屬性值組合成一個字串，並傳遞給檢視
//4.2.3 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求


//4.3 建立Create View
//4.3.1 在Views資料夾上按右鍵->加入->檢視->選擇Razor檢視
//4.3.2 對話方塊設定：
//    檢視名稱:Create
//    範本:Create
//    模型類別:Member(MyController.Models)
//    此時會自動產生一個Create.cshtml的檢視，並放在Views/Member資料夾下(注意View資料夾名稱要與Controller名稱一致)
//4.3.4 在Create.cshtml裡的加上MemberID欄位(Scaffold建立的View會排除掉主鍵欄位)
//4.3.5 加入前端表單驗證的功能
//4.3.6 在Create.cshtml裡的加上ViewData["result"]的顯示程式碼(用來顯示從Create Action傳遞過來的Member物件的屬性值組合成的字串)
//4.3.7 執行專案，測試Create View的表單資料是否有成功傳遞到Create Action裡的Member物件