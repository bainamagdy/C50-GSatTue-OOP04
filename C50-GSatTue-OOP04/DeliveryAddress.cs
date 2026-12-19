using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace C50_GSatTue_OOP01
{
    /*1. Create a DeliveryAddress struct with:
• City of type string.
• Street of type string.
• BuildingNumber of type int.
• A constructor that initializes all fields.
• A GetFullAddress() method that returns the complete address as one string.*/
    public struct  DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city , string street , int buildingNumber )
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;

        }
        public string GetFullAddress()
        {
            string fullAddress = $"city is:{City} , street:{Street} , BuildingNumber:{BuildingNumber}";
            return fullAddress;
        }

    }
}
