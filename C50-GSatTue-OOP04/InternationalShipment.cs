using C50_GSatTue_OOP01;
using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02
{
    public class InternationalShipment : Shipment,ITrackable, IInsurable
    {
        //2 Constructor Chaining
        // Every derived class calls the base Shipment constructor with base(...) instead of repeating its initialization code.
        public InternationalShipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber, decimal customsFee, string destinationCountry, Status status)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber, status)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry { get
            {
                return destinationCountry;
            }

            
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    { destinationCountry = value; }
                    
            }
       }
        public decimal CustomsFee { get
            { 
                return customsFee; 
            }
            set
            {
                if(value>=0)
                {
                    customsFee = value;
                }
            }
        }
       // 3 Override EstimatedCost


        public override decimal EstimatedCost
        {
            get
            {
                decimal res = DeliveryFee + (Weight * 5) + CustomsFee;
                return res;
            }
        }

        #region Q04
        //4 Override PrintShipment()
        //Every derived class overrides PrintShipment(). Base fields are inherited; each row below is additional to the base set.

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
        }
        #endregion
        #region PART02,Q09
//        9 Sealed Method
//In InternationalShipment, add a virtual GenerateCustomsReport().
        public virtual void  GenerateCustomsReport()
        {

        }

        public string GetTrackingStatus()
        {
            return TrackingStatus == Status.Delivered
                ? $"Shipment {TrackingCode} has been {GetStatusText(TrackingStatus)}."
                : $"Shipment {TrackingCode} is {GetStatusText(TrackingStatus)}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion
    }
}
