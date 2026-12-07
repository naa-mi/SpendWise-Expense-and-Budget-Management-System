using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpendWise
{
    internal class Expense
    {
        public int ExpenseId {  get; set; }
        public int CategoryId {  get; set; }
        public int EmployeeId {  get; set; }
        public DateTime ExpenseDate { get; set; }
        public string Description {  get; set; }
        public decimal Amount {  get; set; }
        public string Status {  get; set; }
    }
}
