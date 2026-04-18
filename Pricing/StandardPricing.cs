namespace RideSharing.Pricing
{
    public class StandardPricing : IPricingStrategy
    {
        public double CalculateFare(double distance, double baseFare)
            => baseFare + distance * 0.5;

        public string GetStrategyName() => "Standard";
    }
}
