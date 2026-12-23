using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public decimal DeliveryFee { get; set; }

        public DeliveryAddress Address { get; private set; }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, string street, string city)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city);
        }

        public virtual decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);

        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight} KG");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee} EGP");
        }
    }
}
