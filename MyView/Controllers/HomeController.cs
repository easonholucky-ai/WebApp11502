using Microsoft.AspNetCore.Mvc;
using MyView.Models;
using System.Diagnostics;

namespace MyView.Controllers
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


//1   建立夜市資料管理的M-V-C架構
//    ※※※再次體驗 M-V-C 的基本架構與運作流程※※※
//1.1 建立NightMarket模型 (Model)
//1.1.1 建立NightMarket.cs類別檔(在Modols資料夾上按右鍵→加入→類別→輸入檔名NightMarket.cs)
//1.1.2 撰寫NightMarket.cs類別檔


//1.2 建立NightMarketController控制器 (Controller)
//1.2.1 在Controllers資料夾上按右鍵→加入→控制器→MVC控制器-空白→輸入檔名NightMarketController.cs
//1.2.2 撰寫NightMarket Controller的Index Action 
//1.2.3 在Index Action裡用陣列模擬從資料庫撈出來的資料(Data source)，並把資料餵給NightMarket物件
//1.2.4 把NightMarket物件餵給List物件(因為有多筆NightMarket資料)
//1.2.5 把List物件傳到View


//1.3 建立檢視 (View)
//1.3.1 建立Index View(在Views資料夾上按右鍵→加入→檢視→選擇Razor檢視
//1.3.2 對話方塊設定：
//    檢視名稱:Index  
//    範本:Index
//    模型類別:NightMarket(MyView.Models)
//    此時會自動產生一個Index.cshtml的檢視，並放在Views/NightMarket資料夾下
//※※※注意!! 檢視名稱必須與Action名稱相同，View裡的資料夾名稱要與Controller名稱相同※※※

//1.3.3 執行測試，觀察目前的Index View裡的資料顯示情況
//      (會發現沒有NightMarketID欄位，因為Scaffold建立的View會排除掉主鍵欄位，所以我們要手動把NightMarketID欄位加回來)
//1.3.4 在Index.cshtml裡的加上NightMarketID欄位(Scaffold建立的View會排除掉主鍵欄位)
//1.3.5 在Index.cshtml裡的加入顯示照片的欄位
//1.3.6 再次執行測試


//1.4 View的使用及修改
//1.4.1 在Index.cshtml裡測試超鏈結的Tag Helper
//1.4.2 把一些超鏈結的外觀利用Bootstrap改成按鈕樣式
//1.4.3 把顯示英文的地方改成中文(包含欄位名稱、按鈕名稱、標題等)
//1.4.4 加上「查看地圖」的按鈕，配合Google地圖呈現夜市的位置


//1.5 建立Create 新增資料表單頁面
//    ※※※注意!! View不能單獨存在View資料夾裡，必須要配合Controller的Action來使用※※※
//    ※※※因此要先在NightMarketController裡建立Create Action，然後再來建立Create View※※※
//1.5.1 在NightMarketController裡建立兩個Create Action
//     ※※※一個用來return Create View，另一個用來處理表單提交的POST請求
//1.5.2 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求
//1.5.3 建立Create View：在Views資料夾上按右鍵→加入→檢視→選擇Razor檢視
//1.5.4 對話方塊設定：
//    檢視名稱:Create
//    範本:Create
//    模型類別:NightMarket(MyView.Models)
//    ※※※此時會自動產生一個Create.cshtml的檢視，並放在Views/NightMarket資料夾下※※※
//1.5.5 在Create.cshtml裡的加上NightMarketID欄位(Scaffold建立的View會排除掉主鍵欄位)
//1.5.6 加入前端表單驗證的功能
//1.5.8 執行專案，觀察Create View
//1.5.9 在NightMarket.cs各屬性上加入[Display(Name = "XXXX")]
//1.5.10 觀查Index View與Create View的欄位名稱是否有變化



//2 View的Razor語法
/*
  Razor 是 ASP.NET Core 用來在伺服器端產生動態 HTML 的語法引擎，能把 C# 程式碼 與 HTML 標記 寫在同一個 .cshtml 檔案中
  它使用 @ 作為語法起點，例如 @Model、@if、@foreach，讓你可以直接在頁面中顯示資料、判斷條件與迴圈輸出內容
  在 Razor Pages 中，通常會搭配 PageModel 管理資料與邏輯，再由 Razor 負責畫面呈現；這種做法能讓頁面結構清楚、維護性高
  也方便使用 Tag Helper 與模型繫結來建立表單與驗證功能。
*/
//2.1 在NightMarketController裡建立 RazorTest Action
//2.2 建立RazorTest View
//2.2.1 在Views資料夾上按右鍵→加入→檢視→選擇Razor檢視
//2.2.2 對話方塊設定：
//      檢視名稱:RazorTest
//      範本:Empty(沒有模型)
//2.2.3 將RazorTest.cshtml檔案移至Views/NightMarket資料夾
//2.2.4 在RazorTest.cshtml裡測試Razor語法


//3  Layout的使用與重要觀念
//3.1  Layout的重要觀念
//3.1.1 預設的Layout檔案是Views/Shared/_Layout.cshtml，這個Layout會被所有的View繼承，除非在View裡指定其他的Layout
//3.1.2 Layout是用來定義整個網站的共用版面結構，例如頁首、頁尾、導航列等，讓每個View都能繼承這些共用元素，避免重複撰寫相同的HTML
//3.1.3 Layout裡的@RenderBody()是用來放置每個View的內容的占位符，當View被渲染時，View的內容會被插入到@RenderBody()的位置
//3.1.4 改寫Layout的內容並觀察對前台View的影響，了解Layout與View的繼承關係
//3.1.5 在Layout裡加入Bootstrap Icon 的CDN連結
//※※※ Layout沒有Action，無法直接執行 ※※※
//※※※ 在大部份的情況下一個專案會有多個Layout，在_ViewStart.cshtml裡可指定預設的Layout ※※※


//3.2  前後台Layout的實現
//3.2.1 在Views/Shared資料夾裡建立一個新的Layout檔案，命名為_FrontEndLayout.cshtml(可直接複製原_Layout.cshtml並修改)
//3.2.2 在_FrontEndLayout.cshtml裡修改版面結構，讓它適合前台使用
//3.2.3 在 _ViewStart.cshtml裡把預設的Layout改成_FrontEndLayout.cshtml，讓前台View使用這個Layout
//※※※ _ViewStart.cshtml裡的Layout設定會套用到所有的View，除非在View裡指定其他的Layout，這樣就會覆蓋掉_ViewStart.cshtml裡的Layout設定
//3.2.4 把/NightMarket/Index 及 /NightMarket/Create View裡的Layout指定為原本的_Layout.cshtml，讓它使用後台的Layout


//3.3  建立前台使用的Index View
//3.3.1 在NightMarketController裡建立IndexRWD Action
//3.3.2 建立IndexRWD View，在Views資料夾上按右鍵→加入→檢視→選擇Razor檢視
//3.3.3 對話方塊設定：
//    檢視名稱:IndexRWD
//    範本:Empty(沒有模型)
//    ※※※此時會自動產生一個IndexRWD.cshtml的檢視並放Views資料夾裡，請將它移至Views/NightMarket資料夾下※※※
//3.3.4 執行測試，觀察IndexRWD View的顯示情況，確認它預設使用前台的FrontEndLayout
//3.3.5 編輯 IndexRWD.cshtml，使它的呈現畫面更符合前台需求(用Bootstrap實現RWD響應式網頁設計)


//4 製作後台的其他View
//  ※※※ 新增Create、修改Edit、刪除Delete、清單頁List(Index Action)、顯示單筆詳細資料Detail ※※※
//  Master-Detail : 利用清單頁List加顯示單筆詳細資料Detail
//  CRUD - Create、Read、Update、Delete


//4.1  建立Detail View
//4.1.1  在NightMarketController裡建立Details Action
//4.1.2  撰寫Details Action內容
//       接收一個id參數，並用這個參數找出對應的索引值，從Array裡取出相應的NightMarket物件，再把這個物件傳到Details View
//4.1.3  建立Details View，在Details Action上按右鍵→新增檢視→選擇Razor檢視
//4.1.4  對話方塊設定：
//       檢視名稱:Details
//       範本:Details
//       模型類別:NightMarket(MyView.Models)
//       ※※※此時會自動產生一個Details.cshtml的檢視，並放在Views/NightMarket資料夾下※※※
//4.1.5  執行測試，觀察Details View的顯示情況，並在url上傳入index參數，例如/NightMarket/Details/A02，確認它能正確顯示對應的夜市資料
//4.1.6  自行設計Details View的內容並測試它的顯示情況，讓它能夠配合Index View呈現Master-Detail的功能(要有一個超連結能回到Index View)
//4.1.7  在IndexRWD View設計一個可以點擊夜市卡片進入Details View的方式



//4.2  建立Edit View
//4.2.1  在NightMarketController裡建立Edit Action
//4.2.2  撰寫Edit Action內容
//       接收一個id參數，並把這個參數當作索引值從Array裡取出對應的NightMarket物件，再把這個物件傳到Edit View
//4.2.3  建立Edit View，在Edit Action上按右鍵→新增檢視→選擇Razor檢視
//4.2.4  對話方塊設定：
//       檢視名稱:Edit
//       範本:Edit
//       模型類別:NightMarket(MyView.Models)
//       ※※※此時會自動產生一個Edit.cshtml的檢視，並放在Views/NightMarket資料夾下※※※
//4.2.5  在Edit View裡指定Layout為後台的_Layout.cshtml，讓它使用後台的Layout
//4.2.6  執行測試，觀察Edit View的顯示情況
//4.2.7  自行設計Edit View的內容並測試它的顯示情況，讓它能夠配合Index View呈現Master-Detail的功能(要有一個超連結能回到Index View)
//       ※Edit View的內容要能夠顯示目前資料的內容，並且有一個表單可以讓使用者修改資料，表單裡的欄位要有前端驗證的功能
//       ※Edit View預設不顯示PK欄位，若要顯示建議手動把NightMarketID欄位加回來，並且設定為readonly，讓使用者無法修改PK欄位的值
//4.2.8  在NightMarketController裡建立一個Post的Edit Action，並標註[HttpPost]，用來接收Edit View表單提交的資料（模擬回寫資料庫內的動作）


//4.3  建立Delete View
//     ※※※Delete View是一個確認刪除的頁面，裡面會顯示要刪除的資料的內容※※※
//     ※※※使用者必須再次點擊確認刪除的按鈕才能提交表單，將資料從資料庫內刪除※※※
//4.3.1  在NightMarketController裡建立Delete Action
//4.3.2  撰寫Delete Action內容
//       接收一個id參數，並把這個參數當作索引值從Array裡取出對應的NightMarket物件，再把這個物件傳到Delete View
//4.3.3  建立Delete View，在Delete Action上按右鍵→新增檢視→選擇Razor檢視
//4.3.4  對話方塊設定：
//       檢視名稱:Delete
//       範本:Delete       
//       模型類別:NightMarket(MyView.Models)
//       ※※※此時會自動產生一個Details.cshtml的檢視，並放在Views/NightMarket資料夾下※※※
//4.3.5  指定Layout為後台的_Layout.cshtml，讓它使用後台的Layout
//4.3.6  執行測試，觀察Delete View的顯示情況(長得與Details View的Template大同小異，最大的不同是多一顆紅色的刪除鈕)
//4.3.7  自行設計Delete View的內容並測試它的顯示情況，讓它能夠配合Index View呈現Master-Detail的功能(要有一個超連結能回到Index View)
//4.3.8  建立一個新的DeleteConfirmed Action，並標註[HttpPost]，用來接收Delete View表單提交的資料（模擬回寫資料庫內的動作）
//4.3.9  更改Delete View裡的Delete form的asp-action="DeleteConfirmed"，讓它指向DeleteConfirmed Action，並且把NightMarketID當作參數簡單繫結到DeleteConfirmed Action



//5  程式碼重構(解耦)
//  ※※※重構的目的是為了讓程式碼更簡潔、易讀、易維護，並且減少重複的程式碼※※※
//5.1  NightMarketController重複程式碼的問題處理
//5.1.1  將所有的陣列資料直接寫在Class裡，讓所有成員都能直接存取，避免在每個Action裡都要重複寫一次陣列資料
//5.1.2  建立一個Private方法GetData(int index)，用來處理從Array裡取出對應的NightMarket物件
//5.1.3  建立一個Private方法GetData()，用來處理應的NightMarket物件並放入List裡
//5.1.4  在Index、Details、Edit、Delete Action裡呼叫GetData()或GetData(int index)方法，來取得NightMarket物件或List物件，並回傳給View
//5.1.5  執行測試，確認重構後的程式碼能夠正常運作，並且觀察程式碼的簡潔性、易讀性、易維護性
//5.1.6  控制邏輯的示範與測試


//6   部份檢視Partial View
//    ※※※View的拆解分為 Partial(部份) View 與 View Component(組件)※※※
//    ※※※Partial View裡面大部份是固定不動的，無法搭配Controller(Action)※※※
//    ※※※ 拆解View的目的在於讓程式碼更簡潔、易讀、易維護，並且減少重複的程式碼 ※※※

//6.1   Partial View實作範例
//6.1.1  在Views/Shared資料夾裡建立一個新的Partial View檔案，命名為_JumbotronPartial.cshtml
//6.1.2  將原來的_FrontEndLayout.cshtml裡的Jumbotron程式碼前下，並貼到_JumbotronPartial.cshtml裡
//6.1.3  在_FrontEndLayout.cshtml裡用HTML Helper載入_JumbotronPartial.cshtml
//6.1.4  在_Layout.cshtml裡亦用HTML Helper載入_JumbotronPartial.cshtml
//6.1.5  執行測試，確認Partial View能夠正常顯示在Layout裡