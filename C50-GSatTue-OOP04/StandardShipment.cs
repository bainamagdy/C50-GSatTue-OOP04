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
            string city, string street, int buildingNumber, Status status)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber, status)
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
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus == Status.Delivered
                ? $"Shipment {TrackingCode} has been {GetStatusText(TrackingStatus)}."
                : $"Shipment {TrackingCode} is {GetStatusText(TrackingStatus)}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
