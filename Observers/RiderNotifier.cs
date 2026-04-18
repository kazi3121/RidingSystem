using System;

namespace RideSharing.Observers
{
    public class RiderNotifier : IRideObserver
    {
        public void Update(int rideId, string status)
        {
            Console.WriteLine($"SMS to Rider: Ride {rideId} is {status}");
        }
    }
}
