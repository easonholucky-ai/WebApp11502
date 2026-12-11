
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyModelDBFirst.Models;

public class tStudentAutoController : Controller
{
    private readonly dbStudentsContext _context;

    public tStudentAutoController(dbStudentsContext context)
    {
        _context = context;
    }



    // GET: TSTUDENTS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.tStudent.ToListAsync());
    }

    // GET: TSTUDENTS/Details/5
    public async Task<IActionResult> Details(string? fstuid)
    {
        if (fstuid == null)
        {
            return NotFound();
        }

        var tstudent = await _context.tStudent
            .FirstOrDefaultAsync(m => m.fStuId == fstuid);
        if (tstudent == null)
        {
            return NotFound();
        }

        return View(tstudent);
    }

    // GET: TSTUDENTS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TSTUDENTS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("fStuId,fName,fEmail,fScore")] tStudent tstudent)
    {
        //這裡就是要寫入資料庫的程式碼
        if (ModelState.IsValid)
        {
            _context.Add(tstudent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tstudent);
    }

    // GET: TSTUDENTS/Edit/5
    public async Task<IActionResult> Edit(string? fstuid)
    {
        if (fstuid == null)
        {
            return NotFound();
        }

        var tstudent = await _context.tStudent.FindAsync(fstuid);
        if (tstudent == null)
        {
            return NotFound();
        }
        return View(tstudent);
    }

    // POST: TSTUDENTS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string? fstuid, [Bind("fStuId,fName,fEmail,fScore")] tStudent tstudent)
    {
        if (fstuid != tstudent.fStuId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tstudent);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TStudentExists(tstudent.fStuId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(tstudent);
    }

    // GET: TSTUDENTS/Delete/5
    public async Task<IActionResult> Delete(string? fstuid)
    {
        if (fstuid == null)
        {
            return NotFound();
        }

        var tstudent = await _context.tStudent
            .FirstOrDefaultAsync(m => m.fStuId == fstuid);
        if (tstudent == null)
        {
            return NotFound();
        }

        return View(tstudent);
    }

    // POST: TSTUDENTS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string? fstuid)
    {
        var tstudent = await _context.tStudent.FindAsync(fstuid);
        if (tstudent != null)
        {
            _context.tStudent.Remove(tstudent);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TStudentExists(string? fstuid)
    {
        return _context.tStudent.Any(e => e.fStuId == fstuid);
    }
}
