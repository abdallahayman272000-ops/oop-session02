using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_oop_2
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative");

                extraFee = value;
            }
        }

        public ExpressShipment(string code, string description, decimal weight, decimal deliveryFee, DeliveryAddress address, decimal extraFee)
            : base(code, description, weight, deliveryFee, address)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
        }
    }
}
