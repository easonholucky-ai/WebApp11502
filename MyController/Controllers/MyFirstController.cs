using Microsoft.AspNetCore.Mvc;

namespace MyController.Controllers
{
    public class MyFirstController : Controller
    {
        //資料來源
        string[] name = { "櫻桃鴨", "鴨油高麗菜", "鴨油麻婆豆腐", "櫻桃鴨握壽司", "片皮鴨捲三星蔥", "三杯鴨", "櫻桃鴨片肉", "慢火白菜燉鴨湯" };

        public IActionResult ShowPhoto()
        {
            

            ViewData["name"] = "<div class='row'>";

            for (int i = 0; i < name.Length; i++)
            {
                ViewData["name"] += $"<div class='col-xl-4 col-md-6 mb-3'><div class='card'><a href='/MyFirst/ShowPhotoDetail?index={i}'><img src='/images/{i + 1}.jpg' class='card-img-top' /> <div class='card-body'> <h3 class='fw-bold text-center'>{name[i]}</h3></a></div> </div> </div>";

            }
            ViewData["name"] += "</div>";
            return View();
        }

        //請求的url http://localhost:5152/MyFirst/ShowPhotoDetail?index=5
        public IActionResult ShowPhotoDetail(int index)
        {
            //控制邏輯，避免使用者輸入超過陣列範圍的數字
            if(index < 0 || index > 7)
            {
                return NotFound("查無此資料");
            }

       

            ViewData["name"] += $"<div class='card'><div class='row'><div class='col-6'><img src='/images/{index + 1}.jpg' class='card-img-top' /></div> <div class='col-6'> <h3 class='fw-bold text-center'>{name[index]}</h3> </div> </div></div>";

            ViewData["productName"] = name[index];


            return View();
        }




    }
}
