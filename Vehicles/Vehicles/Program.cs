using Vehicles;

// 1. Create a "Garage" (A List of the abstract type Vehicle)
List<Vehicle> garage = new List<Vehicle>();

// 2. Add different vehicles to the garage
garage.Add(new Car("Ford", "Mustang")); // Diesel 200hp (from your CarEngine)
garage.Add(new Motorcycle("Ducati", "Monster", false)); // Unleaded 80hp
garage.Add(new Motorcycle("Ural", "Sidecar Edition", true)); // 80hp + Sidecar penalty

Console.WriteLine("--- STARTING THE RACE ---");

foreach (Vehicle v in garage)
{
    Console.WriteLine($"\nPre-start check for {v.Make}:");

    // This will hit the "Else" block because we haven't started the engine yet
    v.Drive();

    Console.WriteLine("Starting engine...");
    v.StartEngine();

    // Now it will hit the "If" block and run that complex Acceleration math!
    v.Drive();

    Console.WriteLine("----------------------------------");
}