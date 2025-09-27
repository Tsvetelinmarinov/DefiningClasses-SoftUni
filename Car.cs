namespace CarManufacturer
{   
    using System;
    using System.Diagnostics;

    public class Car
    {
        // The car brand
        private string brand;

        // The car model
        private string model;

        // The year of manufacture
        private int year;

        // The fuel capacity
        private double fuelCapacity;

        // The fuel consumption per 100 km
        private double consumption;


        // Get or set the car brand
        public string Brand
        {
            get => this.brand ?? "Unknown";
            set
            {
                bool isValid = !String.IsNullOrWhiteSpace(value) && !String.IsNullOrEmpty(value);

                if (isValid)
                {
                    this.brand = value;
                }
            }
        }

        // Get or set the car model
        public string Model
        {
            get => this.model ?? "Unknow";
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    this.model = value;
                }
            }
        }

        // Get or set the year of manufacture
        public int DateOfManufacture
        {
            get => this.year;
            set
            {
                if (value >= 1850 && value <= 2025)
                {
                    this.year = value;
                }
                else
                {
                    throw new Exception("Invalid date.");
                }
            }
        }

        // Get or set the fuel capacity
        public double FuelCapacity
        {
            get => this.fuelCapacity;
            set
            {
                if (value <= 0) 
                { 
                    throw new Exception("The fuel capacity can not be less than or equal to zero."); 
                }

                this.fuelCapacity = value;
            }
        }

        // Get or set the fuel consumption per 100 km
        public double Consumption
        {
            get => this.consumption;
            set
            {
                if (value <= 0)
                {
                    throw new Exception("The fuel consumpion can not be less than or equal to zero.");
                }

                if (value > 100) // There's no engine that consumes more than 100 liters per 100 km
                {
                    throw new Exception("The fuel consumption can no be greater than 100 liters per 100 km.");
                }

                this.consumption = value;
            }
        }


        // Checks if the car can drive the given distance with the available fuel
        public void Drive(double distance)
        {
            if (distance <= 0)
            {
                throw new Exception("The distance can not be less than or equal to zero.");
            }

            bool canDrive = (distance / this.Consumption) >= this.FuelCapacity;

            if (!canDrive)
            {
                Console.WriteLine("No enough fuel to perform this trip.");
            }
        }
    }
}