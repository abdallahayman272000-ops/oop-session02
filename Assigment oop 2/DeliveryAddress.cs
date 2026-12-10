using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_oop_2
{
    internal class DeliveryAddress
    {

        public string city;
        public string street;
        public int buldingnumber;

        public DeliveryAddress(string city, string street, int buldingnumber)
        {
            this.city = city;
            this.street = street;
            this.buldingnumber = buldingnumber;
        }

        public string GetFullAdress()
        {
            return $"City: {city}, Street: {street}, Building Number: {buldingnumber}";
        }
    }
}
