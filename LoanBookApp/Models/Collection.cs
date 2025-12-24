using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanBookApp.Models
{
    public class Collection
    {
        public int CollectionId { get; set; }
        public int LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? CollectedDate { get; set; }
    }
}
