using System.Reflection.Metadata.Ecma335;

namespace RideSharing.Payments
{
    public class BkashPaymentAdapter : IPaymentProcessor
    {
        private BkashPaymentGateway _gateway = new();

        public bool Pay(string phone, double amount)
        {
            var txn = _gateway.SendMoney(phone, amount);
            return _gateway.CheckStatus(txn);
        }

        public string GetPaymentMethod()
        {
            return "bKash";
        }
    }
}
