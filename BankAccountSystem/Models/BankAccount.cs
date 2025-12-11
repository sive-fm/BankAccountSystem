using System;

namespace BankAccountSystem.Models
{
    public class BankAccount
    {
        public int AccountID { get; set; }  // Auto-incremented in DB
        public string FullName { get; set; }
        public string AccountType { get; set; }  // "Savings" or "Current"
        public decimal Balance { get; set; }  // Initial deposit
        public DateTime CreatedDate { get; set; } = DateTime.Now;  // Default now
    }
}

