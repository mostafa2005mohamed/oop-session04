using ass5;
using ass6;

namespace assignment8;

internal class Program
{
    static void Main(string[] args)
    {
        //part1 
        //q1
        //a)  Abstraction means hiding complex implementation details and showing only the essential features to the user
        // b)  Because it reduces complexity, hides details, and makes code easier to maintain and extend
        //q2
        //a) Abstract class can have implementation and allows single inheritance, while Interface is only
        //a contract and allows multiple implementation.
        //b) Use Interface when unrelated classes share only behavior or when a class needs multiple contracts.
        //c) No, a class cannot inherit from multiple abstract classes, but it can implement multiple interfaces

        // part 2
        
           
            delivery address = new delivery("Cairo", "Tahrir St", 7);

            standardshipment s1 = new standardshipment("SH001", "Laptop", 2, 95, address);
            expressshipment s2 = new expressshipment("SH002", "Documents", 1, 70, address,5);
            internationalshipment s3 = new internationalshipment("SH003", "Artwork", 5, 260, address,"germany",0);

            DeliveryCenter center = new DeliveryCenter("DHL");
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);

            Console.WriteLine("Delivery Center");
            center.PrintAllShipments();

            Console.WriteLine("Tracking Status");
            ITrackable[] trackables = new ITrackable[] { s1, s2, s3 };
            foreach (ITrackable t in trackables)
            {
                Console.WriteLine(t.GetTrachingStatus());
            }

            Console.WriteLine("Insurance");
            IInsurable[] insurables = new IInsurable[] { s1, s2, s3 };
            Console.WriteLine($"Standard Shipment Insurance : {insurables[0].Calculateinsurance()} EGP");
            Console.WriteLine($"Express Shipment Insurance : {insurables[1].Calculateinsurance()} EGP");
            Console.WriteLine($"International Shipment Insurance : {insurables[2].Calculateinsurance()} EGP");

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }


    }

