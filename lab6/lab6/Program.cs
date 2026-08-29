using lab6;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab6
{
        public class WashingMachine
        {
            // Encapsulated attributes
            public string Brand { get; set; }
            public string Capacity { get; set; }
            public bool PowerStatus;
            public int WaterLevel;
            public int WashTime;

            // Parameterized constructor
            public WashingMachine(string brand, string capacity)
            {
                Brand = brand;
                Capacity = capacity;
                PowerStatus = false;
                WaterLevel = 0;
                WashTime = 0;
            }

            public void Power()
            {
                PowerStatus = !PowerStatus;
                Console.WriteLine(PowerStatus ? "Machine is ON" : "Machine is OFF");
            }

            public void SetWaterLevel()
            {
                if (WaterLevel < 8)
                {
                    WaterLevel++;
                    Display();
                }
                else { Console.WriteLine("Max water level reached."); }
            }

            public virtual void Display()
            {
                Console.WriteLine($"Brand: {Brand}, Capacity: {Capacity}, Power: {PowerStatus}, Water: {WaterLevel}");
            }
        }
    }
namespace my_work
{
    public class ManualWashingMachine : WashingMachine
    {
        public int MotorPower;

        // Constructor Chaining: 'base' calls the WashingMachine constructor
        public ManualWashingMachine(string brand, string capacity, int motor)
            : base(brand, capacity)
        {
            MotorPower = motor;
        }

        public void SetTimer(int time) { WashTime = time; }
        public void StartWasher() { Console.WriteLine("Manual washing started..."); }
        public void Drain() { WaterLevel = 0; Console.WriteLine("Water drained."); }

        public new void Display() // Using 'new' to hide base Display
        {
            base.Display();
            Console.WriteLine($"Motor Power: {MotorPower}W");
        }
    }
}


    public class ManualWashingMachine : WashingMachine
    {
        public int MotorPower;

        // Constructor Chaining: 'base' calls the WashingMachine constructor
        public ManualWashingMachine(string brand, string capacity, int motor)
            : base(brand, capacity)
        {
            MotorPower = motor;
        }

        public void SetTimer(int time) { WashTime = time; }
        public void StartWasher() { Console.WriteLine("Manual washing started..."); }
        public void Drain() { WaterLevel = 0; Console.WriteLine("Water drained."); }

        public new void Display() // Using 'new' to hide base Display
        {
            base.Display();
            Console.WriteLine($"Motor Power: {MotorPower}W");
        }
    
}

    public class ManualWashingMachine : WashingMachine
    {
        public int MotorPower;

        // Constructor Chaining: 'base' calls the WashingMachine constructor
        public ManualWashingMachine(string brand, string capacity, int motor)
            : base(brand, capacity)
        {
            MotorPower = motor;
        }

        public void SetTimer(int time) { WashTime = time; }
        public void StartWasher() { Console.WriteLine("Manual washing started..."); }
        public void Drain() { WaterLevel = 0; Console.WriteLine("Water drained."); }

        public new void Display() // Using 'new' to hide base Display
        {
            base.Display();
            Console.WriteLine($"Motor Power: {MotorPower}W");
        }
    }
}