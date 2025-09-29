namespace drone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int n = 10;
            DeliveryDrone[] drones = new DeliveryDrone[n];

            for (int i = 0; i < n; i++)
            {
                drones[i] = new DeliveryDrone($"DR-{i.ToString()}", (i + 1) * 5.0);
            }





            for (int i = 0; i < n; i++)
            {
                double packageWeight = rnd.NextDouble() * 20.0; // random 0..20 kg
                int distance = rnd.Next(1, 10); // random distance 1..9 km

                Console.WriteLine($"\n=== Drone {drones[i].GetID()} preparing for delivery ===");
                Console.WriteLine($"Package weight: {packageWeight:F2} kg, Distance: {distance} km");

                DeliveryResult result = drones[i].TakeOff();
                Console.WriteLine($"TakeOff: {(result.Successful ? "SUCCESS" : "FAILURE")} - {result.Message}");

                if (result.Successful)
                {
                    result = drones[i].AssignDelivery(packageWeight, distance);
                    Console.WriteLine($"AssignDelivery: {(result.Successful ? "SUCCESS" : "FAILURE")} - {result.Message}");
                }

                if (result.Successful)
                {
                    drones[i].Land();
                    Console.WriteLine("Landing...");
                }

                if (result.Successful)
                {
                    Console.WriteLine($"Drone {drones[i].GetID()}: Delivery COMPLETED successfully! 🎉");
                }
                else
                {
                    Console.WriteLine($"Drone {drones[i].GetID()}: Delivery FAILED ❌");
                }
            }

        }


    }
}
