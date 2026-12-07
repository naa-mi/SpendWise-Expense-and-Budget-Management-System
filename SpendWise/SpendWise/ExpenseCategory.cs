using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpendWise
{
    internal class ExpenseCategory
    {
        public int CategoryId {  get; set; }
        public string CategoryName {  get; set; }
        public string Description { get; set; }
        public decimal MonthlyBudget {  get; set; }
    }
}
