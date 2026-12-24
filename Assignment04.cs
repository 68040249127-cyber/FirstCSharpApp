using System;
using System.Collections.Generic;
using System.Globalization;

namespace Assignment04_StudentID
{
    class Program
    {
        static void Main(string[] args)
        {

            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Console.WriteLine("==================================");
            Console.WriteLine("      SALES SUMMARY PROGRAM");
            Console.WriteLine("==================================");

            Console.Write("Enter sales: ");
            string input = Console.ReadLine() ?? "";

            string[] parts = input.Split(',');
            List<decimal> validSales = new List<decimal>();
            int invalidCount = 0;

            foreach (string part in parts)
            {
                string trimmed = part.Trim();

                if (decimal.TryParse(trimmed, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) && amount > 0)
                {
                    validSales.Add(amount);
                }
                else
                {
                    Console.WriteLine($"Invalid data: {trimmed}");
                    invalidCount++;
                }
            }

            if (validSales.Count == 0)
            {
                Console.WriteLine("No valid sales records.");
                Console.WriteLine("==================================");
                return;
            }

            decimal total = 0;
            decimal max = validSales[0];
            decimal min = validSales[0];

            foreach (decimal sale in validSales)
            {
                total += sale;
                if (sale > max)
                {
                    max = sale;
                }
                if (sale < min)
                {
                    min = sale;
                }
            }

            decimal average = total / validSales.Count;

            decimal[] sortedSales = validSales.ToArray();
            Array.Sort(sortedSales);
            Array.Reverse(sortedSales);

            Console.WriteLine();
            Console.WriteLine("SALES SUMMARY");
            Console.WriteLine($"Valid records   : {validSales.Count}");
            Console.WriteLine($"Invalid records : {invalidCount}");
            Console.WriteLine($"Total sales     : {total:F2}");
            Console.WriteLine($"Average sales   : {average:F2}");
            Console.WriteLine($"Maximum sales   : {max:F2}");
            Console.WriteLine($"Minimum sales   : {min:F2}");

            Console.WriteLine();
            Console.WriteLine("Original sales:");
            PrintFormattedArray(validSales.ToArray());

            Console.WriteLine("Sorted sales (Descending):");
            PrintFormattedArray(sortedSales);

            // ค้นหาจำนวนเงิน
            Console.WriteLine();
            Console.Write("Enter amount to search: ");
            string searchInput = (Console.ReadLine() ?? "").Trim();

            if (decimal.TryParse(searchInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal target))
            {
                int foundCount = 0;
                foreach (decimal sale in validSales)
                {
                    if (sale == target)
                    {
                        foundCount++;
                    }
                }
                Console.WriteLine($"Found: {foundCount} record(s)");
            }
            else
            {
                Console.WriteLine("Invalid search amount.");
            }

            Console.WriteLine("==================================");
        }

        static void PrintFormattedArray(decimal[] items)
        {
            for (int i = 0; i < items.Length; i++)
            {
                Console.Write($"{items[i]:F2}");
                if (i < items.Length - 1)
                {
                    Console.Write(", ");
                }
            }
            Console.WriteLine();
        }
    }
}
