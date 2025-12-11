using Microsoft.AspNetCore.Mvc;
using BankAccountSystem.Models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace BankAccountSystem.Controllers
{
    public class BankController : Controller
    {
        // MySQL connection string
        private readonly string connectionString = "Server=localhost;Database=BankSystem;Uid=root;Pwd=;";

        // GET: /Bank/CreateAccount
        [HttpGet]
        public IActionResult CreateAccount()
        {
            return View();
        }

        // POST: /Bank/CreateAccount
        [HttpPost]
        public IActionResult CreateAccount(string fullName, string accountType, decimal deposit)
        {
            // Server-side validation
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ViewBag.Error = "Full Name is required.";
                return View();
            }

            if (accountType != "Savings" && accountType != "Current")
            {
                ViewBag.Error = "Invalid account type selected.";
                return View();
            }

            if (deposit < 0)
            {
                ViewBag.Error = "Deposit cannot be negative.";
                return View();
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string sql = "INSERT INTO BankAccounts (FullName, AccountType, Balance) VALUES (@FullName, @AccountType, @Balance)";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@AccountType", accountType);
                    cmd.Parameters.AddWithValue("@Balance", deposit);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                // Pass the name to the Success view via ViewBag
                ViewBag.Name = fullName;
                return View("Success");  // Directly return Success view
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }

        // GET: /Bank/Success
        [HttpGet]
        public IActionResult Success()
        {
            return View();
        }

        // GET: /Bank/ViewAccounts
        [HttpGet]
        public IActionResult ViewAccounts()
        {
            var accounts = new List<BankAccount>();

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string sql = "SELECT AccountID, FullName, AccountType, Balance, CreatedDate FROM BankAccounts";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            accounts.Add(new BankAccount
                            {
                                AccountID = Convert.ToInt32(reader["AccountID"]),
                                FullName = reader["FullName"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                Balance = Convert.ToDecimal(reader["Balance"]),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
            }

            return View(accounts);
        }

        // GET: /Bank/Transaction/{id}
        [HttpGet]
        public IActionResult Transaction(int id)
        {
            BankAccount account = null;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    string sql = "SELECT * FROM BankAccounts WHERE AccountID=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            account = new BankAccount
                            {
                                AccountID = Convert.ToInt32(reader["AccountID"]),
                                FullName = reader["FullName"].ToString(),
                                AccountType = reader["AccountType"].ToString(),
                                Balance = Convert.ToDecimal(reader["Balance"]),
                                CreatedDate = Convert.ToDateTime(reader["CreatedDate"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
            }

            if (account == null)
            {
                return RedirectToAction("ViewAccounts");
            }

            return View(account);
        }

        // POST: /Bank/Transaction/{id}
        [HttpPost]
        public IActionResult Transaction(int id, decimal amount, string type)
        {
            string error = null;

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Get current balance
                    string selectSql = "SELECT Balance FROM BankAccounts WHERE AccountID=@id";
                    MySqlCommand selectCmd = new MySqlCommand(selectSql, conn);
                    selectCmd.Parameters.AddWithValue("@id", id);
                    decimal currentBalance = Convert.ToDecimal(selectCmd.ExecuteScalar());

                    // Calculate new balance
                    decimal newBalance = currentBalance;

                    if (type == "Deposit")
                    {
                        if (amount <= 0) throw new Exception("Deposit must be positive.");
                        newBalance += amount;
                    }
                    else if (type == "Withdraw")
                    {
                        if (amount <= 0) throw new Exception("Withdrawal must be positive.");
                        if (amount > currentBalance) throw new Exception("Insufficient funds.");
                        newBalance -= amount;
                    }

                    // Update balance
                    string updateSql = "UPDATE BankAccounts SET Balance=@balance WHERE AccountID=@id";
                    MySqlCommand updateCmd = new MySqlCommand(updateSql, conn);
                    updateCmd.Parameters.AddWithValue("@balance", newBalance);
                    updateCmd.Parameters.AddWithValue("@id", id);
                    updateCmd.ExecuteNonQuery();

                    ViewBag.Message = $"{type} successful! New balance: R {newBalance:F2}";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = error ?? ex.Message;
            }

            // Return updated account info
            return Transaction(id);
        }
    }
}
