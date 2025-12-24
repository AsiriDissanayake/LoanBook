using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoanBookApp.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int CustomerId { get; set; }
        public decimal LoanAmount { get; set; }
        public int Installments { get; set; }
        public decimal RemainingAmount { get; set; }
        public int RemainingInstallments { get; set; }
        public string Status { get; set; }
    }
}
