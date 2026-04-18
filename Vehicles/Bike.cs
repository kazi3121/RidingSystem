namespace RideSharing.Vehicles
{
    public class Bike : IVehicle
    {
        public string GetVehicleType()
        {
            return "Bike";
        }

        public double GetBaseFare()
        {
            return 2.0;
        }
    }
}
