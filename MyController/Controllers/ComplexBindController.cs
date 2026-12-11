using Microsoft.AspNetCore.Mvc;
using MyController.Models;

namespace MyController.Controllers
{
    public class ComplexBindController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }

        //3.1 在原本的Create Action下再寫一個相同的Create Action，而這個Action的參數宣告一個Product類別的物件，並命名為p
        [HttpPost]//3.3 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求
        public IActionResult Create(Product p, IFormFile productPhoto)
        {
            //檢查是否有上傳檔案
            if (productPhoto == null || productPhoto.Length == 0)
            {
                ViewData["result"] = "沒有上傳任何檔案";
                return View();
            }


            //檢查上傳的格式
            if (productPhoto.ContentType != "image/jpeg" && productPhoto.ContentType != "image/png")
            {
                ViewData["result"] = "只允許上傳 JPEG 或 PNG 格式的圖片";
                return View();
            }


            //組合上傳檔案的路徑
            string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "UploadPhotos");

            //如果資料夾不存在就建立資料夾
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            //組合檔案的完整路徑
            string filePath = Path.Combine(uploadPath, productPhoto.FileName);


            //把檔案寫入資料夾
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                productPhoto.CopyTo(stream);
            }


            //檢查資料的正確性

            //再把資料寫入資料庫

            //3.2 測試在Create Action裡使用ViewData["Result"]將Product物件的屬性值組合成一個字串，並傳遞給檢視
            ViewData["result"] = p.ProductID + "," + p.ProductName + "," + p.ProductPrice + "," + p.Description;

            ViewData["photo"] = $"<img src='/UploadPhotos/{productPhoto.FileName}' />";

            return View();
        }
    }
}
