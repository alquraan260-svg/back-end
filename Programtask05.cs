using System;
using System.Linq;

public abstract class Payment
{
    protected decimal Amount { get; private set; }
    protected string Currency { get; private set; } = "JOD";

    protected abstract void ProcessPayment();

    public void Pay(decimal amount)
    {
        Pay(amount, "JOD"); 
    }

    public void Pay(decimal amount, string currency)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Invalid amount!");
            return;
        }


        if (currency == null || currency == "")
        {
            Console.WriteLine("Currency is required!");
            return;
        }

        Amount = amount;
        Currency = currency.ToUpper();
        ProcessPayment();
    }
}

public class Cash : Payment
{
    protected override void ProcessPayment()
    {
        Console.WriteLine($"Cash payment of {Amount} {Currency} received.");
    }
}

public class CreditCard : Payment
{
    readonly string _cvv;

    public CreditCard(string cvv)
    {
        int result;

        if (cvv == null || cvv.Length != 3 || !int.TryParse(cvv, out result))
        {
            Console.WriteLine("Invalid CVV.");
        }
        else
        {
            _cvv = cvv;
        }
    }

    protected override void ProcessPayment()
    {
        Console.WriteLine($"Credit card payment of {Amount} {Currency} processed (CVV: ***).");
    }
}

public class task05
{
    public static void Main()
    {
        Payment[] payments = { new Cash(), new CreditCard("123") };

        foreach (Payment p in payments)
        {
            p.Pay(50);
            p.Pay(100, "usd");
        }
    }
}