namespace RideSharing.Vehicles
{
    public class CNG : IVehicle
    {
        public string GetVehicleType()
        {
            return "CNG";
        }

        public double GetBaseFare()
        {
            return 3.0;
        }
    }
}
