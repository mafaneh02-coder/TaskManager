using firstProj.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using firstProj.Models;

namespace firstProj.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context)
        { 
            _context = context; 
        }
        // GET: CategoriesController
        public async Task<ActionResult> Index()
        {
           var Categories= await _context.Categories.ToListAsync();
            return View(Categories);
        }

        // GET: CategoriesController/Details/5
       

        // GET: CategoriesController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CategoriesController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Categories category)
        {
            if(!ModelState.IsValid)
                return View(category); 
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }
                return RedirectToAction(nameof(Index));
           
        }

        // GET: CategoriesController/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var Categories= await _context.Categories.FindAsync(id);
            if(Categories == null)
                return NotFound();
            return View(Categories);
        }

        // POST: CategoriesController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(int id, Categories category)
        {
            if(id !=category.Id)
                return BadRequest();
            if(!ModelState.IsValid)
                return View(category);
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
           
                return RedirectToAction(nameof(Index));
           
        }

        // GET: CategoriesController/Delete/5
        public ActionResult Delete(int id)
        { 
            return View();
        }

        // POST: CategoriesController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id, Categories category)
        {
            var Categories =_context.Categories.Find(id);
            if(Categories != null)
            {
                _context.Categories.Remove(Categories);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
           
        }
    }
}
