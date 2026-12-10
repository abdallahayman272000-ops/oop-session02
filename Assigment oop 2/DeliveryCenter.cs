using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_oop_2
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int shipmentCount;

        public string CenterName { get; set; }

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            shipmentCount = 0;
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null || shipmentCount >= 20)
                return;

            shipments[shipmentCount] = shipment;
            shipmentCount++;

            Console.WriteLine("Shipment Added Successfully.");
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipmentCount - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipmentCount - 1] = null;
                    shipmentCount--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center: " + CenterName);

            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine("------------------------------");
                shipments[i].PrintShipment();
            }
        }
    }
}
