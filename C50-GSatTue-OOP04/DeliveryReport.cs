using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP04
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            if (shipment is null)
                return;

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment is null)
                return;

            Console.WriteLine($"Insurance cost: {shipment.CalculateInsurance()}");
        }
    }
}
