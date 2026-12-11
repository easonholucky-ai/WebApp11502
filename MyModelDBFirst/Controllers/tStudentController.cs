using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyModelDBFirst.Models;

namespace MyModelDBFirst.Controllers
{
    public class tStudentController : Controller
    {
        // dbStudentsContext db =new dbStudentsContext();  //建立資料庫連線的物件

        //3.1.4 以依賴注入的方式取得DbContext物件
        private readonly dbStudentsContext _db;
        public tStudentController(dbStudentsContext db)
        {
            _db = db;
        }

        //3.2.10 將Index Action改為非同步執行的寫法
        public async Task<IActionResult> Index()
        {
            //3.2.1 撰寫Index Action程式碼

            //select *
            //from tStudent

            //Query Syntax
            //var stu = from aaaa in _db.tStudent
            //          where aaaa.fScore > 60
            //          orderby aaaa.fScore descending
            //          select aaaa;

            //Method Syntax
            //var Students = _db.tStudent;


            // var Students = await _db.tStudent.ToListAsync();//透過模型將DB資料表的資料撈出來
            // return View(Students);

            //5.3.1 修改 Index Action，將Department資料包含進來，讓Index View能夠顯示科系名稱
            //select *
            //from tStudent inner join department on tStudent.DeptID = department.DeptID

            //Linq語法
            //var students = from aaaa in _db.tStudent
            //               join bbbb in _db.Department
            //               on aaaa.DeptID equals bbbb.DeptID
            //               orderby aaaa.fScore descending
            //               select aaaa;

            //var students2 = _db.tStudent.Include(a => a.Department).OrderByDescending(a => a.fScore).ThenBy(a => a.DeptID);
            
            
            //method syntax
            var students = await _db.tStudent.Include(a => a.Department).ToListAsync();

            return View(students);
        }

        //3.3.1 撰寫Create Action程式碼(先寫Get的Action)
        public IActionResult Create()
        {
            //3.3.5 在Get Action寫一個抓時間的功能並在Create View裡顯示出來
            ViewData["CurrentTime"] = DateTime.Now;

            return View();
        }


        //3.3.6 撰寫Create Action程式碼(再寫Post的Action)
        [HttpPost]
        [ValidateAntiForgeryToken]//3.3.9 加入Token驗證標籤
        //3.3.10 將Create Action改為非同步執行的寫法
        public async Task<IActionResult> Create(tStudent tStudent)
        {

            //3.3.8 加入檢查主鍵是否重複的程式
            //select*
            //from tStudent
            //where fStuId = '112050'

            var student = await _db.tStudent.FindAsync(tStudent.fStuId);

            if (student != null)
            {
                ModelState.AddModelError("fStuId", "此學號已經有人使用，請重新輸入");
            }



            //這裡是寫入資料庫的程式碼
            if (ModelState.IsValid)
            {
                _db.tStudent.Add(tStudent);
                await _db.SaveChangesAsync();  //將資料寫入資料庫

                return RedirectToAction("Index");  //重新導向到Index Action
            }


            return View(tStudent);

        }


        //3.4.1 撰寫Edit Action程式碼(先寫Get的Action)
        public IActionResult Edit(string id)//3.4.6 修改Edit Action參數的名稱為id
        {
            //3.4.7 加入檢查傳入的學號是否為null的程式碼，若為null則回傳BadRequest()
            if (id == null)
            {
                return BadRequest("沒有傳學號");
            }


            //select*
            //from tStudent
            //where fStuId = @id
            var tStudent = _db.tStudent.Find(id);

            //3.4.8 加入是不有找到此學號的學生資料的程式碼，若找不到則回傳NotFound()
            if (tStudent == null)
            {
                return NotFound("找不到此學號的學生資料");
            }

            return View(tStudent);
        }

        //3.4.9 撰寫Edit Action程式碼(再寫Post的Action)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(tStudent tStudent, string? id)
        {
            if (id != tStudent.fStuId)
            {
                return NotFound("伺服器發生錯誤");
            }

            //這裡是寫入資料庫的程式碼
            if (ModelState.IsValid)
            {
                try
                {
                    _db.tStudent.Update(tStudent);
                    await _db.SaveChangesAsync();  //將資料寫入資料庫
                }
                catch (DbUpdateConcurrencyException)
                {
                    return NotFound("伺服器發生錯誤");
                }

                return RedirectToAction("Index");  //重新導向到Index Action
            }


            return View(tStudent);

        }



        //3.5.2 撰寫Delete Action程式碼
        //3.5.5 將Delete Action改為HttpPost方式並加入Token驗證標籤
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            //delete
            //from tStudent
            //where fStuId = @id

            var tStudent = await _db.tStudent.FindAsync(id);
            if (tStudent == null)
            {
                return NotFound("找不到此學號的學生資料");
            }

            _db.tStudent.Remove(tStudent);
            await _db.SaveChangesAsync();


            return RedirectToAction("Index");
        }

    }
}
