using Microsoft.AspNetCore.Mvc;
using MyModelDBFirst.Models;
using System.Diagnostics;

namespace MyModelDBFirst.Controllers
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


//MyModel_DBFirst專案進行步驟

//1.使用DB First建立 Model

//1.1 準備工作
//1.1.1 在SSMS中執行dbStudents.sql程式碼，建立範例資料庫dbStudents，內含一個tStudent資料表
//    ※※※ 這個步驟為操作步驟，請依老師上課指示 ※※※

//1.1.2 使用NuGet(專案名稱上按右鍵→管理NuGet套件)安裝下列套件
//      (1) Microsoft.EntityFrameworkCore.SqlServer (版本選10.0.15)
//      (2) Microsoft.EntityFrameworkCore.Tools (版本選10.0.15)
//      ※※※ 兩個套件版本必須一致，且必須對應.NET的版本(目前使用.net10)

//1.1.3 到SSMS設定登入SQL Server的使用者(必須測試連線成功)
//      ※※※ 這個步驟為操作步驟，請依老師上課指示 ※※※

//1.2 建立 Model (使用DB First)
//1.2.1 到套件管理器主控台(檢視 > 其他視窗 > 套件管理器主控台)下指令

//      Scaffold-DbContext "Data Source=伺服器位址;Database=資料庫名稱;TrustServerCertificate=True;User ID=帳號;Password=密碼" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -NoOnConfiguring -UseDatabaseNames -NoPluralize -Force

//      若成功的話，會看到Build succeeded.字眼，並在Models資料夾裡看到dbStudentsContext.cs(描述資料庫內容)及tStudent.cs(描述資料表)
//      老師上課的例子：Data Source=localhost;Database=dbStudents;TrustServerCertificate=True;User ID=abc;Password=123 => 這串是連線字串，需依自己的設定填入正確的連線字串


//1.2.2 在dbStudentsContext.cs裡撰寫連線到資料庫的程式
//      protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//              => optionsBuilder.UseSqlServer("Data Source=伺服器位址;Database=資料庫名稱;TrustServerCertificate=True;User ID=帳號;Password=密碼");



///////////////////////////////////////////////////////
///
//2.  製作「自動生成」的tStudent資料表的CRUD功能

//2.1 使用Scaffold方法讓Visual Studio自動建立出tStudent資料表的的CRUD功能
//    包含tStudentController及Index.cshtml、Create.cshtml、Edit.cshtml、Delete.cshtml、Details.cshtml等五個View的全部程式碼

//2.1.1 在tStudent.cs裡標註[Key]在tStudent資料表的主鍵欄位fStuId上(如果沒有標註[Key]，Visual Studio會無法辨識tStudent資料表的主鍵欄位，進而無法成功Scaffold出CRUD功能)
//2.1.2 在Controllers資料夾上按右鍵→加入→控制器
//2.1.3 選擇「使用EntityFramework執行檢視的MVC控制器」→按下「加入」鈕
//2.1.4 在對話方塊中設定如下
//      模型類別: tStudent(MyModel_DBFirst.Models)
//      資料內容類別: dbStudentsContext(MyModel_DBFirst.Models)
//      資料庫提供者: SQL Server
//      勾選 產生檢視
//      控制器名稱: tStudentController
//      按下「新增」鈕
//      ※※※此時Visual Studio會進行Scaffolding動作，將產出一個tStudentController(會包含所有相關的Action)
//      及五個View(Index.cshtml、Create.cshtml、Edit.cshtml、Delete.cshtml、Details.cshtml)的全部程式碼※※※
//      ※自動生成的Controller寫法為依賴注入(Dependency Injection, DI)，

//      ※備註說明※
//      Index.cshtml(Index範本)
//      Create.cshtml(Create範本)
//      Edit.cshtml(Edit範本)
//      Delete.cshtml(Delete範本)
//      Details.cshtml(Details範本)


//2.3   執行Index View 進行CRUD功能測試
//2.3.1 觀察Index View的網址，應該會是http://localhost:xxxx/tStudent/Index，觀察Index View的畫面，Primary key欄位fStuId預設會隱藏
//2.3.2 點選Create、Edit、Delete、Details等超連結按鈕，觀察各個View的網址及畫面
//2.3.3 修改Index View，將fStuId欄位顯示出來，並將畫面任意修改
//2.3.4 修改Create View，將fStuId欄位顯示出來，並加入前端驗證功能，畫面任意修改
//2.3.5 測試資料新增功能
//2.3.6 修改Index View中Edit、Delete、Details的超連結按鈕，讓它們的網址能夠帶入fStuId的值
//2.3.7 測試Edit、Delete、Details這三個畫面是否能正常看到
//2.3.8 修改Details View，將fStuId欄位顯示出來，畫面任意修改
//2.3.9 修改Edit View，將fStuId欄位顯示出來並設定為唯讀欄位，畫面任意修改
//2.3.10 測試資料修改功能
//2.3.11 修改Delete View，將fStuId欄位顯示出來，畫面任意修改
//2.3.12 測試資料刪除功能


//※補充說明※
//Visual Studio自動建立出的tStudentController，預設會使用「依賴注入(Dependency Injection)」的寫法

/////////////////////////////////////////////////////////////////////////////////////

//3.製作手工打造的tStudent資料表的CRUD功能
//※※※在做這個步驟之前，請先將自動生成的tStudentController的名稱及五個View的資料夾改名※※※
//※※※改Controller檔名要連Class名稱一起改※※※

//3.1   建立空白的tStudentController
//3.1.1 在Controllers資料夾上按右鍵→加入→控制器
//3.1.2 選擇「MVC控制器 - 空白」
//3.1.3 輸入檔名tStudentController.cs
//3.1.4 以依賴注入的方式取得DbContext物件

//3.2   建立同步執行的Index Action
//3.2.1 撰寫Index Action程式碼
//3.2.5 建立Index View(在Index Action上按右鍵→新增檢視→選擇Razor檢視)
//3.2.6 對話方塊設定：
//      檢視名稱:Index  
//      範本:Index
//      模型類別:tStudent(MyModel_DBFirst.Models)
//      此時會自動產生一個Index.cshtml的檢視，並放在Views/tStudent資料夾下
//3.2.7 執行Index View測試
//3.2.8 在第一欄加上fStuId欄位呈現
//3.2.9 修改Index View，拿掉Details的超鏈結
//      ※可依自己的喜好修改View的顯示※
//3.2.10 將Index Action改為非同步執行的寫法


//3.3   建立Create Action
//      ※Create Action會有兩個※
//3.3.1 撰寫Create Action程式碼(先寫Get的Action)
//3.3.5 建立Create View(在建立Create Action上按右鍵→新增檢視→選擇Razor檢視)
//3.3.6 對話方塊設定：
//      檢視名稱:Create  
//      範本:Create
//      模型類別:tStudent(MyModel_DBFirst.Models)
//      此時會自動產生一個Create.cshtml的檢視，並放在Views/tStudent資料夾下
//3.3.3 執行Create View功能測試，看看是否能夠成功看到表單畫面
//3.3.4 在Create View中補上fStuId欄位
//  ※可依自己的喜好修改CreateView的顯示※
//3.3.5 在Get Action寫一個抓時間的功能並在Create View裡顯示出來

//3.3.6 撰寫Create Action程式碼(再寫Post的Action)
//3.3.7 在Create View中加上前端驗證功能
//3.3.8 加入檢查主鍵是否重複的程式
//3.3.9 加入Token驗證標籤
//  ※Token驗證的功用是防止CSRF攻擊，讓表單提交時能夠驗證請求的合法性※
//3.3.10 將Create Action改為非同步執行的寫法
//3.3.11 執行測試，看看是否能夠成功新增資料



///////////////////////////////////////////////////////

//3.4   建立同步執行的Edit Action
//      ※Edit Action會有兩個※
//3.4.1 撰寫Edit Action程式碼(先寫Get的Action)
//3.4.2 在Views資料夾中新增MyStudent資料夾(必須以Controller的名稱命名資料夾)，並將tStudnet資料夾裡的Edit.cshtml複製到MyStudent資料夾裡
//3.4.3 建立Edit View(在建立Edit Action上按右鍵→新增檢視→選擇Razor檢視)
//3.4.4 對話方塊設定：
//      檢視名稱:Edit  
//      範本:Edit
//      模型類別:tStudent(MyModel_DBFirst.Models)
//      此時會自動產生一個Edit.cshtml的檢視，並放在Views/tStudent資料夾下
//      ※可依自己的喜好修改View的顯示※
//3.4.5 執行Edit View功能測試，看看是否能夠成功看到表單畫面
//3.4.6 修改Edit Action參數的名稱為id，以改變url的傳遞方式(注意：只有參數名稱為id才能這樣傳遞)
//      ※※這是典型的url傳遞方式，亦為MVC的預設傳遞方式※※
//3.4.7 加入檢查傳入的學號是否為null的程式碼，若為null則回傳BadRequest()
//3.4.8 加入是不有找到此學號的學生資料的程式碼，若找不到則回傳NotFound()
//3.4.9 撰寫Edit Action程式碼(再寫Post的Action)
//3.4.10 檢查傳入的學號是否與表單上的學號值一致(主鍵很重要一定要詳加確認)
//3.4.11 加入Token驗證標籤
//3.4.12 執行測試，看看是否能夠成功修改資料

//3.5 刪除功能
//3.5.1 在Index View的Delete超鏈結上加入JavaScript的confirm方法
//3.5.2 撰寫Delete Action程式碼
//3.5.3 執行Delete功能測試
//※補充說明※
//這種寫法不需用到Delete View，因為資料表的欄位並不多

//※※※注意※※※ 我們剛才的做法是不對的!!!!!
//※※※Delete的按鈕若使用超鏈結(Get Request)，使用者將可直接在url給參數就能刪除資料※※※

//3.5.4 將Index View的Delete超鏈結改為Form，以Post方式送出
//3.5.5 將Delete Action改為HttpPost方式並加入Token驗證標籤
//3.5.6 執行Delete功能測試


//4     模型內容的撰寫
//4.1   修改模型內容，加入自訂欄位名稱
//4.1.1 把每個屬性顯示在View上的欄位名稱都改成中文
//4.1.2 觀察Index、Create及Edit三個View的欄位顯示狀況
//※此寫法為「標籤標示法(Annotation)」，需using System.ComponentModel.DataAnnotations

//4.2   修改模型內容，加入欄位驗證功能
//4.2.1 打開tStudent.cs檔案
//4.2.2 撰寫在表單上的欄位驗證規則
//4.2.3 執行Create及Edit View測試，看看驗證功能是否能夠正常運作

//    常用的驗證器 Required、StringLength、RegularExpression、Compare、EmailAddress、Range、DataType
//    Required:必填欄位
//    StringLength:資料字數
//    RegularExpression:資料格式(正則)
//    Compare:與其它欄位比較是否相等
//    EmailAddress:是否是E-mail格式
//    Range: 限制所填的範圍
//    Custom：自訂驗證器

//    ※※※ 這些驗證器的功能是用來在表單提交時驗證使用者輸入的資料是否符合規定，若不符合規定，則會在View上顯示錯誤訊息，且不會將表單資料送至Action處理 ※※※


//※※※※※※※※※※重要主題※※※※※※※※※※

//5. 資料庫修改
//※由於DB First是以反向工程利用資料庫寫成的程式碼，因此在資料庫有小幅變動時，則必須手動撰寫模型內容※
//範例情境：系統已經開始施工，但突然發現學生資料庫要多出「科系」欄位，所以資料庫需要修改，
//          經由資料分析後，必須建立一個科系資料表並與tStudent資料表關聯（因為有遞移相依）

//5.1   在tStudent資料表中增加一個欄位
//5.1.1 在SSMS中執行下列DDL指令碼以修改tStudent資料表及，增加一個DeptID欄位
//alter table tStudent
//	    add DeptID varchar(2) not null default '01'
//go
//5.1.2 在tStudent Class中增加一個屬性 public string DeptID { get; set; }
//5.1.3 修改Index View，增加一個可以顯示科系的欄位
//5.1.4 在tStudnet.cs裡撰寫[Display(Name = "科系")]，讓View上顯示的欄位名稱為「科系」
//5.1.5 執行測試
//5.1.6 修改Create及Edit View，增加一個可以填科系的欄位
//5.1.7 在tStudnet.cs裡撰寫DeptID驗證器
//5.1.8 執行測試


//5.2   在dbStudents資料庫中增加資料表
//5.2.1 在SSMS中執行下列DDL指令碼以建立Department資料表及與tStudnet的關聯
//////////////////////////////////////////////////////////

//建立Department資料表
//create table Department(
//    DeptID varchar(2) primary key,
//    DeptName nvarchar(30) not null
//)
//go

//在Department資料表新增3筆資料
//insert into Department values('01','資工系'),('02', '資管系'),('03', '工管系')
//go

//建立tStudent資料表與Department資料表的關聯
//alter table tStudent
//	add foreign key(DeptID) references Department(DeptID)
//go
//////////////////////////////////////////////////////////
//5.2.2 在Models資料夾中新增Department Class(Models資料夾上按右鍵→加入→類別)，內容如下
//public class Department
//{
//    [Key]
//    public string DeptID { get; set; }= null!;
//    public string DeptName { get; set; } = null!;
//    public List<tStudent>? tStudents { get; set; }
//}

//5.2.3 修改tStudent Class以建立與Department的關聯，內容如下
//[ForeignKey("Department")]
//public string DeptID { get; set; } = null!;
//public virtual Department? Department { get; set; }

//5.2.4 在dbStudentsContext中加入Department的DbSet

//※補充說明※
//※若資料庫的變動幅度較大，則建議重新執行Scaffold-DbContext指令重建整個模型※
//※不過若以Scaffold - DbContext重新建立模型，會將的DbContext及各個Class皆變回初始的程式碼，之前自己撰寫的部份會全部消失※
//※對於Controller及View來說，若不想重新Scaffold CRUD亦必須一個一個手動修改※



//5.3   手動修改MyStudentsController及相關的View
//5.3.1 修改 Index Action，將Department資料包含進來，讓Index View能夠顯示科系名稱
//5.3.2 修改 Index View，讓Index View能夠顯示科系名稱

//=========下週從這裡開始========
//5.3.3 修改 Create Action，傳遞Department資料給 Create View
//5.3.4 修改 Create View，將輸入科系的欄位改為下拉式選單，並將Department資料傳遞給下拉式選單
//5.3.5 修改 Edit Action，傳遞Department資料給 Edit View
//5.3.6 修改 Edit View，將輸入科系的欄位改為下拉式選單，並將Department資料傳遞給下拉式選單