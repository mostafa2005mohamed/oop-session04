using System;
using System.Collections.Generic;
using System.Text;

namespace assignment8;

public class DeliveryReport
{
    
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrachingStatus());
        }

        public void PrintShipment(IInsurable shipment)
        {
            Console.WriteLine($"Insurance: {shipment.Calculateinsurance()}");
        }
    }

