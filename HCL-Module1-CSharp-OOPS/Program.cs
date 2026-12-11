using System;
using System.Collections.Generic;
abstract class PaymentProcessor
{
    protected double Amount { get; set; }
    public PaymentProcessor(double Amount)
    {
        this.Amount = Amount;
    }
    public abstract void ProcessPayment();
    public void PrintReceipt()
    {
        Console.WriteLine("Payment Amount: " + Amount);
        Console.WriteLine("Receipt Generated Successfully");
    }
}
class CreditCardProcessor : PaymentProcessor
{
    public CreditCardProcessor(double amount) : base(amount) { }
    public override void ProcessPayment()
    {
        Console.WriteLine("Credit Card Payment");
        Console.WriteLine("Card Authorization Successful");
    }
}
class PayPalProcessor : PaymentProcessor
{
    public PayPalProcessor(double amount) : base(amount) { }
    public override void ProcessPayment()
    {
        Console.WriteLine("PayPal Payment");
        Console.WriteLine("PayPal Login Verified");
    }
}
class Program
{
    static void Main()
    {
        List<PaymentProcessor> payments = new List<PaymentProcessor>();
        payments.Add(new CreditCardProcessor(8000));
        payments.Add(new PayPalProcessor(5000));
        foreach (PaymentProcessor p in payments)
        {
            p.ProcessPayment();
            p.PrintReceipt();
        }
    }
}