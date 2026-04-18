1. How to run the application
    Install the .NET SDK (6.0 or later).
    Create a new Console Project: dotnet new console -n RideSharingSystem.
    Organize the files according to the namespaces provided or place all code in Program.cs.
    Run using: dotnet run.
2. Design Patterns Used
    Factory Pattern: Located in Vehicles/VehicleFactory.cs. Used to encapsulate the creation logic of different vehicle types (Bike, CNG, Car).

    Inheritance & Polymorphism: Located in Users/. The User abstract class defines the base, while Rider and Driver provide specific implementations for DisplayInfo.

    Singleton Pattern: Located in Management/RideManager.cs. Ensures only one global registry of drivers exists.

    Strategy Pattern: Located in Pricing/. Allows the system to switch between Standard, RushHour, and Midnight pricing at runtime.

    Adapter Pattern: Located in Payments/BkashPaymentAdapter.cs. Adapts the external BkashPaymentGateway (which has different method names) to the system's IPaymentProcessor interface.
    
    Observer Pattern: Located in Observers/ and Rides/Ride.cs. Notifies both the Rider (via SMS) and Driver (via App) whenever the Ride status changes.