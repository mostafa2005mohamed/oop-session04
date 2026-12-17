using ass5;
using assignment8;
using System;
using System.Collections.Generic;
using System.Text;

namespace ass6
{
    public class standardshipment :Shipment , ITrackable , IInsurable

    {
        public decimal Calculateinsurance()
        {
            return EstimatedCost * 0.05m;
        }
        public string GetTrachingStatus()
        {
            return $" shipment {TrackingCode}is ready";
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public standardshipment(string trackingcode,string description ,decimal weight ,decimal deliveryfee ,delivery destination)
            :base (trackingcode,description,weight,deliveryfee,destination)
        {

        }
    }
}
