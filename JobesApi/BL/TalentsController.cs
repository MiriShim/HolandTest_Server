using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace JobesApi.BL
{
    public class TalentsController : Controller
    {
        // GET: Talents
        public ActionResult Index()
        {
            return View();
        }

        // GET: Talents/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Talents/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Talents/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Talents/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Talents/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Talents/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Talents/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
