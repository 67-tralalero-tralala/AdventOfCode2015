using System;
using System.Collections.Generic;
using System.Text;

namespace seven
    {
    public class Route
        {
        public string countryOne;
        public string countryTwo;
        public int distance;

        public Route(string countryOne, string countryTwo, int distance)
            {
            this.countryOne = countryOne;
            this.countryTwo = countryTwo;
            this.distance = distance;
            }

        public override string ToString()
            {
            return $"{this.countryOne} to {this.countryTwo}= {this.distance}";

            }


        }
    }
