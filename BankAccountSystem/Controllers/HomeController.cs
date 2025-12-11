using BankAccountSystem.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using System;
using System.Diagnostics;

namespace BankAccountSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        // MySQL connection string
        private readonly string connectionString = "Server=localhost;Database=BankSystem;Uid=root;Pwd=;";

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Total accounts
                    string totalSql = "SELECT COUNT(*) FROM BankAccounts";
                    MySqlCommand totalCmd = new MySqlCommand(totalSql, conn);
                    ViewBag.TotalAccounts = Convert.ToInt32(totalCmd.ExecuteScalar());

                    // Total balance
                    string balanceSql = "SELECT SUM(Balance) FROM BankAccounts";
                    MySqlCommand balanceCmd = new MySqlCommand(balanceSql, conn);
                    ViewBag.TotalBalance = Convert.ToDecimal(balanceCmd.ExecuteScalar());

                    // Number of Savings accounts
                    string savingsSql = "SELECT COUNT(*) FROM BankAccounts WHERE AccountType='Savings'";
                    MySqlCommand savingsCmd = new MySqlCommand(savingsSql, conn);
                    ViewBag.SavingsCount = Convert.ToInt32(savingsCmd.ExecuteScalar());

                    // Number of Current accounts
                    string currentSql = "SELECT COUNT(*) FROM BankAccounts WHERE AccountType='Current'";
                    MySqlCommand currentCmd = new MySqlCommand(currentSql, conn);
                    ViewBag.CurrentCount = Convert.ToInt32(currentCmd.ExecuteScalar());
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error loading dashboard: " + ex.Message;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
