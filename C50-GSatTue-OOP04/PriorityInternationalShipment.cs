using C50_GSatTue_OOP01;
using C50_GSatTue_OOP02;
using C50_GSatTue_OOP04;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    public class PriorityInternationalShipment :InternationalShipment, ITrackable, IInsurable
    {
        public PriorityInternationalShipment(string trakingCode, string description, decimal weight, decimal deliveryFee,
            string city, string street, int buildingNumber, decimal customsFee, string destinationCountry, Status status) 
            : base(trakingCode, description, weight, deliveryFee, city, street, buildingNumber, customsFee, destinationCountry, status)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;

        }
        //In PriorityInternationalShipment (inherits from InternationalShipment), override it and mark that override sealed.
        public sealed override void GenerateCustomsReport()
        {

        }

    }
}
