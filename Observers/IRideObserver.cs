namespace RideSharing.Observers
{
    public interface IRideObserver
    {
        void Update(int rideId, string status);
    }
}
