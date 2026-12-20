using CustomersMvc.Data;
using CustomersMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CustomersMvc.Controllers;

public sealed class CustomersController(CustomerContext db, ILogger<CustomersController> logger) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(string? q, string? sort)
    {
        q = q?.Trim();
        if (q?.Length > 100) q = q[..100];
        ViewBag.Query = q;
        ViewBag.Sort = sort is "first" or "first-desc" or "last-desc" ? sort : "last";
        IQueryable<Customer> query = db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(c => c.FirstName.Contains(q) || c.LastName.Contains(q) || c.Email.Contains(q));
        query = sort switch
        {
            "first" => query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ThenBy(c => c.Id),
            "first-desc" => query.OrderByDescending(c => c.FirstName).ThenBy(c => c.LastName).ThenBy(c => c.Id),
            "last-desc" => query.OrderByDescending(c => c.LastName).ThenBy(c => c.FirstName).ThenBy(c => c.Id),
            _ => query.OrderBy(c => c.LastName).ThenBy(c => c.FirstName).ThenBy(c => c.Id)
        };
        return View(await query.ToListAsync());
    }

    [HttpGet]
    public Task<IActionResult> Details(int id) => ShowCustomer(id, "Details");

    [HttpGet]
    public IActionResult Create() => View(new CustomerInput());

    [HttpPost]
    public async Task<IActionResult> Create(CustomerInput input)
    {
        if (!ModelState.IsValid) return View(input);
        var customer = new Customer();
        Apply(customer, input);
        db.Customers.Add(customer);
        if (!await Save()) return View(input);
        TempData["Notice"] = "Клієнта успішно додано.";
        return RedirectToAction(nameof(Details), new { customer.Id });
    }

    [HttpGet]
    public Task<IActionResult> Edit(int id) => ShowCustomer(id, "Edit");

    [HttpPost]
    public async Task<IActionResult> Edit(int id, CustomerInput input)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer is null) return Missing();
        ViewBag.CustomerId = id;
        if (!ModelState.IsValid) return View(input);
        Apply(customer, input);
        if (!await Save()) return View(input);
        TempData["Notice"] = "Зміни збережено.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public Task<IActionResult> Delete(int id) => ShowCustomer(id, "Delete");

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var customer = await db.Customers.FindAsync(id);
        if (customer is null) return Missing();
        db.Customers.Remove(customer);
        if (!await Save()) return View("Delete", customer);
        TempData["Notice"] = "Клієнта видалено.";
        return RedirectToAction(nameof(Index));
    }

    [Route("Customers/Problem")]
    public IActionResult ProblemPage()
    {
        Response.StatusCode = 500;
        return View("Problem");
    }

    private async Task<IActionResult> ShowCustomer(int id, string view)
    {
        var customer = await db.Customers.AsNoTracking().SingleOrDefaultAsync(c => c.Id == id);
        if (customer is null) return Missing();
        ViewBag.CustomerId = customer.Id;
        return View(view, customer);
    }

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        return View("Missing");
    }

    private static void Apply(Customer row, CustomerInput input)
    {
        row.FirstName = input.FirstName.Trim();
        row.LastName = input.LastName.Trim();
        row.Email = input.Email.Trim();
    }

    private async Task<bool> Save()
    {
        try
        {
            await db.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            logger.LogWarning("Не вдалося зберегти зміни до картки клієнта.");
            ModelState.AddModelError(string.Empty, "Не вдалося зберегти зміни. Спробуйте ще раз.");
            return false;
        }
    }
}
