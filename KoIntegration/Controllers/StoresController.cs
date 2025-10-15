using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using KoIntegration;
using Newtonsoft.Json;

namespace KoIntegration.Controllers
{
    public class StoresController : Controller
    {
        private RetailDBEntities db = new RetailDBEntities();

        // GET: Stores (traditional MVC approach)
        public async Task<ActionResult> Index()
        {
            return View(await db.Stores.ToListAsync());
        }

        // GET: Stores/Knockout - New action for Knockout implementation
        public ActionResult Knockout()
        {
            return View();
        }

        // API-like actions for Knockout implementation
        // GET: Stores/GetStores
        public async Task<JsonResult> GetStores()
        {
            var stores = await db.Stores
                .Select(s => new {
                    s.Id,
                    s.Name,
                    s.Address,
                    s.Currency,
                    s.CreatedAt
                })
                .ToListAsync();

            return Json(stores, JsonRequestBehavior.AllowGet); // ASP.NET MVC
        }

        // GET: Stores/GetStore/5
        public async Task<JsonResult> GetStore(Guid id)
        {
            var store = await db.Stores.FindAsync(id);
            return Json(store, JsonRequestBehavior.AllowGet);
        }

        // POST: Stores/CreateStore
        [HttpPost]
        public async Task<JsonResult> CreateStore(Store store)
        {
            if (ModelState.IsValid)
            {
                // If Id is not provided, generate a new one
                if (store.Id == Guid.Empty)
                {
                    store.Id = Guid.NewGuid();
                }

                // Set CreatedAt if not provided
                if (store.CreatedAt == default(DateTime))
                {
                    store.CreatedAt = DateTime.Now;
                }

                db.Stores.Add(store);
                await db.SaveChangesAsync();
                return Json(new { success = true, data = store });
            }

            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors) });
        }

        // POST: Stores/UpdateStore
        [HttpPost]
        public async Task<JsonResult> UpdateStore(Store store)
        {
            if (ModelState.IsValid)
            {
                db.Entry(store).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return Json(new { success = true, data = store });
            }

            return Json(new { success = false, errors = ModelState.Values.SelectMany(v => v.Errors) });
        }

        // POST: Stores/DeleteStore
        [HttpPost]
        public async Task<JsonResult> DeleteStore(Guid id)
        {
            var store = await db.Stores.FindAsync(id);
            if (store != null)
            {
                db.Stores.Remove(store);
                await db.SaveChangesAsync();
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Store not found" });
        }

        // GET: Stores/Details/5
        public async Task<ActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Store store = await db.Stores.FindAsync(id);
            if (store == null)
            {
                return HttpNotFound();
            }
            return View(store);
        }

        // GET: Stores/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Stores/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Name,Address,Currency,CreatedAt")] Store store)
        {
            if (ModelState.IsValid)
            {
                store.Id = Guid.NewGuid();
                db.Stores.Add(store);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(store);
        }

        // GET: Stores/Edit/5
        public async Task<ActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Store store = await db.Stores.FindAsync(id);
            if (store == null)
            {
                return HttpNotFound();
            }
            return View(store);
        }

        // POST: Stores/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Name,Address,Currency,CreatedAt")] Store store)
        {
            if (ModelState.IsValid)
            {
                db.Entry(store).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(store);
        }

        // GET: Stores/Delete/5
        public async Task<ActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Store store = await db.Stores.FindAsync(id);
            if (store == null)
            {
                return HttpNotFound();
            }
            return View(store);
        }

        // POST: Stores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(Guid id)
        {
            Store store = await db.Stores.FindAsync(id);
            db.Stores.Remove(store);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }


    }
}