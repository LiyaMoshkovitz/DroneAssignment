using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace drone
{
    public class DeliveryResult
    {
        public bool Successful;
        public string Message;

        public DeliveryResult(bool successful, string message)
        {
            this.Successful = successful;
            this.Message = message;
        }

        public static DeliveryResult Success(string message = "OK")
        {
            return new DeliveryResult(true, message);
        }

        public static DeliveryResult Failure(string message)
        {
            return new DeliveryResult(false, message);
        }
    }
    internal class DeliveryDrone
    {
        private string Id;
        private double MaxWeightKg;
        private double BatteryPercentage;
        private int CurrentAltitude;
        private string Status;

        public DeliveryDrone(string id, double maxWeightCapacity)
        {
            if(id == null || id.Length == 0)
            {
                throw new ArgumentNullException("id");
            }
            if (maxWeightCapacity <= 0) {
                throw new ArgumentOutOfRangeException("maxWeightCapacity");
            }
            this.Id = id;
            this.MaxWeightKg = maxWeightCapacity;
            this.Status = "Grounded";
            this.CurrentAltitude = 0;
            this.BatteryPercentage = 100;
        }

        public string GetID()
        {
            return this.Id;
        }
        
        public DeliveryResult TakeOff()
        {
            if(this.BatteryPercentage < 30)
            {
                return DeliveryResult.Failure("Battery too low (<30%).");
            }
            if(this.Status != "Grounded")
            {
                throw new InvalidOperationException("Drone is grounded");
            }
            this.CurrentAltitude = 50;
            this.Status = "InFlight";
            return DeliveryResult.Success();
        }

        public DeliveryResult AssignDelivery(double packageWeight, int distanceKm)
        {
            int estimatedBatteryUse = distanceKm * 5;
            if (packageWeight > this.MaxWeightKg )
            {
                return DeliveryResult.Failure("Weight exceeds max drone weight.");
            }
            if(estimatedBatteryUse > this.BatteryPercentage)
            {
                return DeliveryResult.Failure("Battery too low to complete trip.");
            }
            if (Status != "InFlight")
            {
                throw new InvalidOperationException("Drone not in flight");
            }
            this.BatteryPercentage -= estimatedBatteryUse;
            this.Status = "ReturningHome";
            return DeliveryResult.Success();
        }

        public void Land()
        {
            if(this.Status != "ReturningHome")
            {
                throw new InvalidOperationException("Drone is not reurning home and therefore cannot land.");
            }
            this.CurrentAltitude = 0;
            this.Status = "Grounded";

        }
    }


}
