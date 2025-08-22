using System;
using System.Collections.Generic;

// ====== BANK (Q1) ======
// Interfaces nhỏ gọn (ISP), phụ thuộc vào abstraction (DIP)
public interface IAccount
{
    decimal Balance { get; }
    void Deposit(decimal amount);
    void Transfer(decimal amount);
    string Describe();
}

public abstract class Account : IAccount   // Kế thừa (LSP/OCP)
{
    public decimal Balance { get; protected set; }
    public virtual void Deposit(decimal amount) => Balance += amount;
    public virtual void Transfer(decimal amount)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be positive.");
        if (amount > Balance) throw new InvalidOperationException("Insufficient funds.");
        Balance -= amount;
    }
    public abstract string Describe();
}

public sealed class NormalAccount : Account
{
    public override string Describe() => "Normal Account (VND)";
}

public interface IExchangeRateProvider
{
    decimal GetRate(string from, string to);
}

public sealed class FixedExchangeRateProvider : IExchangeRateProvider
{
    private readonly Dictionary<(string from, string to), decimal> _rates = new()
    {
        { ("USD","VND"), 25_000m }
    };
    public decimal GetRate(string from, string to) =>
        _rates.TryGetValue((from, to), out var r) ? r :
        throw new NotSupportedException($"No rate for {from}->{to}");
}

public sealed class ExchangeAccount : Account
{
    private readonly IExchangeRateProvider _rates;
    private readonly string _from, _to;
    public ExchangeAccount(IExchangeRateProvider rates, string from = "USD", string to = "VND")
    { _rates = rates; _from = from; _to = to; }

    public override void Deposit(decimal amount)
    {
        var rate = _rates.GetRate(_from, _to);
        Balance += amount * rate; // Lưu số dư theo VND
    }
    public override string Describe() => $"Exchange Account ({_from}->{_to})";
}

// In thông điệp ra màn hình tách riêng (SRP)
static class ConsolePrinter
{
    public static void PrintBalance(IAccount acc) =>
        Console.WriteLine($"[{acc.Describe()}] Your balance: {acc.Balance:N0} đ");

    public static void PrintTransfer(IAccount acc, decimal amount) =>
        Console.WriteLine($"[{acc.Describe()}] You transferred {amount:N0} đ, Your balance: {acc.Balance:N0} đ");
}

// ====== MUSIC (Q2) ======
public abstract class Instrument
{
    public string Name { get; }
    public int Year { get; }
    protected Instrument(string name, int year) { Name = name; Year = year; }
    public abstract string Play();
    public virtual string Info() => $"{Name} (Year {Year})";
}

public sealed class Guitar : Instrument
{
    public int Strings { get; }
    public Guitar(string name, int year, int strings) : base(name, year) { Strings = strings; }
    public override string Play() => "Strum strum 🎸";
    public override string Info() => base.Info() + $", Guitar - {Strings} strings";
}

public sealed class Piano : Instrument
{
    public int Keys { get; }
    public Piano(string name, int year, int keys = 88) : base(name, year) { Keys = keys; }
    public override string Play() => "Plink plonk 🎹";
    public override string Info() => base.Info() + $", Piano - {Keys} keys";
}

class Program
{
    static void Main()
    {
        RunBankDemo();   // Q1
        RunMusicDemo();  // Q2
        Console.WriteLine("\nDone. Press any key to exit.");
        Console.ReadKey();
    }

    // ---- Q1: Nhập tiền, xem số dư, chuyển khoản ----
    static void RunBankDemo()
    {
        Console.WriteLine("=== Question 1: Bank Accounts ===");
        Console.WriteLine("Chọn loại tài khoản: 1) Normal  2) Exchange (USD->VND)");
        Console.Write("Lựa chọn: ");
        var choice = Console.ReadLine();

        IAccount account = choice == "2"
            ? new ExchangeAccount(new FixedExchangeRateProvider())
            : new NormalAccount();

        Console.Write("Nhập số tiền nạp (ví dụ 1000): ");
        if (!decimal.TryParse(Console.ReadLine(), out var amount) || amount <= 0)
        { Console.WriteLine("Số tiền không hợp lệ."); return; }

        account.Deposit(amount);
        ConsolePrinter.PrintBalance(account);

        // Theo đề: chuyển 1.000.000 đ
        var transferAmount = 1_000_000m;
        if (account.Balance >= transferAmount)
        {
            account.Transfer(transferAmount);
            ConsolePrinter.PrintTransfer(account, transferAmount);
        }
        else
        {
            Console.WriteLine("Không đủ số dư để chuyển 1.000.000 đ.");
        }
    }

    // ---- Q2: Tạo list 5 nhạc cụ và in ra ----
    static void RunMusicDemo()
    {
        Console.WriteLine("\n=== Question 2: Music Store Instruments ===");
        var instruments = new List<Instrument>
        {
            new Guitar("Fender Stratocaster", 2018, 6),
            new Piano("Yamaha U1", 2010, 88),
            new Guitar("Ibanez RG", 2021, 7),
            new Piano("Kawai K-300", 2017, 88),
            new Guitar("Taylor 814ce", 2019, 6)
        };

        Console.WriteLine("Thông tin 5 nhạc cụ:");
        foreach (var i in instruments)
            Console.WriteLine($"{i.Info()} | Play: {i.Play()}");
    }
}
