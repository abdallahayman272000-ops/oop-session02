using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_oop_2
{
    internal class InternationalShipment:Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Destination country cannot be empty");

                destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Customs fee cannot be negative");

                customsFee = value;
            }
        }

        public InternationalShipment(string code, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, string country, decimal customsFee)
            : base(code, description, weight, deliveryFee, address)
        {
            DestinationCountry = country;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
        }
    }
}
