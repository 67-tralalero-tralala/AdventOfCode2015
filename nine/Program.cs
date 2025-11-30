using seven;
using six;
using System.Linq;
using System.Security;

List<Route> routes = new List<Route>();
Dictionary<string, Destination> destinations = new Dictionary<string, Destination>();
List<string> destinationNames = new List<string>();
foreach (string line in Input.lines)
    {
    string[] items = line.Split(" ");
    string countryOne = items[0];
    string countryTwo = items[2];
    int distance = Convert.ToInt32(items[4]); ;
    Route route = new Route(countryOne, countryTwo, distance);
    routes.Add(route);
    if (!destinationNames.Contains(countryOne))
        {
        destinationNames.Add(countryOne);

        }
    if (!destinationNames.Contains(countryTwo))
        {
        destinationNames.Add(countryTwo);

        }
    }
foreach (string destination in destinationNames)
    {
    List<Route> destinationRoutes = new List<Route>();
    foreach (Route route in routes)
        {
        if (route.countryOne.Equals(destination) || route.countryTwo.Equals(destination))
            {
            destinationRoutes.Add(route);
            }
        }
    destinations.Add(destination, new Destination(destination, destinationRoutes));
    }



List<int> allValue = new List<int>();
foreach (var item in destinations)
    {
    Dictionary<string, Destination> allDestinations = destinations.ToDictionary();
    allDestinations.Remove(item.Key);
    Reducer(item.Value, allDestinations,0,allValue);

    }
void Reducer(Destination current, Dictionary<string,Destination> allDestinations, int currentValue, List<int> values)
    {
    //Console.WriteLine(allDestinations.Count);
    if (allDestinations.Count == 0)
        {
        values.Add(currentValue);
        }

    else
        {
        foreach (var newDistination in allDestinations)
            {
            Route route = newDistination.Value.GetConnectedRoute(current);
            Dictionary<string, Destination> newDestinations = allDestinations.ToDictionary();
            newDestinations.Remove(newDistination.Key);
            int newValue = currentValue + route.distance;
            Reducer(newDistination.Value, newDestinations, newValue, values);
            }
        }
    }

foreach (var item in allValue)
    {
    //Console.WriteLine(item);
    }
foreach (var item in destinations)
    {
    //Console.WriteLine(item.Value);

    }
Console.WriteLine(allValue.Min());//part one
Console.WriteLine(allValue.Max());//part two
