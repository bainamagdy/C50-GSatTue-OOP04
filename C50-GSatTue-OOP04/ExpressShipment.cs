using C50_GSatTue_OOP01;
using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Security;
using System.Text;

namespace C50_GSatTue_OOP02
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        //2 Constructor Chaining
       // Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code.

        public ExpressShipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber, decimal extraFee, Status status)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber, status)
        {
            ExtraFee = extraFee;

        }
        private decimal extraFee;
        public decimal ExtraFee {
            get
            {
                return extraFee;

            }
            set
            {
                if (value >=0)
                { 
                    extraFee= value;
                }
            
            }
        }
        //3 Override EstimatedCost


        public override decimal EstimatedCost
        {
            get
            {
                decimal value = DeliveryFee + (Weight * 5) + ExtraFee;
                return value;

            }
        }


        #region Q04
        //4 Override PrintShipment()
        //Every derived class overrides PrintShipment(). Base fields are inherited; each row below is additional to the base set.

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus == Status.Delivered
                ? $"Shipment {TrackingCode} has been {GetStatusText(TrackingStatus)}."
                : $"Shipment {TrackingCode} is {GetStatusText(TrackingStatus)}.";
        }
        #endregion
    }
}
