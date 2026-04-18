namespace RideSharing.Vehicles
{
    public class Car : IVehicle
    {
        public string GetVehicleType()
        {
            return "Car";
        }

        public double GetBaseFare()
        {
            return 5.0;
        }
    }
}
