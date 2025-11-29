using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineFacultyEvaluationSystem.Models;
using TeachersEvaluationSystem.Data;

namespace OnlineFacultyEvaluationSystem.Controllers
{
    public class EvaluationItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EvaluationItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: EvaluationItems
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.EvaluationItems.Include(e => e.Evaluation).Include(e => e.Questionnaire);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: EvaluationItems/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationItem = await _context.EvaluationItems
                .Include(e => e.Evaluation)
                .Include(e => e.Questionnaire)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (evaluationItem == null)
            {
                return NotFound();
            }

            return View(evaluationItem);
        }

        // GET: EvaluationItems/Create
        public IActionResult Create()
        {
            ViewData["EvaluationId"] = new SelectList(_context.Evaluations, "Id", "Id");
            ViewData["QuestionnaireId"] = new SelectList(_context.Questionnaires, "QuestionnaireId", "QuestionnaireId");
            return View();
        }

        // POST: EvaluationItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EvaluationId,QuestionnaireId,Rating")] EvaluationItem evaluationItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(evaluationItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EvaluationId"] = new SelectList(_context.Evaluations, "Id", "Id", evaluationItem.EvaluationId);
            ViewData["QuestionnaireId"] = new SelectList(_context.Questionnaires, "QuestionnaireId", "QuestionnaireId", evaluationItem.QuestionnaireId);
            return View(evaluationItem);
        }

        // GET: EvaluationItems/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationItem = await _context.EvaluationItems.FindAsync(id);
            if (evaluationItem == null)
            {
                return NotFound();
            }
            ViewData["EvaluationId"] = new SelectList(_context.Evaluations, "Id", "Id", evaluationItem.EvaluationId);
            ViewData["QuestionnaireId"] = new SelectList(_context.Questionnaires, "QuestionnaireId", "QuestionnaireId", evaluationItem.QuestionnaireId);
            return View(evaluationItem);
        }

        // POST: EvaluationItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EvaluationId,QuestionnaireId,Rating")] EvaluationItem evaluationItem)
        {
            if (id != evaluationItem.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evaluationItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EvaluationItemExists(evaluationItem.Id))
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
            ViewData["EvaluationId"] = new SelectList(_context.Evaluations, "Id", "Id", evaluationItem.EvaluationId);
            ViewData["QuestionnaireId"] = new SelectList(_context.Questionnaires, "QuestionnaireId", "QuestionnaireId", evaluationItem.QuestionnaireId);
            return View(evaluationItem);
        }

        // GET: EvaluationItems/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var evaluationItem = await _context.EvaluationItems
                .Include(e => e.Evaluation)
                .Include(e => e.Questionnaire)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (evaluationItem == null)
            {
                return NotFound();
            }

            return View(evaluationItem);
        }

        // POST: EvaluationItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var evaluationItem = await _context.EvaluationItems.FindAsync(id);
            if (evaluationItem != null)
            {
                _context.EvaluationItems.Remove(evaluationItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EvaluationItemExists(int id)
        {
            return _context.EvaluationItems.Any(e => e.Id == id);
        }
    }
}
