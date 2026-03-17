using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicles
{
    public enum FuelType // customer data type with only these possible options , enum is not a class, enum is jsut a simple list of named constants
                         // implement like this: myCar.Fuel = FuelType.Diesel;
                         // FuelType is a Value Type, not a Reference Type (which is what classes are, even though kinda looks the same)
    {
        Unleaded,
        Leaded,
        Diesel
    }
    public abstract class Vehicle
    {
        public string Make { get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }
        public Engine EngineType { get; set; }
        protected Vehicle(string make, string model, Engine engineType)
        {
            Make = make;
            Model = model;
            EngineType = engineType;
        }

        public void StartEngine()
        {
            EngineType.Start(); // its EngineType because Engine is a blueprint, you cant tell a blueprint to start, EngineType is the Property (the actual Engine sitting under the hood of this specific vehicle) 
        }

        public void Drive()
        {
            if (EngineType.Running)
            {

                Accelerate();
            }
            else
            { 
                Console.WriteLine($"{Make} {Model} is not running.");
            }
        }
        protected abstract void Accelerate();
        
    }

    public class Car : Vehicle

    {
        public Car(string make, string model)
            : base(make, model, new CarEngine()) { }

        protected override void Accelerate()
        {
            string message = $"{Make} {Model} speed: ";
            // Using your property names: EngineType.Fuel and EngineType.Horsepower
            double fuelMod = EngineType.Fuel switch
            {
                FuelType.Unleaded => 1.5D,
                FuelType.Leaded => 1.2D,
                FuelType.Diesel => 1.8D,
                _ => throw new InvalidOperationException($"Unexpected value: {EngineType.Fuel}")
            };

            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine($"{message}{((EngineType.Horsepower * fuelMod) * Math.Exp(Math.Sqrt(i)) / 2):F2}mph");
            }
        }

    }

    public class Motorcycle : Vehicle
    {

        public bool HasSidecar { get; set; }
        public Motorcycle(string make, string model, bool hasSidecar)
            : base(make, model, new MotorcycleEngine()) 
        {
            HasSidecar = hasSidecar;
        }
        protected override void Accelerate()
        {
            string message = $"{Make} {Model} speed: ";
            double fuelMod = EngineType.Fuel switch
            {
                FuelType.Unleaded => 1.5D,
                FuelType.Leaded => 1.2D,
                FuelType.Diesel => 1.8D,
                _ => throw new InvalidOperationException($"Unexpected value: {EngineType.Fuel}")
            };

            for (int i = 0; i < 10; i++)
            {
                // Note the sidecar math at the end!
                Console.WriteLine($"{message}{((EngineType.Horsepower * fuelMod) * Math.Exp(Math.Sqrt(i)) / 2) * (HasSidecar ? 0.8 : 1.0):F2}mph");
            }
        }
    }
    
    public abstract class Engine
    {
        public bool Running { get; set; }
        public int Horsepower { get; set; }
        public FuelType Fuel {  get; set; }
        protected Engine(int horsepower, FuelType fuel)
        {
            Horsepower = horsepower;
            Fuel = fuel;
        }
        public void Start()
        {
            this.Running = true;
        }
    }

    public class CarEngine : Engine
    {
        public CarEngine() : base(200, FuelType.Diesel)
        {
            // Logic for a Car Engine
        }
    }

    public class MotorcycleEngine : Engine
    {
        public MotorcycleEngine() : base(80, FuelType.Unleaded) // : means before you run this code, go run this other thing first
                                                                // i.e trying to build a MotorcycleEngine, but I have a prerequisite I need to finish before I can start.
                                                                // base refers to the Parent class (ENgine), because ENgine is abstract and has a constructor that requires
                                                                //two pieces of info (horsepower + fuel), the MotorcycleEngine can't exist until those two requirements are met
                                                                // we are hard cording the values in this constructor rather than them being provided by the user 
        {
            // Logic for a Motorcycle Engine
        }
    }

}
