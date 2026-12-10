using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Loan : IComparable<Loan>
{
    public string Title { get; set; }
    public string Member { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate => LoanDate.AddDays(14);

    public Loan(string title, string member, DateTime loanDate)
    {
        Title = title;
        Member = member;
        LoanDate = loanDate;
    }
    public int CompareTo(Loan? other) => other == null ? 1 : DueDate.CompareTo(other.DueDate);
}

class Program
{
    static void Main()
    {
        Console.Write("Member name: ");
        string member = (Console.ReadLine() ?? "").Trim();

        Console.Write("Book title: ");
        string title = (Console.ReadLine() ?? "").Trim();

        string code;
        do
        {
            Console.Write("Book code (e.g. LIB-2026-0042): ");
            code = (Console.ReadLine() ?? "").Trim();
        } while (!code.StartsWith("LIB-") || code.Split('-').Length != 3);

        Loan loan = new Loan(title, member, DateTime.Today);

        DateTime returnDate;
        Console.Write("Return date (dd.MM.yyyy): ");
        while (!DateTime.TryParseExact((Console.ReadLine() ?? "").Trim(), "dd.MM.yyyy",
                   CultureInfo.InvariantCulture, DateTimeStyles.None, out returnDate))
        {
            Console.Write("Invalid format! Try again (dd.MM.yyyy): ");
        }

        int lateDays = Math.Max(0, (returnDate - loan.DueDate).Days);
        int lateFee = lateDays * 5;

        StringBuilder sb = new StringBuilder();
        sb.AppendLine("\n====== LIBRARY RECEIPT ======");
        sb.AppendLine($"Member    : {loan.Member}");
        sb.AppendLine($"Book      : {loan.Title} ({code})");
        sb.AppendLine($"Loan date : {loan.LoanDate:dd.MM.yyyy}");
        sb.AppendLine($"Due date  : {loan.DueDate:dd.MM.yyyy}");
        sb.AppendLine($"Returned  : {returnDate:dd.MM.yyyy}");
        sb.AppendLine($"Late days : {lateDays}");
        sb.AppendLine($"Late fee  : {lateFee} TL");
        sb.AppendLine("=============================");
        Console.WriteLine(sb);
        var loans = new List<Loan>
        {
            loan,
            new Loan("Clean Code", "Ege Bülbül", DateTime.Today.AddDays(-10)),
            new Loan("Design Patterns", "Kemal Öztürk", DateTime.Today.AddDays(-3))
        };
        loans.Sort();

        Console.WriteLine("Loans sorted by due date:");
        foreach (var l in loans)
            Console.WriteLine($"{l.DueDate:dd.MM.yyyy} | {l.Title} - {l.Member}");
    }
}