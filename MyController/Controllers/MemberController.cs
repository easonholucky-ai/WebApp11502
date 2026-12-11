using Microsoft.AspNetCore.Mvc;
using MyController.Models;

namespace MyController.Controllers
{
    public class MemberController : Controller
    {
        public IActionResult Create()
        {
            return View();
        }



        //4.2.2 在MemberController裡建立兩個Create Action
        [HttpPost] //4.2.3 標註[HttpPost]在Create Action上，表示這個Action是用來處理表單提交的POST請求
        public IActionResult Create(Member member)
        {

            ViewData["result"] = member.MemberID + "," + member.MemberName + "," + member.MemberEmail + "," + member.MemberPassword;
            return View();
        }
    }
}
