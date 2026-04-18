using System;
using System.Collections.Generic;
using System.Linq;
using RideSharing.Users;
using RideSharing.Vehicles;
using RideSharing.Management;
using RideSharing.Rides;
using RideSharing.Pricing;
using RideSharing.Payments;
using RideSharing.Observers;

class Program
{
    static List<Rider> riders = new();
    static List<Ride> rides = new();

    static int riderCounter = 1;
    static int driverCounter = 1;
    static int rideCounter = 1;

    static void Main()
    {
      Console.WriteLine("\n╔════════════════════════════════════════════╗");
        Console.WriteLine("║   Welcome to Ride Sharing System           ║");
        Console.WriteLine("╚════════════════════════════════════════════╝\n");
        var manager = RideManager.GetInstance();

        while (true)
        {
            ShowMenu();

            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input!");
                continue;
            }

            switch (choice)
            {
                case 1: RegisterDriver(manager); break;
                case 2: ViewDrivers(manager); break;
                case 3: RegisterRider(); break;
                case 4: ViewRiders(); break;
                case 5:GetAvailableDrivers(); break;
                case 6: CreateRide(manager); break;
                case 7: UpdateRideStatus(); break;
                case 8: ProcessPayment(); break;
                case 9: ViewRideDetails(); break;
                case 10: DemonstratePricing(); break;
                case 0: return;
                default: Console.WriteLine("Invalid choice!"); break;
            }
        }
    }

    static void ShowMenu()
    {
            Console.WriteLine("╔════════════════════════════════════════════╗");
            Console.WriteLine("║              MAIN MENU                     ║");
            Console.WriteLine("╠════════════════════════════════════════════╣");
            Console.WriteLine("║ 1. Register Driver                         ║");
            Console.WriteLine("║ 2. View All Drivers                        ║");
            Console.WriteLine("║ 3. Register Rider                          ║");
            Console.WriteLine("║ 4. View All Riders                         ║");
            Console.WriteLine("║ 5. View Available Drivers                  ║");
            Console.WriteLine("║ 6. Create New Ride                         ║");
            Console.WriteLine("║ 7. Update Ride Status                      ║");
            Console.WriteLine("║ 8. Process Payment                         ║");
            Console.WriteLine("║ 9. View Ride Details                       ║");
            Console.WriteLine("║ 10. Demonstrate Pricing Strategies         ║");
            Console.WriteLine("║ 0. Exit                                    ║");
            Console.WriteLine("╚════════════════════════════════════════════╝");
            Console.Write("\nEnter your choice: ");
    }
 
    // ================= DRIVER =================
    static void RegisterDriver(RideManager manager)
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Phone: ");
        string phone = Console.ReadLine();

        if (manager.GetAllDrivers().Any(d => d.Phone == phone))
        {
            Console.WriteLine("Driver with this phone already exists!");
            return;
        }

        Console.Write("Vehicle (Bike/CNG/Car): ");
        string type = Console.ReadLine();

        try
        {
            var vehicle = VehicleFactory.CreateVehicle(type);
            var driver = new Driver(driverCounter++, name, phone, vehicle);
            manager.RegisterDriver(driver);
            Console.WriteLine("Driver Registered Successfully!");
        }
        catch
        {
            Console.WriteLine("Invalid vehicle type!");
        }
    }

    // ================= RIDER =================
    static void RegisterRider()
    {
        Console.Write("Name: ");
        string name = Console.ReadLine();

        Console.Write("Phone: ");
        string phone = Console.ReadLine();

        if (riders.Any(r => r.Phone == phone))
        {
            Console.WriteLine("Rider with this phone already exists!");
            return;
        }

        Console.Write("Wallet: ");
        if (!double.TryParse(Console.ReadLine(), out double wallet) || wallet < 0)
        {
            Console.WriteLine("Invalid wallet amount!");
            return;
        }

        riders.Add(new Rider(riderCounter++, name, phone, wallet));
        Console.WriteLine("Rider Registered Successfully!");
    }

    static void ViewDrivers(RideManager manager)
    {
        if (!manager.GetAllDrivers().Any())
        {
            Console.WriteLine("No drivers registered.");
            return;
        }

        foreach (var d in manager.GetAllDrivers())
            d.DisplayInfo();
    }

    static void ViewRiders()
    {
        if (!riders.Any())
        {
            Console.WriteLine("No riders registered.");
            return;
        }

        foreach (var r in riders)
            r.DisplayInfo();
    }

    static void GetAvailableDrivers()
    {
        var manager = RideManager.GetInstance();

        Console.WriteLine("\n1. View All Available Drivers");
        Console.WriteLine("2. Filter by Vehicle Type");
        Console.Write("Choose option: ");

        string choice = Console.ReadLine();

        List<Driver> availableDrivers;

        if (choice == "2")
        {
            Console.Write("Enter Vehicle Type (Bike/CNG/Car): ");
            string type = Console.ReadLine();

            availableDrivers = manager.GetAvailableDrivers(type);
        }
        else
        {
            availableDrivers = manager.GetAvailableDrivers();
        }

        if (availableDrivers.Count == 0)
        {
            Console.WriteLine("No available drivers found.");
            return;
        }

        Console.WriteLine("\nAvailable Drivers:");
        foreach (var driver in availableDrivers)
        {
            driver.DisplayInfo();
            Console.WriteLine("----------------------");
        }
    }


    // ================= CREATE RIDE =================
    static void CreateRide(RideManager manager)
    {
        if (!riders.Any())
        {
            Console.WriteLine("No riders available.");
            return;
        }

        if (!manager.GetAllDrivers().Any())
        {
            Console.WriteLine("No drivers available.");
            return;
        }

        Console.Write("Rider ID: ");
        if (!int.TryParse(Console.ReadLine(), out int rId))
        {
            Console.WriteLine("Invalid Rider ID!");
            return;
        }

        var rider = riders.FirstOrDefault(r => r.Id == rId);
        if (rider == null)
        {
            Console.WriteLine("Rider not found!");
            return;
        }

        Console.Write("Vehicle Type: ");
        string type = Console.ReadLine();

        var driver = manager.GetAvailableDrivers(type).FirstOrDefault();
        if (driver == null)
        {
            Console.WriteLine("No available drivers for this vehicle!");
            return;
        }

        Console.Write("Distance (km): ");
        if (!double.TryParse(Console.ReadLine(), out double distance) || distance <= 0)
        {
            Console.WriteLine("Invalid distance!");
            return;
        }

        var ride = new Ride(rideCounter++, rider, driver, distance);
        ride.AddObserver(new RiderNotifier());
        ride.AddObserver(new DriverNotifier());

        if (!SelectPricingStrategy(ride))
        {
            Console.WriteLine("Pricing strategy not selected!");
            return;
        }

        driver.IsAvailable = false;
        rides.Add(ride);

        Console.WriteLine("Ride Created Successfully!");
    }

    static bool SelectPricingStrategy(Ride ride)
    {
        Console.WriteLine("1.Standard  2.Rush  3.Midnight");
        if (!int.TryParse(Console.ReadLine(), out int choice))
            return false;

        switch (choice)
        {
            case 1: ride.SetPricingStrategy(new StandardPricing()); return true;
            case 2: ride.SetPricingStrategy(new RushHourPricing()); return true;
            case 3: ride.SetPricingStrategy(new MidnightPricing()); return true;
            default: return false;
        }
    }

    // ================= UPDATE STATUS =================
    static void UpdateRideStatus()
    {
        if (!rides.Any())
        {
            Console.WriteLine("No rides available.");
            return;
        }

        Console.Write("Ride ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Ride ID!");
            return;
        }

        var ride = rides.FirstOrDefault(r => r.Id == id);
        if (ride == null)
        {
            Console.WriteLine("Ride not found!");
            return;
        }

        Console.WriteLine("1.Accepted  2.InProgress  3.Completed");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("Invalid input!");
            return;
        }

        switch (choice)
        {
            case 1: ride.UpdateStatus(RideStatus.Accepted); break;
            case 2: ride.UpdateStatus(RideStatus.InProgress); break;
            case 3:
                ride.UpdateStatus(RideStatus.Completed);
                ride.Driver.IsAvailable = true;
                break;
            default:
                Console.WriteLine("Invalid status choice!");
                break;
        }
    }

    // ================= PAYMENT =================
    static void ProcessPayment()
    {
        if (rides.Count == 0)
        {
            Console.WriteLine("No rides available.");
            return;
        }

        Console.Write("Enter Ride ID: ");
        if (!int.TryParse(Console.ReadLine(), out int rideId))
        {
            Console.WriteLine("Invalid Ride ID!");
            return;
        }

        var ride = rides.FirstOrDefault(r => r.Id == rideId);

        if (ride == null)
        {
            Console.WriteLine("Ride not found!");
            return;
        }

        if (ride.IsPaid)
        {
            Console.WriteLine("You have already paid for this ride!");
            return;
        }

        if (ride.Status != RideStatus.Completed)
        {
            Console.WriteLine("Ride must be completed before payment.");
            return;
        }

        double fare = ride.CalculateFare();
        Rider rider = ride.Rider;

        Console.WriteLine($"Total Fare: ${fare}");
        Console.WriteLine($"Wallet Balance: ${rider.WalletBallance}");


        while (rider.WalletBallance < fare)
        {
            Console.WriteLine("Insufficient balance!");
            Console.Write("Enter amount to top-up: ");

            if (!double.TryParse(Console.ReadLine(), out double amount) || amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                continue;
            }

            rider.AddBallance(amount);
            Console.WriteLine($"New Wallet Balance: ${rider.WalletBallance}");
        }

        Console.WriteLine("Choose Payment Method:");
        Console.WriteLine("1. bKash");
        Console.WriteLine("2. Credit Card");
        Console.Write("Choice: ");
        string choice = Console.ReadLine();

        IPaymentProcessor processor = choice switch
        {
            "1" => new BkashPaymentAdapter(),   // Adapter Pattern
            "2" => new CreditCardProcessor(),
            _ => null
        };

        if (processor == null)
        {
            Console.WriteLine("Invalid payment method!");
            return;
        }

        string paymentInfo;

        if (choice == "1") // bKash
        {
            Console.Write("Enter bKash Phone Number: ");
            paymentInfo = Console.ReadLine();
        }
        else // Credit Card
        {
            Console.Write("Enter Card Number: ");
            paymentInfo = Console.ReadLine();
        }

        bool done = processor.Pay(paymentInfo, fare);



        if (!done)
        {
            Console.WriteLine("Payment failed!");
            return;
        }

        // ✅ Deduct wallet AFTER successful payment
        rider.DeductBallance(fare);

        // ✅ Mark ride as paid
        ride.MarkAsPaid();

        Console.WriteLine($"Payment successful via {processor.GetPaymentMethod()}");
        Console.WriteLine($"Remaining Wallet Balance: ${rider.WalletBallance}");
    }



    // ================= VIEW RIDES =================
    static void ViewRideDetails()
    {
        if (!rides.Any())
        {
            Console.WriteLine("No rides found.");
            return;
        }

        foreach (var ride in rides)
        {
            Console.WriteLine($"\nRide ID: {ride.Id}");
            Console.WriteLine($"Rider: {ride.Rider.Name}");
            Console.WriteLine($"Driver: {ride.Driver.Name}");
            Console.WriteLine($"Distance: {ride.Distance}");
            Console.WriteLine($"Status: {ride.Status}");
            Console.WriteLine($"Paid: {ride.IsPaid}");
        }
    }

    static void DemonstratePricing()
    {
        //taking random values for easy demonstration
        double distance = 10, baseFare = 5;

        Console.WriteLine($"Standard: {new StandardPricing().CalculateFare(distance, baseFare)}");
        Console.WriteLine($"Rush: {new RushHourPricing().CalculateFare(distance, baseFare)}");
        Console.WriteLine($"Midnight: {new MidnightPricing().CalculateFare(distance, baseFare)}");
    }
}
