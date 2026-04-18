namespace RideSharing.Pricing
{
    public class RushHourPricing : IPricingStrategy
    {
        public double CalculateFare(double distance, double baseFare)
            => baseFare + distance * 1.0;

        public string GetStrategyName() => "Rush Hour";
    }
}
