using System;

namespace RideSharing.Payments
{
    public class CreditCardProcessor : IPaymentProcessor
    {
        public bool Pay(string card, double amount)
        {
            Console.WriteLine($"Credit Card charged ${amount}");
            return true;
        }

        public string GetPaymentMethod()
        {
            return "Credit Card";
        }
    }
}
