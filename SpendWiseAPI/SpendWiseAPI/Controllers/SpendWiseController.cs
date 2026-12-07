using Microsoft.AspNetCore.Mvc;
using SpendWiseAPI.DataAccess;
using SpendWiseAPI.Models;

namespace SpendWiseAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SpendWiseController : Controller
    {
        private readonly SpendWiseDBContext dbcontext;
        public SpendWiseController(SpendWiseDBContext context)
        {
            dbcontext = context;
        }

        [HttpGet]
        [Route("ViewCategory")]
        public IActionResult ViewCategory()
        {
            var view = dbcontext.ExpenseCategory.ToList();
            return Ok(view);
        }

        [HttpGet]
        [Route("ViewCategoryId")]
        public IActionResult ViewCategoryId(int id)
        {
            var viewId = dbcontext.ExpenseCategory.FirstOrDefault(s => s.CategoryId == id);
            if (viewId == null)
            {
                return NotFound("Category not found");
            }
            return Ok(viewId);
        }

        [HttpPost]
        [Route("AddCategory")]
        public IActionResult AddCategory([FromBody] ExpenseCategory value)
        {
            if (dbcontext.ExpenseCategory.Any(c => c.CategoryName.ToLower() == value.CategoryName.ToLower()))
            {
                return BadRequest("Category already exists");
            }

            dbcontext.ExpenseCategory.Add(value);
            dbcontext.SaveChanges();
            return Ok("Category added successfully");
        }

        [HttpPatch]
        [Route("UpdateCategory")]
        public IActionResult UpdateCategory(int id, [FromBody] ExpenseCategory updatedCat)
        {
            var update = dbcontext.ExpenseCategory.FirstOrDefault(s=>s.CategoryId==id);
            if(update== null)
            {
                return NotFound("Category not found");
            }

            update.CategoryName= updatedCat.CategoryName;
            update.Description= updatedCat.Description;
            update.MonthlyBudget= updatedCat.MonthlyBudget;
            dbcontext.SaveChanges();
            return Ok("Category updated succesfully");
        }

        [HttpDelete]
        [Route("DeleteCategory")]
        public IActionResult DeleteCategory(int id)
        {
            var delete = dbcontext.ExpenseCategory.FirstOrDefault(s => s.CategoryId == id);

            if (delete == null)
            {
                return NotFound("Category not found");
            }

            var usedInExpense = dbcontext.Expense.Any(e => e.CategoryId == id);

            if (usedInExpense)
            {
                return BadRequest("Cannot delete category because it is used in expenses");
            }

            dbcontext.ExpenseCategory.Remove(delete);
            dbcontext.SaveChanges();

            return Ok("Category deleted successfully");
        }

        [HttpGet]
        [Route("ViewEmployee")]
        public IActionResult ViewEmployee()
        {
            var view = dbcontext.Employee.ToList();
            return Ok(view);
        }

        [HttpGet]
        [Route("ViewEmployeeId")]
        public IActionResult ViewEmployeeId(int id)
        {
            var viewId = dbcontext.Employee.FirstOrDefault(s => s.EmployeeId == id);
            if (viewId == null)
            {
                return NotFound("Employee not found");
            }
            return Ok(viewId);
        }

        [HttpPost]
        [Route("AddEmployee")]
        public IActionResult AddEmployee([FromBody] Employee addEmp)
        {
            if (dbcontext.Employee.Any(e => e.EmployeeName.ToLower() == addEmp.EmployeeName.ToLower()))
            {
                return BadRequest("Employee already exists");
            }
            dbcontext.Employee.Add(addEmp);
            dbcontext.SaveChanges();
            return Ok("Employee added successfully");
        }

        [HttpPatch]
        [Route("UpdateEmployee")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee value)
        {
            var update = dbcontext.Employee.FirstOrDefault(s => s.EmployeeId == id);
            if (update == null)
            {
                return NotFound("Employee not found");
            }

            update.EmployeeName = value.EmployeeName;
            update.Department = value.Department;
            update.Email = value.Email;
            dbcontext.SaveChanges();
            return Ok("Employee updated succesfully");
        }

        [HttpDelete]
        [Route("DeleteEmployee")]
        public IActionResult DeleteEmployee(int id)
        {
            var delete = dbcontext.Employee.FirstOrDefault(s => s.EmployeeId == id);

            if (delete == null)
            {
                return NotFound("Employee not found");
            }

            var usedInExpense = dbcontext.Expense.Any(e => e.EmployeeId == id);

            if (usedInExpense)
            {
                return BadRequest("Cannot delete employee because it is used in expenses");
            }

            dbcontext.Employee.Remove(delete);
            dbcontext.SaveChanges();

            return Ok("Employee deleted successfully");
        }

        [HttpGet]
        [Route("ViewExpense")]
        public IActionResult ViewExpense()
        {
            var data = dbcontext.Expense.ToList();
            return Ok(data);
        }

        [HttpGet]
        [Route("ViewExpenseId")]
        public IActionResult ViewExpenseId(int id)
        {
            var viewId = dbcontext.Expense.FirstOrDefault(s => s.ExpenseId == id);
            if (viewId == null)
            {
                return NotFound("Expense not found");
            }
            return Ok(viewId);
        }

        [HttpPost]
        [Route("AddExpense")]
        public IActionResult AddExpense([FromBody] Expense value)
        {
            dbcontext.Expense.Add(value);
            dbcontext.SaveChanges();
            return Ok("Expense added successfully");
        }

        [HttpPatch]
        [Route("UpdateExpenseStatus")]
        public IActionResult UpdateExpenseStatus(int id, [FromBody] string status)
        {
            var update = dbcontext.Expense.FirstOrDefault(s => s.ExpenseId == id);
            if (update == null)
            {
                return NotFound("Expense not found");
            }

            update.Status = status;
            dbcontext.SaveChanges();
            return Ok("Expense status updated successfully");
        }

        [HttpDelete]
        [Route("DeleteExpense")]
        public IActionResult DeleteExpense(int id)
        {
            var delete = dbcontext.Expense.FirstOrDefault(s => s.ExpenseId == id);

            if (delete == null)
            {
                return NotFound("Expense not found");
            }

            dbcontext.Expense.Remove(delete);
            dbcontext.SaveChanges();

            return Ok("Expense deleted successfully");
        }

        [HttpGet]
        [Route("SearchbyDate")]
        public IActionResult SearchbyDate(DateTime startDate, DateTime endDate)
        {
            var searchDate = dbcontext.Expense.Where(s => s.ExpenseDate.Date >= startDate.Date && s.ExpenseDate.Date <= endDate.Date).ToList();

            if (searchDate.Count == 0)
            {
                return NotFound("No expenses found");
            }

            return Ok(searchDate);
        }

        [HttpGet]
        [Route("SearchbyEmp")]
        public IActionResult SearchbyEmp(int id)
        {
            var searchEmp = dbcontext.Expense.Where(s => s.EmployeeId == id).ToList();

            if (searchEmp.Count == 0)
            {
                return NotFound("No expenses found");
            }
            return Ok(searchEmp);
        }

        [HttpGet]
        [Route("SearchbyCat")]
        public IActionResult SearchbyCat(int id)
        {
            var searchCat = dbcontext.Expense.Where(s => s.CategoryId == id).ToList();

            if (searchCat.Count == 0)
            {
                return NotFound("No expenses found");
            }
            return Ok(searchCat);
        }

        [HttpGet]
        [Route("SearchbyStatus")]
        public IActionResult SearchbyStatus(string status)
        {
            var searchStatus = dbcontext.Expense.Where(s => s.Status == status).ToList();

            if (searchStatus.Count == 0)
            {
                return NotFound("No expenses found");
            }
            return Ok(searchStatus);
        }

        [HttpGet]
        [Route("ViewTotalExpenses")]
        public IActionResult ViewTotalExpenses(int month, int year)
        {
            var total = dbcontext.Expense.Where(s => s.ExpenseDate.Month == month &&s.ExpenseDate.Year == year).Sum(s => s.Amount);
            return Ok(total);
        }

        [HttpGet]
        [Route("ViewApprovedExpenses")]
        public IActionResult ViewApprovedExpenses(int month, int year)
        {
            var approved = dbcontext.ExpenseCategory.Select(c => new
            {
                CategoryName = c.CategoryName,
                TotalExpense = dbcontext.Expense.Where(e => e.CategoryId == c.CategoryId &&
                                e.Status == "Approved" &&
                                e.ExpenseDate.Month == month &&
                                e.ExpenseDate.Year == year)
                    .Sum(e => e.Amount)
            }).ToList();

            return Ok(approved);
        }

        [HttpGet]
        [Route("ViewRemainingBudget")]
        public IActionResult ViewRemainingBudget(int month, int year)
        {
            var budget = dbcontext.ExpenseCategory.Sum(s => s.MonthlyBudget);

            var expenses = dbcontext.Expense
                .Where(s => s.Status == "Approved" &&
                            s.ExpenseDate.Month == month &&
                            s.ExpenseDate.Year == year)
                .Sum(s => s.Amount);

            var remaining = budget - expenses;

            return Ok(remaining);
        }

        [HttpGet]
        [Route("ViewBudgetOverruns")]
        public IActionResult ViewBudgetOverruns(int month, int year)
        {
            var overrun = dbcontext.ExpenseCategory.Select(c => new
            {
                CategoryId = c.CategoryId,
                CategoryName = c.CategoryName,
                MonthlyBudget = c.MonthlyBudget,
                TotalExpense = dbcontext.Expense
                    .Where(e => e.CategoryId == c.CategoryId &&
                                e.Status == "Approved" &&
                                e.ExpenseDate.Month == month &&
                                e.ExpenseDate.Year == year)
                    .Sum(e => e.Amount)
            })
            .Where(s => s.TotalExpense > s.MonthlyBudget)
            .ToList();

            return Ok(overrun);
        }

    }
}
