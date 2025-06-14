using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCDemo.Models;
using Modelo.Sistemas;

namespace MVCDemo.Controllers
{
    public class sisSolicitudViewModelController : Controller
    {
        private readonly MVCDemoContext _context;

        //public sisSolicitudViewModelController(MVCDemoContext context)
        //{
        //    _context = context;
        //}

        public sisSolicitudViewModelController()
        {
        }

        // GET: sisSolicitudViewModel
        //public async Task<IActionResult> Index()
        //{
        //    //return View(await _context.sisSolicitudViewModel.ToListAsync());
        //    return View();
        //}

        public IActionResult Index()
        {
            List<sisSolicitudViewModel> lista = new List<sisSolicitudViewModel>();
            lista.Add(
                new sisSolicitudViewModel { Id = 0, IdTrabajador = 2215, Solicitante = "Nava Elvis" });
            return View(lista);
        }

        // GET: sisSolicitudViewModel/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sisSolicitudViewModel = await _context.sisSolicitudViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sisSolicitudViewModel == null)
            {
                return NotFound();
            }

            return View(sisSolicitudViewModel);
        }

        // GET: sisSolicitudViewModel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: sisSolicitudViewModel/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdTrabajador,Solicitante,FechaDeSolicitud,Referencia,Descripcion,Observacion,Estado,FechaInicio,FechaFin,Info,Admin")] sisSolicitudViewModel sisSolicitudViewModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(sisSolicitudViewModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(sisSolicitudViewModel);
        }

        // GET: sisSolicitudViewModel/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            //var sisSolicitudViewModel = await _context.sisSolicitudViewModel.FindAsync(id);
            var sisSolicitudViewModel = new sisSolicitudViewModel { Id = 0, IdTrabajador = 2215, Solicitante = "Nava Elvis" };
            if (sisSolicitudViewModel == null)
            {
                return NotFound();
            }
            return View(sisSolicitudViewModel);
        }

        // POST: sisSolicitudViewModel/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, [Bind("Id,IdTrabajador,Solicitante,FechaDeSolicitud,Referencia,Descripcion,Observacion,Estado,FechaInicio,FechaFin,Info,Admin")] sisSolicitudViewModel sisSolicitudViewModel)
        //{
        //    if (id != sisSolicitudViewModel.Id)
        //    {
        //        return NotFound();
        //    }

        //    if (ModelState.IsValid)
        //    {
        //        try
        //        {
        //            _context.Update(sisSolicitudViewModel);
        //            await _context.SaveChangesAsync();
        //        }
        //        catch (DbUpdateConcurrencyException)
        //        {
        //            if (!sisSolicitudViewModelExists(sisSolicitudViewModel.Id))
        //            {
        //                return NotFound();
        //            }
        //            else
        //            {
        //                throw;
        //            }
        //        }
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(sisSolicitudViewModel);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([Bind("Id,IdTrabajador,Solicitante,FechaDeSolicitud,Referencia,Descripcion,Observacion,Estado,FechaInicio,FechaFin,Info,Admin")] sisSolicitudViewModel sisSolicitudViewModel)
        {
            //if (id != sisSolicitudViewModel.Id)
            //{
            //    return NotFound();
            //}

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(sisSolicitudViewModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!sisSolicitudViewModelExists(sisSolicitudViewModel.Id))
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
            return View(sisSolicitudViewModel);
        }

        // GET: sisSolicitudViewModel/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sisSolicitudViewModel = await _context.sisSolicitudViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (sisSolicitudViewModel == null)
            {
                return NotFound();
            }

            return View(sisSolicitudViewModel);
        }

        // POST: sisSolicitudViewModel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var sisSolicitudViewModel = await _context.sisSolicitudViewModel.FindAsync(id);
            _context.sisSolicitudViewModel.Remove(sisSolicitudViewModel);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool sisSolicitudViewModelExists(int id)
        {
            return _context.sisSolicitudViewModel.Any(e => e.Id == id);
        }
    }
}
