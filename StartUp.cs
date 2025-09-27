using System;

namespace CarManufacturer
{
    public class StartUp
    {
        internal static void Main()
        {
            Car current = new()
            {
                Brand = "Peugeot",
                Model = "406 1.8i sedan",
                DateOfManufacture = 2002
            };

            Console.WriteLine($"Brand: {current.Brand}\nModel: {current.Model}\nYear: {current.DateOfManufacture}");
        }
    }
}
