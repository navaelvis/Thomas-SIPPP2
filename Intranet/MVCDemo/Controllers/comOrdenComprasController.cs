using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Dominio.Compras;
using MVCDemo.Models;

namespace MVCDemo.Controllers
{
    public class comOrdenComprasController : Controller
    {
        private readonly MVCDemoContext _context;

        public comOrdenComprasController(MVCDemoContext context)
        {
            _context = context;
        }

        // GET: comOrdenCompras
        public async Task<IActionResult> Index()
        {
            return View(await _context.comOrdenCompra.ToListAsync());
        }

        // GET: comOrdenCompras/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comOrdenCompra = await _context.comOrdenCompra
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comOrdenCompra == null)
            {
                return NotFound();
            }

            return View(comOrdenCompra);
        }

        // GET: comOrdenCompras/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: comOrdenCompras/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CodigoOrdenCompra,IdProveedor,NumeroOrdenCompra,Fecha,Solictante,Cerrada,Aprobada,AprobacionTecnica,Impresa,IdCondicionPago,IdGrupoProveedor,Completa,Cancelada,CanceladaPor,MotivoParaCancelar,IdRequisicion,FechaCreada,FechaAprobada,FechaRecibida,FechaCerrada,FechaCreacion,FechaModificacion,Usuario,Observacion,Correlativo,AprobadoPor,AprobacionTecnicaPor,CerradoPor")] comOrdenCompra comOrdenCompra)
        {
            if (ModelState.IsValid)
            {
                _context.Add(comOrdenCompra);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(comOrdenCompra);
        }

        // GET: comOrdenCompras/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comOrdenCompra = await _context.comOrdenCompra.FindAsync(id);
            if (comOrdenCompra == null)
            {
                return NotFound();
            }
            return View(comOrdenCompra);
        }

        // POST: comOrdenCompras/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CodigoOrdenCompra,IdProveedor,NumeroOrdenCompra,Fecha,Solictante,Cerrada,Aprobada,AprobacionTecnica,Impresa,IdCondicionPago,IdGrupoProveedor,Completa,Cancelada,CanceladaPor,MotivoParaCancelar,IdRequisicion,FechaCreada,FechaAprobada,FechaRecibida,FechaCerrada,FechaCreacion,FechaModificacion,Usuario,Observacion,Correlativo,AprobadoPor,AprobacionTecnicaPor,CerradoPor")] comOrdenCompra comOrdenCompra)
        {
            if (id != comOrdenCompra.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(comOrdenCompra);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!comOrdenCompraExists(comOrdenCompra.Id))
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
            return View(comOrdenCompra);
        }

        // GET: comOrdenCompras/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comOrdenCompra = await _context.comOrdenCompra
                .FirstOrDefaultAsync(m => m.Id == id);
            if (comOrdenCompra == null)
            {
                return NotFound();
            }

            return View(comOrdenCompra);
        }

        // POST: comOrdenCompras/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var comOrdenCompra = await _context.comOrdenCompra.FindAsync(id);
            _context.comOrdenCompra.Remove(comOrdenCompra);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool comOrdenCompraExists(int id)
        {
            return _context.comOrdenCompra.Any(e => e.Id == id);
        }
    }
}
