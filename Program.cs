using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace ExpenseTracker;

class Program
{
    static void Main(string[] args)
    {
        string file = "expenses.json";
        List<Expense> expenses = new List<Expense>();

        if (File.Exists(file))
        {
            string saved = File.ReadAllText(file);
            expenses = JsonSerializer.Deserialize<List<Expense>>(saved) ?? new List<Expense>();
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1) Add expense");
            Console.WriteLine("2) List all");
            Console.WriteLine("3) Total");
            Console.WriteLine("0) Exit");
            Console.Write("Choose: ");

            string choice = Console.ReadLine();

            if (choice == "1")
            {
                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Amount: ");
                double amount = double.Parse(Console.ReadLine());

                expenses.Add(new Expense(name, amount, DateTime.Now));
                Console.WriteLine("Added.");
            }
            else if (choice == "2")
            {
                if (expenses.Count == 0)
                {
                    Console.WriteLine("No expenses yet.");
                }
                else
                {
                    for (int i = 0; i < expenses.Count; i++)
                    {
                        expenses[i].Print();
                    }
                }
            }
            else if (choice == "3")
            {
                double total = 0;
                for (int i = 0; i < expenses.Count; i++)
                {
                    total += expenses[i].Amount;
                }
                Console.WriteLine("Total: " + total);
            }
            else if (choice == "0")
            {
                string json = JsonSerializer.Serialize(expenses);
                File.WriteAllText(file, json);
                Console.WriteLine("Saved to " + file);
                break;
            }
            else
            {
                Console.WriteLine("Wrong choice.");
            }
        }
    }
}
