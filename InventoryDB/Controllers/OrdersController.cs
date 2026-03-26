using InventoryDB.Data;
using InventoryDB.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace InventoryDB.Controllers
{
    public class OrdersController : Controller
    {
        private readonly InventoryDbContext _context;

        public OrdersController(InventoryDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var orders = _context.Orders.Include(o => o.Customer).ToList();
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefault(o => o.Id == id);

            if (order == null) return NotFound();

            return View(order);
        }

        public IActionResult Create()
        {
            ViewBag.Customers = _context.Customers.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (ModelState.IsValid)
            {
                order.Status = "Pending";
                order.OrderDate = DateTime.Now;

                _context.Orders.Add(order);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = _context.Customers.ToList();
            return View(order);
        }

        public IActionResult Edit(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            ViewBag.Customers = _context.Customers.ToList();
            return View(order);
        }

        [HttpPost]
        public IActionResult Edit(Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Orders.Update(order);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.Customers = _context.Customers.ToList();
            return View(order);
        }

        public IActionResult Complete(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Completed";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Cancel(int id)
        {
            var order = _context.Orders.Find(id);
            if (order == null) return NotFound();

            order.Status = "Cancelled";
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}