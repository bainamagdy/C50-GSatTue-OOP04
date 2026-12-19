using C50_GSatTue_OOP01;
using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    #region PART02,Q08
    //    8 Sealed Class
    //Create CompletedShipment, inheriting from Shipment, and mark the class sealed.

    public sealed class CompletedShipment : Shipment, ITrackable
    {
        public CompletedShipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber, Status status)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber, status)
        {
        }

        public override void PrintShipment()
        {
            PrintBasicShipmentDetails();
            Console.WriteLine("Shipment Status: Completed");
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public string GetTrackingStatus()
        {
            return TrackingStatus == Status.Delivered
                ? $"Shipment {TrackingCode} has been {GetStatusText(TrackingStatus)}."
                : $"Shipment {TrackingCode} is {GetStatusText(TrackingStatus)}.";
        }
    }
    #endregion
}
