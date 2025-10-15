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

namespace KoIntegration.Controllers
{
    public class InvoiceLinesController : Controller
    {
        private RetailDBEntities db = new RetailDBEntities();

        // GET: InvoiceLines
        public async Task<ActionResult> Index()
        {
            var invoiceLines = db.InvoiceLines.Include(i => i.Product).Include(i => i.PurchaseInvoice).Include(i => i.SalesInvoice);
            return View(await invoiceLines.ToListAsync());
        }

        // GET: InvoiceLines/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InvoiceLine invoiceLine = await db.InvoiceLines.FindAsync(id);
            if (invoiceLine == null)
            {
                return HttpNotFound();
            }
            return View(invoiceLine);
        }

        // GET: InvoiceLines/Create
        public ActionResult Create()
        {
            ViewBag.ProductId = new SelectList(db.Products, "Id", "SKU");
            ViewBag.InvoiceId = new SelectList(db.PurchaseInvoices, "Id", "Currency");
            ViewBag.InvoiceId = new SelectList(db.SalesInvoices, "Id", "Currency");
            return View();
        }

        // POST: InvoiceLines/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,InvoiceType,InvoiceId,ProductId,Description,Quantity,UnitPrice,Discount")] InvoiceLine invoiceLine)
        {
            if (ModelState.IsValid)
            {
                db.InvoiceLines.Add(invoiceLine);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            ViewBag.ProductId = new SelectList(db.Products, "Id", "SKU", invoiceLine.ProductId);
            ViewBag.InvoiceId = new SelectList(db.PurchaseInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            ViewBag.InvoiceId = new SelectList(db.SalesInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            return View(invoiceLine);
        }

        // GET: InvoiceLines/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InvoiceLine invoiceLine = await db.InvoiceLines.FindAsync(id);
            if (invoiceLine == null)
            {
                return HttpNotFound();
            }
            ViewBag.ProductId = new SelectList(db.Products, "Id", "SKU", invoiceLine.ProductId);
            ViewBag.InvoiceId = new SelectList(db.PurchaseInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            ViewBag.InvoiceId = new SelectList(db.SalesInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            return View(invoiceLine);
        }

        // POST: InvoiceLines/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,InvoiceType,InvoiceId,ProductId,Description,Quantity,UnitPrice,Discount")] InvoiceLine invoiceLine)
        {
            if (ModelState.IsValid)
            {
                db.Entry(invoiceLine).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            ViewBag.ProductId = new SelectList(db.Products, "Id", "SKU", invoiceLine.ProductId);
            ViewBag.InvoiceId = new SelectList(db.PurchaseInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            ViewBag.InvoiceId = new SelectList(db.SalesInvoices, "Id", "Currency", invoiceLine.InvoiceId);
            return View(invoiceLine);
        }

        // GET: InvoiceLines/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            InvoiceLine invoiceLine = await db.InvoiceLines.FindAsync(id);
            if (invoiceLine == null)
            {
                return HttpNotFound();
            }
            return View(invoiceLine);
        }

        // POST: InvoiceLines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            InvoiceLine invoiceLine = await db.InvoiceLines.FindAsync(id);
            db.InvoiceLines.Remove(invoiceLine);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
