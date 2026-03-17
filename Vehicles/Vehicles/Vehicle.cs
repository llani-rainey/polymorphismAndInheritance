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

        protected Vehicle(string make, string model, int speed)
        {
            Make = make;
            Model = model;
            Speed = speed;
        }

    }

    public class Car : Vehicle

    {
        public Car(string make, string model, int speed)
            : base(make, model, speed) { }

    }

    public class Motorcycle : Vehicle
    {

        public bool HasSidecar { get; set; }
        public Motorcycle(string make, string model, int speed, bool hasSidecar)
            : base(make, model, speed) 
        {
            hasSidecar = hasSidecar;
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
