using System;

interface IPayable
{
    decimal Amount { get; }
    void Pay();
}

abstract class Payment : IPayable, IComparable<Payment>
{
    public decimal Amount { get; }

    public static decimal TotalPaid = 0;

    public Payment(decimal amount)
    {
        Amount = amount;
    }

    public abstract void Pay();

    public int CompareTo(Payment other)
    {
        return Amount.CompareTo(other.Amount);
    }
}

class CreditCard : Payment
{
    public CreditCard(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine("Credit Card Payment: " + Amount);
        TotalPaid += Amount;
    }
}

class Cash : Payment
{
    public Cash(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine("Cash Payment: " + Amount);
        TotalPaid += Amount;
    }
}

class MobileWallet : Payment
{
    public MobileWallet(decimal amount) : base(amount)
    {
    }

    public override void Pay()
    {
        Console.WriteLine("Mobile Wallet Payment: " + Amount);
        TotalPaid += Amount;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Payment[] payments =
        {
            new CreditCard(500),
            new Cash(200),
            new MobileWallet(100)
        };

        Array.Sort(payments);

        foreach (Payment payment in payments)
        {
            payment.Pay();
        }

        Console.WriteLine("--------------------");
        Console.WriteLine("Total Paid: " + Payment.TotalPaid);
    }
}