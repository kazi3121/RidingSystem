using System.Collections.Generic;
using System.Linq;
using RideSharing.Users;

namespace RideSharing.Management
{
    public class RideManager
    {
        private static RideManager _instance;
        private static readonly object _lock= new object();
        private List<Driver>_drivers;

        private RideManager()
        {
            _drivers= new List<Driver>();
        }

        public static RideManager GetInstance()
        {
            if (_instance== null)
            {
                lock (_lock)
                {
                    if(_instance== null) _instance= new RideManager();
                }
            }
            return _instance;
        }

        public void RegisterDriver(Driver driver)
        {
            _drivers.Add(driver);
            Console.WriteLine($"Driver {driver.Name} registered successfully with {driver.Vehicle.GetVehicleType()}");

        }

        public List<Driver> GetAllDrivers()
        {
            return _drivers;
        }

        public List<Driver> GetAvailableDrivers()
        {
            return _drivers.Where(d => d.IsAvailable).ToList();
        }   
        public List<Driver> GetAvailableDrivers(string vehicleType)
        {
            return _drivers.Where(d=>
                d.IsAvailable && d.Vehicle.GetVehicleType().Equals(vehicleType, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}
