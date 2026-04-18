using System;

namespace RideSharing.Observers
{
    public class DriverNotifier : IRideObserver
    {
        public void Update(int rideId, string status)
        {
            Console.WriteLine($"App Notification to Driver: Ride {rideId} is {status}");
        }
    }
}
