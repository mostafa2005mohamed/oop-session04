using ass5;
using assignment8;
using System;
using System.Collections.Generic;
using System.Text;

namespace ass6
{
    public class expressshipment : Shipment , ITrackable , IInsurable

    {
        public decimal Calculateinsurance()
        {
            return EstimatedCost * 0.08m;
        }
        public string GetTrachingStatus()
        {
            return $" shipment {TrackingCode}is out Delivery";
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + extrafee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"extra fee: {extrafee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        private decimal extrafee;
        public decimal Extrafee
        {
            get { return extrafee; }
            set
            {
                if (value > 0) { extrafee = value; }
            }
        }

        
        public expressshipment(string trackingcode,string description ,decimal weight , decimal deliveryfee ,delivery destination ,
            decimal extrafee) :base (trackingcode,description,weight,deliveryfee,destination)
        {
            Extrafee = extrafee;

        }
    }
}
