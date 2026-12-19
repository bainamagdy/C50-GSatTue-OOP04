using C50_GSatTue_OOP01;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    #region Q05
    //Aggregation — create a Driver class (DriverId, FullName, PhoneNumber), then add a Driver property to
    //DeliveryCenter.The driver must be able to exist independently of the delivery center.

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
    }
    #endregion
}
