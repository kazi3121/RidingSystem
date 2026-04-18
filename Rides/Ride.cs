using System.Collections.Generic;
using RideSharing.Users;
using RideSharing.Pricing;
using RideSharing.Observers;

namespace RideSharing.Rides
{
    public class Ride
    {
        private List<IRideObserver> observers = new();
        private IPricingStrategy pricingStrategy;

        public int Id { get; }
        public Rider Rider { get; }
        public Driver Driver { get; }
        public double Distance { get; }
        public RideStatus Status { get; private set; }
        public bool IsPaid { get; private set; } = false;

        public Ride(int id, Rider rider, Driver driver, double distance)
        {
            Id = id;
            Rider = rider;
            Driver = driver;
            Distance = distance;
            Status = RideStatus.Requested;
        }

        public void AddObserver(IRideObserver observer) => observers.Add(observer);

        public void SetPricingStrategy(IPricingStrategy strategy) => pricingStrategy = strategy;

        public double CalculateFare()
            => pricingStrategy.CalculateFare(Distance, Driver.Vehicle.GetBaseFare());

        public void UpdateStatus(RideStatus newStatus)
        {
            if ((int)newStatus != (int)Status + 1)
            {
                Console.WriteLine("Invalid status transition!");
                return;
            }

            Status = newStatus;

            foreach (var obs in observers)
                obs.Update(Id, Status.ToString());
        }

        public bool MarkAsPaid()
        {
            if (IsPaid)
            {
                Console.WriteLine("❌ Ride already paid.");
                return false;
            }

            IsPaid = true;
            return true;
        }

    }
}
