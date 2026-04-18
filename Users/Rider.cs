using System;

namespace RideSharing.Users
{
    public class Rider : User
    {
        public double WalletBallance { get; set; }

        public Rider(int id, string name, string phone, double wallet)
            : base(id, name, phone)
        {
            WalletBallance = wallet;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Rider ID: {Id}, Name: {Name}, Phone: {Phone}, Wallet: {WalletBallance}");
        }

        public override string GetRole()
        {
            return "Rider";
        }

        public void AddBallance(double amount)
        {
            if(amount>0)
            {
                WalletBallance+=amount;
                Console.WriteLine($"Added ${amount:F2} to wallet. New balance: ${WalletBallance:F2}");
            }
            else Console.WriteLine($"{amount} is a invalid amount to deposit");
        }

        public bool DeductBallance(double amount)
        {
            if(WalletBallance>= amount)
            {
                WalletBallance-=amount;
                return true;
            }
            return false;
        }
    }
}
