using C50_GSatTue_OOP01;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class StandardShipment :Shipment
    {
        public StandardShipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {

        }

        public override decimal EstimatedCost { 
            get

            {
                decimal value = DeliveryFee + (Weight * 5);
                return value;
            }
        }

        public override void PrintShipment()
        {
            PrintBasicShipmentDetails();
            Console.WriteLine("Shipment Type: Standard");
        }
    }
}
