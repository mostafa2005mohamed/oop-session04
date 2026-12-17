using ass5;
using assignment8;
using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Text;

namespace ass6
{
    public class internationalshipment : Shipment , ITrackable , IInsurable
    {
        public decimal Calculateinsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public string GetTrachingStatus()
        {
            return $" shipment {TrackingCode}has been Delivered";
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + customersfee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country : {destinatiocountry}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        private string destinatiocountry;
        private decimal customersfee;
        public string Destinatiocountry
        {
            get { return destinatiocountry; }
            set { if (!string.IsNullOrEmpty(value))
                    destinatiocountry = value;
            }
        }
        public decimal Customersfee
        {
            get { return customersfee; }
            set { if (value >= 0)
                    customersfee = value;
            }
        }
        

        public internationalshipment(string trackingcode, string description, decimal weight, decimal deliveryfee,
            delivery destination,string destinationcountry, decimal customersfee) : base(trackingcode, description, weight, deliveryfee, destination)
        {
           Customersfee=customersfee;

        }
    }
}
