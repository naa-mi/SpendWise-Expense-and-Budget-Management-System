using System.ComponentModel.DataAnnotations;

namespace SpendWiseAPI.Models
{
    public class ExpenseCategory
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Description { get; set; }
        public decimal MonthlyBudget { get; set; }
    }
}
