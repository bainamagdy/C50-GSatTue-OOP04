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
            string city, string street, int buildingNumber, decimal customsFee, string destinationCountry)
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber)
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
            PrintBasicShipmentDetails();
            Console.WriteLine($"Shipment Type: International" +
                $"\nDestination Country: {DestinationCountry}" +
                $"\nCustoms Fee: {CustomsFee}");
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
            return $"Shipment {TrackingCode} has been {GetStatusText(Status.Delivered)}.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        #endregion
    }
}
