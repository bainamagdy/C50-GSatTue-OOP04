using C50_GSatTue_OOP03;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace C50_GSatTue_OOP01
{
    /*
     * 5. Create a DeliveryCenter struct
        Note: For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
       learning Classes and Inheritance, you will refactor it into a class.
        The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
     *Add Method named AddShipment:
     ● Adds the shipment to the first available position.
     ● Returns true if the shipment was added successfully.
     ● Returns false if the delivery center is full
     *
     
     
     
     
     */
    public class DeliveryCenter
    {
        private Shipment[] shipments ;
        public string CenterName { get; set; }
        private int counter;
        //Aggregation — create a Driver class (DriverId, FullName, PhoneNumber), then add a Driver property to
         //DeliveryCenter.The driver must be able to exist independently of the delivery center.

        public Driver Driver { get; set; }
        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            counter = 0;
        }
            


       public bool  AddShipment(Shipment shipment)
        {
            if (counter == 20) return false;
            shipments[counter] = shipment;
            counter++;
           return true;

        }

        public Shipment this[int position]
        {
            get
            {
                if (position < 0 || position >= counter)
                    return default;

                return shipments[position];
            }

            set
            {
                if (position < 0 || position >= counter)
                    return;

                shipments[position] = value;
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for(int i =0;i<counter;i++)
                {
                    if (shipments[i].TrackingCode ==trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < counter; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for(int j =i;j<counter-1; j++)
                    {
                        shipments[j] = shipments[j+1];


                    }
                    shipments[counter - 1] = default;
                    counter--;

                    return true;
                }
            }
            return false;

        }

        //the same solution for question 06
        public void PrintAllShipments()
        {
            for (int i = 0; i < counter; i++)
            {
                Console.WriteLine($"Shipment number{i + 1}is");
                shipments[i].PrintShipment();
            }
        }



    }
}
