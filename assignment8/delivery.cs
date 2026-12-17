using assignment8;
using System;
using System.Collections.Generic;
using System.Text;

namespace ass5
{
    public struct delivery
    {

        
        public string City;
        public string Street;
        public int BuildingNumber;

        public delivery(string c, string s, int b)
        {
            City = c;
            Street = s;
            BuildingNumber = b;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
}
