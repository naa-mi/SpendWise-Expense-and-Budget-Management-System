using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;

namespace SpendWise
{
    internal class Program
    {
        public class BudgetOverrun
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; }
            public decimal MonthlyBudget { get; set; }
            public decimal TotalExpense { get; set; }
        }

        public class ApprovedExpense
        {
            public string CategoryName { get; set; }
            public decimal TotalExpense { get; set; }
        }

        static async Task Main(string[] args)
        {
            var http = new HttpClient();
            http.BaseAddress = new Uri("http://192.168.1.59/SpendWiseAPI/");

            while (true)
            {
                try
                {
                    Console.WriteLine("\n==================================");
                    Console.WriteLine("          SPENDWISE");
                    Console.WriteLine("==================================");
                    Console.WriteLine("  1. Expense Categories");
                    Console.WriteLine("  2. Employees");
                    Console.WriteLine("  3. Expenses");
                    Console.WriteLine("  4. Reports");
                    Console.WriteLine("  5. Exit");
                    Console.WriteLine("==================================");

                    Console.Write("Enter your choice: ");
                    int choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            while (true)
                            {
                                try
                                {
                                    Console.WriteLine("\n===== EXPENSE CATEGORIES =====");
                                    Console.WriteLine("1. Add Expense Category");
                                    Console.WriteLine("2. View Categories");
                                    Console.WriteLine("3. View Specific Category");
                                    Console.WriteLine("4. Update Expense Category");
                                    Console.WriteLine("5. Delete Expense Category");
                                    Console.WriteLine("0. Back to Main Menu");

                                    Console.Write("Enter your choice: ");
                                    int choiceCat = Convert.ToInt32(Console.ReadLine());

                                    switch (choiceCat)
                                    {
                                        case 1:
                                            while (true)
                                            {
                                                // Add Expense Category
                                                string name;
                                                string description;
                                                decimal budget;

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Category Name:");
                                                    name = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(name))
                                                    {
                                                        Console.WriteLine("Category name cannot be empty.");
                                                    }
                                                    else if (name.Any(c => !char.IsLetter(c) && c != ' '))
                                                    {
                                                        Console.WriteLine("Name should contain only alphabets and spaces.");
                                                    }
                                                    else
                                                    {
                                                        break;
                                                    }
                                                }

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Category Description:");
                                                    description = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(description))
                                                    {
                                                        Console.WriteLine("Description cannot be empty.");
                                                    }
                                                    else
                                                    {
                                                        break;
                                                    }
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Enter Monthly Budget:");
                                                        budget = Convert.ToDecimal(Console.ReadLine());

                                                        if (budget < 0)
                                                        {
                                                            Console.WriteLine("Budget cannot be negative.");
                                                        }
                                                        else
                                                        {
                                                            break;
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Please enter a valid number.");
                                                    }
                                                }

                                                ExpenseCategory category = new ExpenseCategory()
                                                {
                                                    CategoryName = name,
                                                    Description = description,
                                                    MonthlyBudget = budget
                                                };

                                                var add = await http.PostAsJsonAsync("SpendWise/AddCategory", category);

                                                if (add.IsSuccessStatusCode)
                                                {
                                                    Console.WriteLine("Category added successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Category already exists or failed to add.");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }

                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 2:
                                            // View Categories
                                            var allCategories = await http.GetFromJsonAsync<List<ExpenseCategory>>("SpendWise/ViewCategory/");

                                            foreach (var item in allCategories)
                                            {
                                                Console.WriteLine("Category ID: " + item.CategoryId);
                                                Console.WriteLine("Category Name: " + item.CategoryName);
                                                Console.WriteLine("Description: " + item.Description);
                                                Console.WriteLine("Monthly Budget: " + item.MonthlyBudget);
                                                Console.WriteLine("--------------------------------");
                                            }
                                            break;

                                        case 3:
                                            //View Category By Id                             
                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("Enter Category ID:");
                                                    int id = Convert.ToInt32(Console.ReadLine());

                                                    var viewCategory = await http.GetFromJsonAsync<ExpenseCategory>("SpendWise/ViewCategoryId?id=" + id);

                                                    if (viewCategory != null)
                                                    {
                                                        Console.WriteLine("Category ID: " + viewCategory.CategoryId);
                                                        Console.WriteLine("Category Name: " + viewCategory.CategoryName);
                                                        Console.WriteLine("Description: " + viewCategory.Description);
                                                        Console.WriteLine("Monthly Budget: " + viewCategory.MonthlyBudget);
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Category not found!");
                                                    }
                                                }
                                                catch (Exception)
                                                {
                                                    Console.WriteLine("Enter a valid number");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }

                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 4:
                                            // Update Expense Category
                                            int Catid;
                                            int updateChoice;

                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("Enter Category ID:");
                                                    Catid = Convert.ToInt32(Console.ReadLine());

                                                    if (Catid <= 0)
                                                    {
                                                        Console.WriteLine("Category ID must be greater than zero.");
                                                        continue;
                                                    }
                                                    break;
                                                }
                                                catch
                                                {
                                                    Console.WriteLine("Enter a valid Category ID.");
                                                }
                                            }
                                            var categoryDetails = await http.GetFromJsonAsync<ExpenseCategory>("SpendWise/ViewCategoryId?id=" + Catid);

                                            if (categoryDetails != null)
                                            {
                                                Console.WriteLine("\n===== EXISTING CATEGORY DETAILS =====");
                                                Console.WriteLine("Category ID: " + categoryDetails.CategoryId);
                                                Console.WriteLine("Category Name: " + categoryDetails.CategoryName);
                                                Console.WriteLine("Description: " + categoryDetails.Description);
                                                Console.WriteLine("Monthly Budget: " + categoryDetails.MonthlyBudget);

                                                while (true)
                                                {
                                                    Console.WriteLine("\n===== UPDATE CATEGORY =====");
                                                    Console.WriteLine("1. Update Category Name");
                                                    Console.WriteLine("2. Update Description");
                                                    Console.WriteLine("3. Update Monthly Budget");
                                                    Console.WriteLine("0. Back");

                                                    Console.WriteLine("Enter your choice:");
                                                    try
                                                    {
                                                        updateChoice = Convert.ToInt32(Console.ReadLine());
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid choice.");
                                                        continue;
                                                    }

                                                    if (updateChoice == 0)
                                                    {
                                                        break;
                                                    }

                                                    switch (updateChoice)
                                                    {
                                                        case 1:
                                                            string Catname;

                                                            while (true)
                                                            {
                                                                Console.WriteLine("Enter New Category Name:");
                                                                Catname = Console.ReadLine();

                                                                if (string.IsNullOrWhiteSpace(Catname))
                                                                {
                                                                    Console.WriteLine("Name cannot be empty.");
                                                                    continue;
                                                                }
                                                                else if (Catname.Any(c => !char.IsLetter(c) && c != ' '))
                                                                {
                                                                    Console.WriteLine("Name should contain only alphabets and spaces.");
                                                                    continue;
                                                                }
                                                                break;
                                                            }

                                                            categoryDetails.CategoryName = Catname;
                                                            break;

                                                        case 2:
                                                            string Catdescription;

                                                            while (true)
                                                            {
                                                                Console.WriteLine("Enter New Description:");
                                                                Catdescription = Console.ReadLine();

                                                                if (string.IsNullOrWhiteSpace(Catdescription))
                                                                {
                                                                    Console.WriteLine("Description cannot be empty.");
                                                                    continue;
                                                                }
                                                                break;
                                                            }

                                                            categoryDetails.Description = Catdescription;
                                                            break;

                                                        case 3:
                                                            decimal Catbudget;

                                                            while (true)
                                                            {
                                                                try
                                                                {
                                                                    Console.WriteLine("Enter New Monthly Budget:");
                                                                    Catbudget = Convert.ToDecimal(Console.ReadLine());

                                                                    if (Catbudget < 0)
                                                                    {
                                                                        Console.WriteLine("Budget cannot be negative.");
                                                                    }
                                                                    else
                                                                    {
                                                                        break;
                                                                    }
                                                                }
                                                                catch
                                                                {
                                                                    Console.WriteLine("Enter a valid number.");
                                                                }
                                                            }

                                                            categoryDetails.MonthlyBudget = Catbudget;
                                                            break;

                                                        default:
                                                            Console.WriteLine("Invalid choice!");
                                                            continue;
                                                    }

                                                    var update = await http.PatchAsJsonAsync("SpendWise/UpdateCategory?id=" + Catid, categoryDetails);

                                                    if (update.IsSuccessStatusCode)
                                                    {
                                                        Console.WriteLine("Category updated successfully!");

                                                        Console.WriteLine("\n===== UPDATED CATEGORY DETAILS =====");
                                                        Console.WriteLine("Category ID: " + categoryDetails.CategoryId);
                                                        Console.WriteLine("Category Name: " + categoryDetails.CategoryName);
                                                        Console.WriteLine("Description: " + categoryDetails.Description);
                                                        Console.WriteLine("Monthly Budget: " + categoryDetails.MonthlyBudget);
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Category update failed!");
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Category not found!");
                                            }
                                            break;

                                        case 5:
                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("Enter Category ID to delete:");
                                                    int deleteId = Convert.ToInt32(Console.ReadLine());

                                                    var deleteResponse = await http.DeleteAsync("SpendWise/DeleteCategory?id=" + deleteId);

                                                    string deleteResult = await deleteResponse.Content.ReadAsStringAsync();

                                                    Console.WriteLine(deleteResult);

                                                    string ans;
                                                    while (true)
                                                    {
                                                        Console.Write("\nDo you want to continue? (Y/N): ");
                                                        ans = Console.ReadLine().ToUpper();

                                                        if (ans == "Y" || ans == "N")
                                                        {
                                                            break;
                                                        }

                                                        Console.WriteLine("Enter Y or N");
                                                    }
                                                    if (ans == "N")
                                                    {
                                                        break;
                                                    }
                                                }
                                                catch (Exception)
                                                {
                                                    Console.WriteLine("Category Id not found");
                                                }
                                            }
                                            break;

                                        case 0:
                                            break;

                                        default:
                                            Console.WriteLine("Enter a valid option");
                                            break;
                                    }

                                    if (choiceCat == 0)
                                    {
                                        break;
                                    }
                                }
                                catch (Exception)
                                {                                   
                                    Console.WriteLine("Enter a valid choice");
                                }
                            }
                            break;

                        case 2:
                            while (true)
                            {
                                try
                                {
                                    Console.WriteLine("\n===== EMPLOYEES =====");
                                    Console.WriteLine("1. Add Employee");
                                    Console.WriteLine("2. View Employees");
                                    Console.WriteLine("3. View Specific Employee");
                                    Console.WriteLine("4. Update Employee");
                                    Console.WriteLine("5. Delete Employee");
                                    Console.WriteLine("0. Back to Main Menu");

                                    Console.Write("Enter your choice: ");
                                    int choiceEmp = Convert.ToInt32(Console.ReadLine());

                                    switch (choiceEmp)
                                    {
                                        case 1:
                                            // Add Employee
                                            while (true)
                                            {
                                                string name;
                                                string department;
                                                string email;

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Employee Name:");
                                                    name = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(name))
                                                    {
                                                        Console.WriteLine("Employee name cannot be empty.");
                                                    }
                                                    else if (name.Any(c => !char.IsLetter(c) && c != ' '))
                                                    {
                                                        Console.WriteLine("Name should contain only alphabets and spaces.");
                                                    }
                                                    else
                                                    {
                                                        break;
                                                    }
                                                }

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Department:");
                                                    department = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(department))
                                                    {
                                                        Console.WriteLine("Department cannot be empty.");
                                                    }
                                                    else if (department.Any(c => !char.IsLetter(c) && c != ' '))
                                                    {
                                                        Console.WriteLine("Department should contain only alphabets and spaces.");
                                                    }
                                                    else
                                                    {
                                                        break;
                                                    }
                                                }

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Email:");
                                                    email = Console.ReadLine().ToLower();

                                                    if (string.IsNullOrWhiteSpace(email))
                                                    {
                                                        Console.WriteLine("Email cannot be empty.");
                                                    }
                                                    else if (!email.Contains("@") || !email.Contains("."))
                                                    {
                                                        Console.WriteLine("Enter a valid email address.");
                                                    }
                                                    else
                                                    {
                                                        break;
                                                    }
                                                }

                                                Employee employee = new Employee()
                                                {
                                                    EmployeeName = name,
                                                    Department = department,
                                                    Email = email
                                                };

                                                var add = await http.PostAsJsonAsync("SpendWise/AddEmployee", employee);

                                                if (add.IsSuccessStatusCode)
                                                {
                                                    Console.WriteLine("Employee added successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Employee already exists or failed to add.");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }

                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 2:
                                            // View Employees
                                            var allEmployees = await http.GetFromJsonAsync<List<Employee>>("SpendWise/ViewEmployee/");

                                            if (allEmployees == null || allEmployees.Count == 0)
                                            {
                                                Console.WriteLine("No employees found.");
                                            }
                                            else
                                            {
                                                foreach (var item in allEmployees)
                                                {
                                                    Console.WriteLine("Employee ID: " + item.EmployeeId);
                                                    Console.WriteLine("Employee Name: " + item.EmployeeName);
                                                    Console.WriteLine("Department: " + item.Department);
                                                    Console.WriteLine("Email: " + item.Email);
                                                    Console.WriteLine("--------------------------------");
                                                }
                                            }
                                            break;

                                        case 3:
                                            // View Specific Employee
                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("Enter Employee ID:");
                                                    int id = Convert.ToInt32(Console.ReadLine());

                                                    if (id <= 0)
                                                    {
                                                        Console.WriteLine("Employee ID must be greater than zero.");
                                                        continue;
                                                    }

                                                    var viewEmployee = await http.GetFromJsonAsync<Employee>("SpendWise/ViewEmployeeId?id=" + id);

                                                    if (viewEmployee != null)
                                                    {
                                                        Console.WriteLine("\n===== EMPLOYEE DETAILS =====");
                                                        Console.WriteLine("Employee ID: " + viewEmployee.EmployeeId);
                                                        Console.WriteLine("Employee Name: " + viewEmployee.EmployeeName);
                                                        Console.WriteLine("Department: " + viewEmployee.Department);
                                                        Console.WriteLine("Email: " + viewEmployee.Email);
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Employee not found!");
                                                    }
                                                }
                                                catch
                                                {
                                                    Console.WriteLine("Enter a valid Employee ID.");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }
                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 4:
                                            // Update Employee
                                            int employeeId;

                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("Enter Employee ID:");
                                                    employeeId = Convert.ToInt32(Console.ReadLine());

                                                    if (employeeId <= 0)
                                                    {
                                                        Console.WriteLine("Employee ID must be greater than zero.");
                                                        continue;
                                                    }
                                                    break;
                                                }
                                                catch
                                                {
                                                    Console.WriteLine("Enter a valid Employee ID.");
                                                }
                                            }

                                            var employeeDetails = await http.GetFromJsonAsync<Employee>("SpendWise/ViewEmployeeId?id=" + employeeId);

                                            if (employeeDetails != null)
                                            {
                                                Console.WriteLine("\n===== EXISTING EMPLOYEE DETAILS =====");
                                                Console.WriteLine("Employee ID: " + employeeDetails.EmployeeId);
                                                Console.WriteLine("Employee Name: " + employeeDetails.EmployeeName);
                                                Console.WriteLine("Department: " + employeeDetails.Department);
                                                Console.WriteLine("Email: " + employeeDetails.Email);

                                                while (true)
                                                {
                                                    Console.WriteLine("\n===== UPDATE EMPLOYEE =====");
                                                    Console.WriteLine("1. Update Employee Name");
                                                    Console.WriteLine("2. Update Department");
                                                    Console.WriteLine("3. Update Email");
                                                    Console.WriteLine("0. Back");
                                                    Console.WriteLine("Enter your choice:");

                                                    int updateChoice;

                                                    try
                                                    {
                                                        updateChoice = Convert.ToInt32(Console.ReadLine());
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid choice.");
                                                        continue;
                                                    }

                                                    if (updateChoice == 0)
                                                    {
                                                        break;
                                                    }

                                                    switch (updateChoice)
                                                    {
                                                        case 1:
                                                            string employeeName;

                                                            while (true)
                                                            {
                                                                Console.WriteLine("Enter New Employee Name:");
                                                                employeeName = Console.ReadLine();

                                                                if (string.IsNullOrWhiteSpace(employeeName))
                                                                {
                                                                    Console.WriteLine("Name cannot be empty.");
                                                                }
                                                                else if (employeeName.Any(c => !char.IsLetter(c) && c != ' '))
                                                                {
                                                                    Console.WriteLine("Name should contain only alphabets and spaces.");
                                                                }
                                                                else
                                                                {
                                                                    break;
                                                                }
                                                            }

                                                            employeeDetails.EmployeeName = employeeName;
                                                            break;

                                                        case 2:
                                                            string employeeDept;

                                                            while (true)
                                                            {
                                                                Console.WriteLine("Enter New Department:");
                                                                employeeDept = Console.ReadLine();

                                                                if (string.IsNullOrWhiteSpace(employeeDept))
                                                                {
                                                                    Console.WriteLine("Department cannot be empty.");
                                                                }
                                                                else if (employeeDept.Any(c => !char.IsLetter(c) && c != ' '))
                                                                {
                                                                    Console.WriteLine("Department should contain only alphabets and spaces.");
                                                                }
                                                                else
                                                                {
                                                                    break;
                                                                }
                                                            }

                                                            employeeDetails.Department = employeeDept;
                                                            break;

                                                        case 3:
                                                            string employeeEmail;

                                                            while (true)
                                                            {
                                                                Console.WriteLine("Enter New Email:");
                                                                employeeEmail = Console.ReadLine().ToLower();

                                                                if (string.IsNullOrWhiteSpace(employeeEmail))
                                                                {
                                                                    Console.WriteLine("Email cannot be empty.");
                                                                }
                                                                else if (!employeeEmail.Contains("@") || !employeeEmail.Contains("."))
                                                                {
                                                                    Console.WriteLine("Enter a valid email address.");
                                                                }
                                                                else
                                                                {
                                                                    break;
                                                                }
                                                            }

                                                            employeeDetails.Email = employeeEmail;
                                                            break;

                                                        default:
                                                            Console.WriteLine("Invalid choice!");
                                                            continue;
                                                    }

                                                    var update = await http.PatchAsJsonAsync("SpendWise/UpdateEmployee?id=" + employeeId, employeeDetails);

                                                    if (update.IsSuccessStatusCode)
                                                    {
                                                        Console.WriteLine("Employee updated successfully!");

                                                        Console.WriteLine("\n===== UPDATED EMPLOYEE DETAILS =====");
                                                        Console.WriteLine("Employee ID: " + employeeDetails.EmployeeId);
                                                        Console.WriteLine("Employee Name: " + employeeDetails.EmployeeName);
                                                        Console.WriteLine("Department: " + employeeDetails.Department);
                                                        Console.WriteLine("Email: " + employeeDetails.Email);
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Employee update failed!");
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Employee not found!");
                                            }
                                            break;

                                        case 5:
                                            try
                                            {
                                                Console.WriteLine("Enter Employee ID to delete:");
                                                int deleteId = Convert.ToInt32(Console.ReadLine());

                                                var deleteResponse = await http.DeleteAsync("SpendWise/DeleteEmployee?id=" + deleteId);

                                                string deleteResult = await deleteResponse.Content.ReadAsStringAsync();

                                                Console.WriteLine(deleteResult);
                                            }
                                            catch (Exception)
                                            {
                                                Console.WriteLine("Enter a valid Id");
                                            }
                                            break;

                                        case 0:
                                            break;

                                        default:
                                            Console.WriteLine("Enter a valid choice.");
                                            break;
                                    }
                                    if (choiceEmp == 0)
                                    {
                                        break;
                                    }
                                }
                                catch (Exception)
                                {

                                    Console.WriteLine("Enter a valid choice.");
                                }
                            }
                            break;

                        case 3:
                            while (true)
                            {
                                try
                                {
                                    Console.WriteLine("\n===== EXPENSES =====");
                                    Console.WriteLine("1. Submit Expense");
                                    Console.WriteLine("2. View All Expenses");
                                    Console.WriteLine("3. Approve or Reject Expense");
                                    Console.WriteLine("4. Search Expenses");
                                    Console.WriteLine("5. Delete Expenses");
                                    Console.WriteLine("0. Back to Main Menu");

                                    Console.Write("Enter your choice: ");
                                    int choiceExp = Convert.ToInt32(Console.ReadLine());

                                    switch (choiceExp)
                                    {
                                        case 1:
                                            // Submit Expense
                                            while (true)
                                            {
                                                int categoryId;
                                                int employeeId;
                                                DateTime date;
                                                string description;
                                                decimal amount;

                                                var allCategories = await http.GetFromJsonAsync<List<ExpenseCategory>>("SpendWise/ViewCategory");

                                                if (allCategories == null || allCategories.Count == 0)
                                                {
                                                    Console.WriteLine("No categories available. Please add a category first.");
                                                    break;
                                                }

                                                Console.WriteLine("\nAvailable Categories:");

                                                foreach (var item in allCategories)
                                                {
                                                    Console.WriteLine(item.CategoryId + ". " + item.CategoryName);
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Select Category ID:");
                                                        categoryId = Convert.ToInt32(Console.ReadLine());

                                                        if (categoryId <= 0 || !allCategories.Any(c => c.CategoryId == categoryId))
                                                        {
                                                            Console.WriteLine("Invalid Category ID. Select an available category.");
                                                            continue;
                                                        }
                                                        break;
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid Category ID.");
                                                    }
                                                }

                                                var allEmployees = await http.GetFromJsonAsync<List<Employee>>("SpendWise/ViewEmployee");

                                                if (allEmployees == null || allEmployees.Count == 0)
                                                {
                                                    Console.WriteLine("No employees available. Please add an employee first.");
                                                    break;
                                                }

                                                Console.WriteLine("\nAvailable Employees:");

                                                foreach (var item in allEmployees)
                                                {
                                                    Console.WriteLine(item.EmployeeId + ". " + item.EmployeeName);
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Select Employee ID:");
                                                        employeeId = Convert.ToInt32(Console.ReadLine());

                                                        if (employeeId <= 0 || !allEmployees.Any(e => e.EmployeeId == employeeId))
                                                        {
                                                            Console.WriteLine("Invalid Employee ID. Select an available employee.");
                                                            continue;
                                                        }
                                                        break;
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid Employee ID.");
                                                    }
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Enter Expense Date (yyyy-MM-dd):");
                                                        date = Convert.ToDateTime(Console.ReadLine());
                                                        break;
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid date.");
                                                    }
                                                }

                                                while (true)
                                                {
                                                    Console.WriteLine("Enter Description:");
                                                    description = Console.ReadLine();

                                                    if (string.IsNullOrWhiteSpace(description))
                                                    {
                                                        Console.WriteLine("Description cannot be empty.");
                                                    }
                                                    else 
                                                    {
                                                        break;
                                                    }
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Enter Amount:");
                                                        amount = Convert.ToDecimal(Console.ReadLine());

                                                        if (amount <= 0)
                                                        {
                                                            Console.WriteLine("Amount must be greater than zero.");
                                                        }
                                                        else
                                                        {
                                                            break;
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid amount.");
                                                    }
                                                }

                                                Expense expense = new Expense()
                                                {
                                                    CategoryId = categoryId,
                                                    EmployeeId = employeeId,
                                                    ExpenseDate = date,
                                                    Description = description,
                                                    Amount = amount,
                                                    Status = "Pending"
                                                };

                                                var add = await http.PostAsJsonAsync("SpendWise/AddExpense", expense);

                                                if (add.IsSuccessStatusCode)
                                                {
                                                    Console.WriteLine("Expense submitted successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Failed to submit expense.");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }

                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 2:
                                            // View All Expenses
                                            var allExpenses = await http.GetFromJsonAsync<List<Expense>>("SpendWise/ViewExpense/");
                                            var allCat = await http.GetFromJsonAsync<List<ExpenseCategory>>("SpendWise/ViewCategory/");
                                            var allEmp = await http.GetFromJsonAsync<List<Employee>>("SpendWise/ViewEmployee/");

                                            if (allExpenses == null || allExpenses.Count == 0)
                                            {
                                                Console.WriteLine("No expenses found.");
                                            }
                                            else
                                            {
                                                foreach (var item in allExpenses)
                                                {
                                                    var category = allCat.FirstOrDefault(c => c.CategoryId == item.CategoryId);
                                                    var employee = allEmp.FirstOrDefault(e => e.EmployeeId == item.EmployeeId);

                                                    Console.WriteLine("\nExpense ID: " + item.ExpenseId);
                                                    Console.WriteLine("Category Name: " + category.CategoryName);
                                                    Console.WriteLine("Employee Name: " + employee.EmployeeName);
                                                    Console.WriteLine("Expense Date: " + item.ExpenseDate.ToString("yyyy-MM-dd"));
                                                    Console.WriteLine("Description: " + item.Description);
                                                    Console.WriteLine("Amount: " + item.Amount);
                                                    Console.WriteLine("Status: " + item.Status);
                                                    Console.WriteLine("--------------------------------");
                                                }
                                            }
                                            break;

                                        case 3:
                                            // Approve or Reject Expense
                                            while (true)
                                            {
                                                int expenseId;
                                                int choiceStatus;

                                                var expensesList = await http.GetFromJsonAsync<List<Expense>>("SpendWise/ViewExpense/");

                                                if (expensesList == null || expensesList.Count == 0)
                                                {
                                                    Console.WriteLine("No expenses available.");
                                                    break;
                                                }

                                                Console.WriteLine("\nPending Expenses:");

                                                foreach (var item in expensesList.Where(e => e.Status == "Pending"))
                                                {
                                                    Console.WriteLine(item.ExpenseId + ". " + item.Description);
                                                }
                                               
                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("Enter Expense ID:");
                                                        expenseId = Convert.ToInt32(Console.ReadLine());

                                                        if (expenseId <= 0 || !expensesList.Any(e => e.ExpenseId == expenseId))
                                                        {
                                                            Console.WriteLine("Invalid Expense ID. Enter an available Expense ID.");
                                                            continue;
                                                        }

                                                        break;
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid Expense ID.");
                                                    }
                                                }

                                                while (true)
                                                {
                                                    try
                                                    {
                                                        Console.WriteLine("\n1. Approve");
                                                        Console.WriteLine("2. Reject");
                                                        Console.WriteLine("Select an option:");
                                                        choiceStatus = Convert.ToInt32(Console.ReadLine());

                                                        if (choiceStatus == 1 || choiceStatus == 2)
                                                        {
                                                            break;
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine("Select either 1 or 2.");
                                                        }
                                                    }
                                                    catch
                                                    {
                                                        Console.WriteLine("Enter a valid option.");
                                                    }
                                                }

                                                string status = "";

                                                if (choiceStatus == 1)
                                                {
                                                    status = "Approved";
                                                }
                                                else if (choiceStatus == 2)
                                                {
                                                    status = "Rejected";
                                                }

                                                var update = await http.PatchAsJsonAsync("SpendWise/UpdateExpenseStatus?id=" + expenseId, status);

                                                if (update.IsSuccessStatusCode)
                                                {
                                                    Console.WriteLine("Expense status updated successfully!");
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Expense status update failed.");
                                                }

                                                string ans;
                                                while (true)
                                                {
                                                    Console.Write("\nDo you want to continue? (Y/N): ");
                                                    ans = Console.ReadLine().ToUpper();

                                                    if (ans == "Y" || ans == "N")
                                                    {
                                                        break;
                                                    }

                                                    Console.WriteLine("Enter Y or N");
                                                }
                                                if (ans == "N")
                                                {
                                                    break;
                                                }
                                            }
                                            break;

                                        case 4:
                                            // Search Expenses
                                            while (true)
                                            {
                                                try
                                                {
                                                    Console.WriteLine("\n===== SEARCH EXPENSES =====");
                                                    Console.WriteLine("1. Search by Date Range");
                                                    Console.WriteLine("2. Search by Employee");
                                                    Console.WriteLine("3. Search by Category");
                                                    Console.WriteLine("4. Search by Status");
                                                    Console.WriteLine("0. Back to Expenses");

                                                    Console.Write("Enter your choice: ");
                                                    int searchChoice = Convert.ToInt32(Console.ReadLine());

                                                    switch (searchChoice)
                                                    {
                                                        case 1:
                                                            // Search by Date Range
                                                            DateTime startDate;
                                                            DateTime endDate;

                                                            while (true)
                                                            {
                                                                try
                                                                {
                                                                    Console.WriteLine("Enter Start Date (yyyy-MM-dd):");
                                                                    startDate = Convert.ToDateTime(Console.ReadLine());

                                                                    Console.WriteLine("Enter End Date (yyyy-MM-dd):");
                                                                    endDate = Convert.ToDateTime(Console.ReadLine());

                                                                    if (startDate > endDate)
                                                                    {
                                                                        Console.WriteLine("Start Date cannot be later than End Date.");
                                                                        continue;
                                                                    }
                                                                    break;
                                                                }
                                                                catch
                                                                {
                                                                    Console.WriteLine("Enter valid dates.");
                                                                }
                                                            }
                                                            var searchDate = await http.GetFromJsonAsync<List<Expense>>("SpendWise/SearchbyDate?startDate=" + startDate.ToString("yyyy-MM-dd") +"&endDate=" + endDate.ToString("yyyy-MM-dd"));

                                                            if (searchDate == null || searchDate.Count == 0)
                                                            {
                                                                Console.WriteLine("No expenses found.");
                                                            }
                                                            else
                                                            {
                                                                foreach (var item in searchDate)
                                                                {
                                                                    Console.WriteLine("Expense ID: " + item.ExpenseId);
                                                                    Console.WriteLine("Employee ID: " + item.EmployeeId);
                                                                    Console.WriteLine("Category ID: " + item.CategoryId);
                                                                    Console.WriteLine("Date: " + item.ExpenseDate);
                                                                    Console.WriteLine("Description: " + item.Description);
                                                                    Console.WriteLine("Amount: " + item.Amount);
                                                                    Console.WriteLine("Status: " + item.Status);
                                                                    Console.WriteLine("--------------------------------");
                                                                }
                                                            }
                                                            break;

                                                        case 2:
                                                            // Search by Employee
                                                            int empId;

                                                            var searchEmployeesList = await http.GetFromJsonAsync<List<Employee>>("SpendWise/ViewEmployee");

                                                            if (searchEmployeesList == null || searchEmployeesList.Count == 0)
                                                            {
                                                                Console.WriteLine("No employees found.");
                                                                break;
                                                            }
                                                            foreach (var item in searchEmployeesList)
                                                            {
                                                                Console.WriteLine(item.EmployeeId + ". " + item.EmployeeName);
                                                            }
                                                            while (true)
                                                            {
                                                                try
                                                                {
                                                                    Console.WriteLine("Enter Employee ID:");
                                                                    empId = Convert.ToInt32(Console.ReadLine());

                                                                    if (empId <= 0 || !searchEmployeesList.Any(e => e.EmployeeId == empId))
                                                                    {
                                                                        Console.WriteLine("Invalid Employee ID.");
                                                                        continue;
                                                                    }
                                                                    break;
                                                                }
                                                                catch
                                                                {
                                                                    Console.WriteLine("Enter a valid Employee ID.");
                                                                }
                                                            }
                                                            var searchEmp = await http.GetFromJsonAsync<List<Expense>>("SpendWise/SearchbyEmp?id=" + empId);

                                                            if (searchEmp == null || searchEmp.Count == 0)
                                                            {
                                                                Console.WriteLine("No expenses found.");
                                                            }
                                                            else
                                                            {
                                                                foreach (var item in searchEmp)
                                                                {
                                                                    Console.WriteLine("Expense ID: " + item.ExpenseId);
                                                                    Console.WriteLine("Employee ID: " + item.EmployeeId);
                                                                    Console.WriteLine("Category ID: " + item.CategoryId);
                                                                    Console.WriteLine("Date: " + item.ExpenseDate);
                                                                    Console.WriteLine("Description: " + item.Description);
                                                                    Console.WriteLine("Amount: " + item.Amount);
                                                                    Console.WriteLine("Status: " + item.Status);
                                                                    Console.WriteLine("--------------------------------");
                                                                }
                                                            }
                                                            break;

                                                        case 3:
                                                            // Search by Category
                                                            int catId;

                                                            var searchCategoriesList = await http.GetFromJsonAsync<List<ExpenseCategory>>("SpendWise/ViewCategory");

                                                            if (searchCategoriesList == null || searchCategoriesList.Count == 0)
                                                            {
                                                                Console.WriteLine("No categories found.");
                                                                break;
                                                            }

                                                            foreach (var item in searchCategoriesList)
                                                            {
                                                                Console.WriteLine(item.CategoryId + ". " + item.CategoryName);
                                                            }
                                                            while (true)
                                                            {
                                                                try
                                                                {
                                                                    Console.WriteLine("Enter Category ID:");
                                                                    catId = Convert.ToInt32(Console.ReadLine());

                                                                    if (catId <= 0 || !searchCategoriesList.Any(c => c.CategoryId == catId))
                                                                    {
                                                                        Console.WriteLine("Invalid Category ID.");
                                                                        continue;
                                                                    }
                                                                    break;
                                                                }
                                                                catch
                                                                {
                                                                    Console.WriteLine("Enter a valid Category ID.");
                                                                }
                                                            }

                                                            var searchCat = await http.GetFromJsonAsync<List<Expense>>("SpendWise/SearchbyCat?id=" + catId);

                                                            if (searchCat == null || searchCat.Count == 0)
                                                            {
                                                                Console.WriteLine("No expenses found.");
                                                            }
                                                            else
                                                            {
                                                                foreach (var item in searchCat)
                                                                {
                                                                    Console.WriteLine("Expense ID: " + item.ExpenseId);
                                                                    Console.WriteLine("Employee ID: " + item.EmployeeId);
                                                                    Console.WriteLine("Category ID: " + item.CategoryId);
                                                                    Console.WriteLine("Date: " + item.ExpenseDate);
                                                                    Console.WriteLine("Description: " + item.Description);
                                                                    Console.WriteLine("Amount: " + item.Amount);
                                                                    Console.WriteLine("Status: " + item.Status);
                                                                    Console.WriteLine("--------------------------------");
                                                                }
                                                            }
                                                            break;

                                                        case 4:
                                                            // Search by Status
                                                            int statusChoice;
                                                            string searchStatusText = "";

                                                            Console.WriteLine("\n1. Pending");
                                                            Console.WriteLine("2. Approved");
                                                            Console.WriteLine("3. Rejected");

                                                            Console.Write("Enter your choice: ");
                                                            statusChoice = Convert.ToInt32(Console.ReadLine());

                                                            if (statusChoice == 1)
                                                            {
                                                                searchStatusText = "Pending";
                                                            }
                                                            else if (statusChoice == 2)
                                                            {
                                                                searchStatusText = "Approved";
                                                            }
                                                            else if (statusChoice == 3)
                                                            {
                                                                searchStatusText = "Rejected";
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine("Invalid choice.");
                                                                continue;
                                                            }
                                                            var searchStatus = await http.GetFromJsonAsync<List<Expense>>("SpendWise/SearchbyStatus?status=" + searchStatusText);

                                                            if (searchStatus == null || searchStatus.Count == 0)
                                                            {
                                                                Console.WriteLine("No expenses found.");
                                                            }
                                                            else
                                                            {
                                                                foreach (var item in searchStatus)
                                                                {
                                                                    Console.WriteLine("Expense ID: " + item.ExpenseId);
                                                                    Console.WriteLine("Employee ID: " + item.EmployeeId);
                                                                    Console.WriteLine("Category ID: " + item.CategoryId);
                                                                    Console.WriteLine("Date: " + item.ExpenseDate);
                                                                    Console.WriteLine("Description: " + item.Description);
                                                                    Console.WriteLine("Amount: " + item.Amount);
                                                                    Console.WriteLine("Status: " + item.Status);
                                                                    Console.WriteLine("--------------------------------");
                                                                }
                                                            }
                                                            break;

                                                        case 0:
                                                            break;

                                                        default:
                                                            Console.WriteLine("Enter a valid choice.");
                                                            continue;
                                                    }

                                                    if (searchChoice == 0)
                                                    {
                                                        break;
                                                    }

                                                    string ans;
                                                    while (true)
                                                    {
                                                        Console.Write("\nDo you want to continue? (Y/N): ");
                                                        ans = Console.ReadLine().ToUpper();

                                                        if (ans == "Y" || ans == "N")
                                                        {
                                                            break;
                                                        }

                                                        Console.WriteLine("Enter Y or N");
                                                    }
                                                    if (ans == "N")
                                                    {
                                                        break;
                                                    }
                                                }
                                                catch (Exception)
                                                {

                                                    Console.WriteLine("Enter a valid choice.");
                                                }
                                            }
                                            break;

                                        case 5:
                                            try
                                            {
                                                Console.WriteLine("Enter Expense ID to delete:");
                                                int deleteId = Convert.ToInt32(Console.ReadLine());

                                                var deleteResponse = await http.DeleteAsync("SpendWise/DeleteExpense?id=" + deleteId);
                                                string deleteResult = await deleteResponse.Content.ReadAsStringAsync();
                                                Console.WriteLine(deleteResult);
                                            }
                                            catch (Exception)
                                            {
                                                Console.WriteLine("Enter a valid Id");
                                            }
                                            break;

                                        case 0:
                                            break;

                                        default:
                                            Console.WriteLine("Enter a valid choice.");
                                            break;
                                    }
                                    if (choiceExp == 0)
                                    {
                                        break;
                                    }
                                }
                                catch (Exception)
                                {
                                    Console.WriteLine("Enter a valid choice.");
                                }
                            }
                            break;

                        case 4:
                            while (true)
                            {
                                try
                                {
                                    int month;
                                    int year;

                                    while (true)
                                    {
                                        try
                                        {
                                            Console.WriteLine("Enter Month (1-12):");
                                            month = Convert.ToInt32(Console.ReadLine());

                                            if (month < 1 || month > 12)
                                            {
                                                Console.WriteLine("Enter a month between 1 and 12.");
                                                continue;
                                            }
                                            break;
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Enter a valid month.");
                                        }
                                    }

                                    while (true)
                                    {
                                        try
                                        {
                                            Console.WriteLine("Enter Year:");
                                            year = Convert.ToInt32(Console.ReadLine());

                                            if (year < 1000 || year > 9999)
                                            {
                                                Console.WriteLine("Enter a valid four-digit year.");
                                                continue;
                                            }

                                            break;
                                        }
                                        catch
                                        {
                                            Console.WriteLine("Enter a valid year.");
                                        }
                                    }

                                    Console.WriteLine("\n========== MONTHLY EXPENSE REPORT ==========");
                                    Console.WriteLine("Month: " + month + " / Year: " + year);

                                    // Total Expenses
                                    var total = await http.GetFromJsonAsync<decimal>("SpendWise/ViewTotalExpenses?month=" + month + "&year=" + year);
                                    Console.WriteLine("\nTotal Expenses: " + total);

                                    // Approved Expenses by Category
                                    Console.WriteLine("\n===== APPROVED EXPENSES BY CATEGORY =====");
                                    var approved = await http.GetFromJsonAsync<List<ApprovedExpense>>("SpendWise/ViewApprovedExpenses?month=" + month + "&year=" + year);

                                    foreach (var item in approved)
                                    {
                                        Console.WriteLine(item.CategoryName + " : " + item.TotalExpense);
                                    }

                                    // Remaining Budget
                                    var remaining = await http.GetFromJsonAsync<decimal>("SpendWise/ViewRemainingBudget?month=" + month + "&year=" + year);
                                    Console.WriteLine("\nRemaining Budget: " + remaining);

                                    // Budget Overruns
                                    Console.WriteLine("\n===== BUDGET OVERRUNS =====");
                                    var overrun = await http.GetFromJsonAsync<List<BudgetOverrun>>("SpendWise/ViewBudgetOverruns?month=" + month + "&year=" + year);

                                    if (overrun.Count > 0)
                                    {
                                        foreach (var item in overrun)
                                        {
                                            Console.WriteLine("Category Name: " + item.CategoryName);
                                            Console.WriteLine("Monthly Budget: " + item.MonthlyBudget);
                                            Console.WriteLine("Total Expense: " + item.TotalExpense);
                                            Console.WriteLine("Overrun Amount: " + (item.TotalExpense - item.MonthlyBudget));
                                            Console.WriteLine("--------------------------------");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("No budget overruns!");
                                    }
                                    Console.WriteLine("\n========== END OF REPORT ==========");

                                    string ans;
                                    while (true)
                                    {
                                        Console.Write("\nDo you want to continue? (Y/N): ");
                                        ans = Console.ReadLine().ToUpper();

                                        if (ans == "Y" || ans == "N")
                                        {
                                            break;
                                        }
                                        Console.WriteLine("Enter Y or N");
                                    }
                                    if (ans == "N")
                                    {
                                        break;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;

                        case 5:
                            Console.WriteLine("\n========================================");
                            Console.WriteLine("       Thank You for Using SpendWise!");
                            Console.WriteLine("========================================");
                            return;

                        default:
                            Console.WriteLine("Enter a valid choice");
                            break;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("Enter a valid choice");
                }
            }
        }
    }
}