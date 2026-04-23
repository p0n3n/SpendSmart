using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpendSmart.Data;
using SpendSmart.Models;

namespace SpendSmart.Controllers;

[Authorize] // 1. This ensures you must be logged in to see or add expenses
public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    // 2. This part links the database context we made earlier to this controller
    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        // Check if the user is logged in using the built-in 'User' object
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var allExpenses = _context.Expenses.ToList();
            ViewBag.Total = allExpenses.Sum(x => x.Value);
            ViewBag.IsLoggedIn = true; // Simple flag for the view
            return View(allExpenses);
        }

        ViewBag.IsLoggedIn = false;
        return View();
    }



    // 3. This loads the list of expenses and calculates the total
    public IActionResult Expenses()
    {
        var allExpenses = _context.Expenses.ToList();

        // Summing all values to show at the top of the table
        ViewBag.Total = allExpenses.Sum(x => x.Value);

        return View(allExpenses);
    }

    // 4. This shows the form. If 'id' is sent, it finds the expense to edit it.
    public IActionResult CreateEditExpense(int? id)
    {
        if (id != null)
        {
            var expenseInDb = _context.Expenses.Find(id);
            return View(expenseInDb);
        }
        return View();
    }

    // 5. This is called when you hit the "Submit" button on the form
    [HttpPost]
    public IActionResult CreateEditExpenseForm(Expense model)
    {
        if (model.Id == 0)
        {
            _context.Expenses.Add(model); // If Id is 0, it's a brand new expense
        }
        else
        {
            _context.Expenses.Update(model); // If Id exists, we are updating an old one
        }

        _context.SaveChanges(); // 6. This saves the changes to the real database
        return RedirectToAction("Expenses"); // Go back to the table view
    }

    // 7. This deletes an expense by its ID
    public IActionResult DeleteExpense(int id)
    {
        var expenseInDb = _context.Expenses.Find(id);
        if (expenseInDb != null)
        {
            _context.Expenses.Remove(expenseInDb);
            _context.SaveChanges();
        }
        return RedirectToAction("Expenses");
    }
}
