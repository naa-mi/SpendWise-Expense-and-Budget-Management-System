using System.ComponentModel.DataAnnotations;

namespace SpendWiseAPI.Models
{
    public class Expense
    {
        [Key]
        public int ExpenseId { get; set; }
        public int CategoryId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
    }
}
