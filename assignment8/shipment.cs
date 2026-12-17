using System;
using System.Collections.Generic;
using System.Text;

namespace ass5
{
    using System;

    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public delivery Destination { get; set; }

        public  abstract decimal EstimatedCost
        {
            get;
        }

        public Shipment(string trackingCode):this (trackingCode,"unknown",1,50,new delivery("Unknown","Unknown",0))
        {
            
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, delivery destination)
        {
            this.trackingCode = trackingCode;
            Destination = destination;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryFee = newFee;
        }

        public abstract void PrintShipment();
        
    }
}
