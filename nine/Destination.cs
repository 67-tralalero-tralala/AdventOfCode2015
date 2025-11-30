using System;
using System.Collections.Generic;
using System.Text;

namespace seven
    {
    public class Destination
        {
        public string name;
        public List<Route> routes;

        public Destination(string name, List<Route> routes)
            {
            this.name = name;
            this.routes = routes;
            }

        public override string? ToString()
            {
            string dest = name;
            foreach (Route route in routes)
                {
                dest += $"\n{route.ToString()}";
                }
            return dest;
            }
        public Route? GetConnectedRoute(Destination nextDestination)
            {

            foreach (var route in routes)
                {
                if (route.countryOne.Equals(nextDestination.name) || route.countryTwo.Equals(nextDestination.name))
                    {
                    return route;
                    }
                }
            return null;
            }
        }
    }
