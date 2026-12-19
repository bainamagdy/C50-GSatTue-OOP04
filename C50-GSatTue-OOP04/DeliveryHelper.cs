using C50_GSatTue_OOP01;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace C50_GSatTue_OOP03
{

    #region Q07
//A static class with one method: void PrintShipmentDetails(Shipment shipment). It calls shipment.PrintShipment(); —
//whichever override matches the object's real type runs automatically.
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment is null)
                return;

            shipment.PrintShipment();
        }


    }
    #endregion
}
