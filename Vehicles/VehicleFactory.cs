using System;

namespace RideSharing.Vehicles
{
    public class VehicleFactory
    {
        public static IVehicle CreateVehicle(string type)
        {
            return type.ToLower() switch
            {
                "bike" => new Bike(),
                "cng" => new CNG(),
                "car" => new Car(),
                _ => throw new ArgumentException("Invalid vehicle type")
            };
        }
    }
}
