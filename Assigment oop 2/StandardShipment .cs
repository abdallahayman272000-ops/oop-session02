using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_oop_2
{
    internal class StandardShipment:Shipment
    {

        public StandardShipment(string code, string description, decimal weight, decimal deliveryFee, DeliveryAddress address)
            : base(code, description, weight, deliveryFee, address)
        {
        }
    }
}
