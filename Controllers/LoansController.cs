using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Oblig1.Data;
using Oblig1.Models;

namespace Oblig1.Controllers
{
    public class LoansController : Controller
    {
        private readonly Oblig1Context _context;

        public LoansController(Oblig1Context context)
        {
            _context = context;
        }

        // GET: Loans
        public async Task<IActionResult> Index()
        {
            var loans = _context.Loans
                .Include(l => l.Device)
                .Include(l => l.Student); 

            return View(await loans.ToListAsync());
        }

        // GET: Loans/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loan = await _context.Loans
                .FirstOrDefaultAsync(m => m.Id == id);
            if (loan == null)
            {
                return NotFound();
            }

            return View(loan);
        }

        // GET: Loans/Create
        public IActionResult Create()
        {
            var availableDevices = _context.Devices
                .Where(d => d.IsAvailable == true)
                .ToList();
            
            var availableStudents = _context.Students
                .Where(s => s.HasActiveLoan == false)
                .ToList();

            ViewData["DeviceId"] = new SelectList(availableDevices, "Id", "Name");
            ViewData["StudentId"] = new SelectList(availableStudents, "Id", "StudentNumber");
            return View();
        }

        // POST: Loans/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,LoanDate,DeviceId,StudentId")] Loan loan)
        {
            
            var device = await _context.Devices.FindAsync(loan.DeviceId);
            var student = await _context.Students.FindAsync(loan.StudentId); 

            if(device == null || student == null)
            {
                return NotFound();
            }

            var existingLoan = await _context.Loans
                .AnyAsync(l => l.StudentId == loan.StudentId);
            if (existingLoan)
            {
                ModelState.AddModelError("", "Studenten har allerede et aktivt lån");
            }

            var deviceLoaned = await _context.Loans
                .AnyAsync(l => l.DeviceId == loan.DeviceId);
            if (deviceLoaned)
            {
                ModelState.AddModelError("", "Enheten er ikke tilgjengelig.");
            }

            
            if (!ModelState.IsValid)
            {
                ViewData["DeviceId"] = new SelectList(
                    _context.Devices.Where(d => d.IsAvailable), "Id", "Name");

                ViewData["StudentId"] = new SelectList(
                    _context.Students.Where(s => !s.HasActiveLoan), "Id", "StudentNumber");
                    
                return View(loan);
            }

            loan.LoanDate = DateTime.Now; 
            _context.Add(loan);
            device.IsAvailable = false; 
            student.HasActiveLoan = true; 
                
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Loans/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loan = await _context.Loans.FindAsync(id);
            if (loan == null)
            {
                return NotFound();
            }
            return View(loan);
        }

        // POST: Loans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,LoanDate,DeviceId,StudentId")] Loan loan)
        {
            if (id != loan.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoanExists(loan.Id))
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
            return View(loan);
        }

        // GET: Loans/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loan = await _context.Loans
                .Include(l => l.Device)
                .Include(l => l.Student)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (loan == null)
            {
                return NotFound();
            }

            return View(loan);
        }

        // POST: Loans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var loan = await _context.Loans
                .Include(l => l.Device)
                .Include(l => l.Student)
                .FirstOrDefaultAsync(l => l.Id ==id);           

            if (loan == null)
            {
                return NotFound();
            }

            if (loan.Device != null && loan.Student != null)
            {
                loan.Device.IsAvailable = true; 
                loan.Student.HasActiveLoan = false; 

                _context.Loans.Remove(loan);
            }
        
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LoanExists(int id)
        {
            return _context.Loans.Any(e => e.Id == id);
        }
    }
}
