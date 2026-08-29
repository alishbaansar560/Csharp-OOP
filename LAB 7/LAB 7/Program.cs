using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LAB_7
{
    class WashingMachine
    {
        // Fields
        protected string Brand;
        protected string Capacity;
        protected string PowerStatus;
        protected int WaterLevel;
        protected int WashTime;

        // Parameterized Constructor
        public WashingMachine(string brand, string capacity, int waterLevel, int washTime)
        {
            Brand = brand;
            Capacity = capacity;
            PowerStatus = "Off";
            WaterLevel = waterLevel;
            WashTime = washTime;
        }

        public void SetBrand(string brand)
        {
            Brand = brand;
        }
        public string GetBrand()
        {
            return Brand;
        }

        public void SetCapacity(string capacity)
        {
            Capacity = capacity;
        }
        public string GetCapacity()
        {
            return Capacity;
        }

        public void Power()
        {
            if (PowerStatus == "Off")
            {
                PowerStatus = "On";
            }
            else
            { PowerStatus = "Off"; }


            Console.WriteLine("Power is now: " + PowerStatus);
        }

        public void SetWaterLevel()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            WaterLevel++;
            if (WaterLevel > 8)
                WaterLevel = 1;

            Display();
        }

        public void SetWashTime()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            WashTime += 5;
            if (WashTime > 60)
                WashTime = 1;

            Display();
        }

        public void StartWasher()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            Console.WriteLine("\n--- Washer Started ---");
            while (WashTime > 0)
            {
                WashTime -= 5;
                if (WashTime < 0) WashTime = 0;
                Display();
            }

            Console.Beep(10000, 1000);
            Console.WriteLine(">>> Washing Complete! <<<");
        }

        public void StopWasher()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            WashTime = 0;
            Console.WriteLine(">>> Washer Stopped! <<<");
        }

        public virtual void Display()
        {

            Console.WriteLine("Power      : " + PowerStatus);
            Console.WriteLine("Water Level: " + WaterLevel);
            Console.WriteLine("Wash Time  : " + WashTime + " min");

        }
    }
    class ManualWashingMachine : WashingMachine
    {
        // Extra fields
        private int ManualRinseTime;
        private int SpinTime;
        private string MotorPower;

        // Parameterized Constructor
        public ManualWashingMachine(string brand, string capacity, int waterLevel, int washTime, int rinseTime, int spinTime, string motorPower)
            : base(brand, capacity, waterLevel, washTime)
        {
            ManualRinseTime = rinseTime;
            SpinTime = spinTime;
            MotorPower = motorPower;
        }

        // Increment rinse time by 5 (max 20)
        public void SetRinseTime()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            ManualRinseTime += 5;
            if (ManualRinseTime > 20)
                ManualRinseTime = 20;

            Display();
        }

        // Start rinse - countdown loop
        public void StartRinse()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            Console.WriteLine("\n--- Rinse Started ---");
            while (ManualRinseTime > 0)
            {
                ManualRinseTime -= 5;
                if (ManualRinseTime < 0) ManualRinseTime = 0;
                Display();
            }

            Console.Beep(10000, 1000);
            Console.WriteLine(">>> Rinse Complete! <<<");
        }

        // Set motor power: High, Medium, Low
        public void SetMotorPower(string power)
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            if (power == "High" || power == "Medium" || power == "Low")
            {
                MotorPower = power;
                Display();
            }
            else
            {
                Console.WriteLine("Invalid motor power! Use High, Medium, or Low.");
            }
        }

        public void StartSpin(int dryerTime)
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            Console.WriteLine("\n--- Dryer Started for " + dryerTime + " seconds ---");
            System.Threading.Thread.Sleep(dryerTime * 1000);
            Console.Beep(10000, 1000);
            Console.WriteLine(">>> Drying Complete! <<<");
        }

        public void DrainWater()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            Console.WriteLine("\n--- Draining Water ---");
            while (WaterLevel > 0)
            {
                WaterLevel--;
                Display();
            }

            Console.WriteLine(">>> Water Drained! <<<");
        }

        public new void Display()
        {
            base.Display();
            Console.WriteLine("Rinse Time : " + ManualRinseTime + " min");
            Console.WriteLine("Motor Power: " + MotorPower);

        }
    }

    class AutomaticWashingMachine : WashingMachine
    {
        // Extra fields
        private string WashingMode;
        private int Temperature;
        private bool Soak;

        // Parameterized Constructor
        public AutomaticWashingMachine(string brand, string capacity, int waterLevel, int washTime, string mode, int temperature, bool soak)
            : base(brand, capacity, waterLevel, washTime)
        {
            WashingMode = mode;
            Temperature = temperature;
            Soak = soak;
        }

        // Let user select washing mode
        public void SetMode()
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            Console.WriteLine("Select Mode:");
            Console.WriteLine("1. Quick");
            Console.WriteLine("2. Delicate");
            Console.WriteLine("3. Heavy Duty");
            Console.Write("Enter choice: ");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                WashingMode = "Quick";
                WashTime = 10;
                Soak = false;
            }
            else if (choice == 2)
            {
                WashingMode = "Delicate";
                Soak = false;
            }
            else if (choice == 3)
            {
                WashingMode = "Heavy Duty";
                WashTime += 10;
                Soak = true;
            }
            else
            {
                Console.WriteLine("Invalid choice!");
            }

            Display();
        }

        public void SetTemperature(int temperature)
        {
            if (PowerStatus != "On")
            {
                Console.WriteLine("Machine is OFF. Please turn it on first.");
                return;
            }

            if (temperature >= 10 && temperature <= 30)
            {
                Temperature = temperature;
                Display();
            }
            else
            {
                Console.WriteLine("Error! Temperature must be between 10 and 30 degrees.");
            }
        }

        public new void Display()
        {
            base.Display();
            Console.WriteLine("Mode       : " + WashingMode);
            Console.WriteLine("Temperature: " + Temperature + " °C");
            Console.WriteLine("Soak       : " + Soak);

        }
    }
    class Driver
    {
        static void Main(string[] args)
        {

            Console.WriteLine("       MANUAL WASHING MACHINE          ");

            ManualWashingMachine MyManual = new ManualWashingMachine(
                "Samsung", "10kg", 1, 10, 5, 5, "Medium"
            );

            MyManual.Power();
            MyManual.SetWaterLevel();
            MyManual.SetWaterLevel();
            MyManual.SetWashTime();
            MyManual.SetWashTime();
            MyManual.SetMotorPower("High");
            MyManual.StartWasher();
            MyManual.SetRinseTime();
            MyManual.SetRinseTime();
            MyManual.StartRinse();
            MyManual.DrainWater();
            MyManual.StartSpin(2);
            MyManual.Power();

            Console.WriteLine("      AUTOMATIC WASHING MACHINE        ");

            AutomaticWashingMachine MyAuto = new AutomaticWashingMachine(
                "LG", "12kg", 1, 10, "Quick", 20, false
            );

            MyAuto.Power();
            MyAuto.SetWaterLevel();
            MyAuto.SetWaterLevel();
            MyAuto.SetMode();
            MyAuto.SetTemperature(25);
            MyAuto.StartWasher();
            MyAuto.Power();

            Console.WriteLine("\nProgram ended. Press any key to exit.");
            Console.ReadKey();
        }
    }
}