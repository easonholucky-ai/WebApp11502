using Microsoft.AspNetCore.Mvc;

namespace MyController.Controllers
{
    public class SimpleBindController : Controller
    {

        public IActionResult Create()
        {
            ViewData["today"] = DateTime.Now;
            return View();
        }


        //把資料寫入資料庫
        [HttpPost]
        public IActionResult Create(string productNo, string productName, int productPrice, string description, IFormFile productPhoto)
        {

            //檢查是否有上傳檔案
            if(productPhoto==null || productPhoto.Length==0)
            {
                ViewData["result"] = "沒有上傳任何檔案";
                return View();
            }


            //檢查上傳的格式
            if(productPhoto.ContentType != "image/jpeg" && productPhoto.ContentType != "image/png")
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


            ViewData["result"] = productNo + "," + productName + "," + productPrice + "," + description;

            ViewData["photo"] = $"<img src='/UploadPhotos/{productPhoto.FileName}' />";

            return View();
        }

    }
}
