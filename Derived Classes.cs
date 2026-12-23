using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
            Console.WriteLine($"Estimated Cost  : {EstimatedCost} EGP\n");
        }
    }

    // ExpressShipment: overrides EstimatedCost + PrintShipment
    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, decimal extraFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee       : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost  : {EstimatedCost} EGP\n");
        }
    }

    // InternationalShipment: overrides EstimatedCost + PrintShipment + virtual GenerateCustomsReport
    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, string destinationCountry, decimal customsFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + CustomsFee;

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report generated for {DestinationCountry}. Fee: {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP\n");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, string destinationCountry, decimal customsFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs report generated for {DestinationCountry} (Sealed).");
        }
    }
    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletionDate { get; set; }

        public CompletedShipment(string trackingCode, string description, double weight, decimal deliveryFee, string street, string city, DateTime completionDate)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            CompletionDate = completionDate;
        }
    }
}

