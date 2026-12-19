using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace C50_GSatTue_OOP01
{ 
    public abstract class Shipment
    {
        #region Q02.1
        /*
         The struct should contain the following private fields:
         ● TrackingCode
         ● Description
         ● Weight
          ● DeliveryFee
        */
        private string trakingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public Status TrackingStatus { get; }

        public DeliveryAddress Destination { get; private set; }

        /*
         * It should also contain a public property:
         ● Destination (DeliveryAddress)
        */


        /*
        Apply proper encapsulation using public properties with the following validation rules:
        ● TrackingCode cannot be null, empty, or whitespace.
        ● Description cannot be null, empty, or whitespace.
        ● Weight must be greater than 0.
        ● DeliveryFee must be greater than 0.
        ● If an invalid value is assigned, keep the previous valid value


        Add the following properties:
        ● TrackingCode: read-only from outside the struct.
        ● Description: read/write property with validation.
        ● Weight: read/write property with validation.
        ● DeliveryFee: public getter and private setter.
        ● Destination: public read/write property.
        ● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
        */

        public string TrackingCode
        {
            get
            {
                return trakingCode;
            }

           private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trakingCode = value;

            }
        }
        public string Description
        {
            get
            {
                return description;

            }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }

            }
        }
        public decimal Weight
        {
            get
            {
                return weight;

            }
            set
            {
                if (value > 0) weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;

            }
           private set
            {
                if (value > 0) deliveryFee = value;
            }
        }
        //public virtual decimal EstimatedCost
        //{
        //    get
        //    {
        //        decimal value =  deliveryFee + (weight * 5);
        //        return value;
        //    }
        //}
        #endregion

        #region Q02.2
/*2. Add constructor overloading to Shipment:
     • The first constructor receives only trackingCode.
     • The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a
     default destination.
     • The second constructor receives trackingCode, description, weight, deliveryFee, and destination.
     • Each constructor must initialize the object with valid data.*/

    public Shipment(string trakingCode): this(trakingCode, "Unknown", 1, 50m, "Unknown", "Unknown", 0, Status.Ready)
        {
         

        }

        public Shipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber, Status status)
        {
            if (string.IsNullOrEmpty(trakingCode) || string.IsNullOrEmpty(description)) throw new ArgumentException();
            if (weight <= 0 || deliveryFee <= 0) throw new ArgumentOutOfRangeException();
            TrackingCode = trakingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            // The shipment owns its delivery address, so it creates it itself.
            Destination = new DeliveryAddress(city, street, buildingNumber);
            TrackingStatus = status;

        }


        #endregion

        #region Q02.3
        /*
         * 3. Add the following methods to Shipment:
          • UpdateDeliveryFee(decimal newFee): updates the fee only when newFee is greater than 0.
          • PrintShipment(): prints all shipment information, including the estimated cost.
         */

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0) DeliveryFee = newFee;
        }

        //public virtual void PrintShipment()
        //{
        //    Console.WriteLine($"shipment data is TrackingCode: {TrackingCode}" +
        //        $"\nDescription: {Description} " +
        //        $"\nWeight: {Weight}, DeliveryFee: {DeliveryFee}" +
        //        $"\nDestination: {Destination.GetFullAddress()}" +
        //        $"\nEstimatedCost: {EstimatedCost} ");
        //}
        #endregion


        #region OOP04 ,PART02 , Q02 
        public  abstract decimal EstimatedCost { get;  }
        public abstract void PrintShipment();

        protected void PrintBasicShipmentDetails()
        {
            Console.WriteLine($"Shipment Data" +
                $"\nTracking Code: {TrackingCode}" +
                $"\nDescription: {Description}" +
                $"\nWeight: {Weight}" +
                $"\nDelivery Fee: {DeliveryFee}" +
                $"\nDestination: {Destination.GetFullAddress()}" +
                $"\nEstimated Cost: {EstimatedCost}");
        }
        
        #endregion


        #region OOP03,PART2,Q01
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight >= 0)
                weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight,decimal extraPackageWeight)
        {
            if (newWeight >= 0 && extraPackageWeight >= 0)
                weight = newWeight + extraPackageWeight;
        }



        #endregion


        protected string GetStatusText(Status status) => status switch
        {
            Status.Ready => "Ready",
            Status.OutForDelivery => "Out for Delivery",
            Status.Delivered => "Delivered",
            _ => throw new ArgumentOutOfRangeException(nameof(status))
        };
    }
}
