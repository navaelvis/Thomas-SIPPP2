using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MVCDemo.Controllers
{
    public class CRUDDemoController : Controller
    {
        // GET: CRUDDemo
        public ActionResult Index()
        {
            return View();
        }

        // GET: CRUDDemo/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: CRUDDemo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: CRUDDemo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CRUDDemo/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: CRUDDemo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: CRUDDemo/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: CRUDDemo/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}