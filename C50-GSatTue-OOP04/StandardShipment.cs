using C50_GSatTue_OOP01;
using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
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

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is {GetStatusText(Status.Ready)}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
