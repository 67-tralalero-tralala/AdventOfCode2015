


using seven;
using six;
using System.Linq;
Dictionary<string, Person> personName = new Dictionary<string, Person>();

Dictionary<Person,int> personTracker=new Dictionary<Person, int>();
Dictionary<string, Dictionary<string, int>> sits = new Dictionary<string, Dictionary<string, int>>();
int maxValue = 0;
foreach (var item in Input.lines)
    {
    string[] words = item.Split(" ");

    int value = int.Parse(words[3]);
    string personOne = words[0];
    string personTwo = words.Last().Replace(".", "");

    string multiplierWord = words[2];
    if (multiplierWord.Equals("lose"))
        {
        value *= -1;
        }

    if (sits.ContainsKey(personOne))
        {
        sits[personOne].Add(personTwo, value);
        }
    else
        {
        sits.Add(personOne, new Dictionary<string, int>() { { personTwo, value } });
        }

    }





foreach (var item in sits)
    {
    Dictionary<string,int> siting=new Dictionary<string, int>();
    foreach (var item1 in item.Value)
        {
            siting.Add(item1.Key, item1.Value);
        }
    Person newPerson=new Person(siting,item.Key);
    personTracker.Add(newPerson,0);
    personName.Add(item.Key, newPerson);

    }
//part two start
List<string> names = personName.Keys.ToList();

Dictionary<string, int> myHappiness = new Dictionary<string, int>();
string MyName = "anyName";
foreach (string name in names)
    {
    myHappiness.Add(name, 0);
    }
Person myPerson = new Person(myHappiness, MyName);
personTracker.Add(myPerson,0);
personName.Add(MyName, myPerson);

foreach (var item in personName)
    {
    item.Value.happiness.Add(MyName, 0);
    }
//part two end



KeyValuePair<Person,int> firstPerson=personTracker.First();
Calculate(firstPerson.Key, personTracker, 0);
Console.WriteLine(maxValue);

void Calculate(Person currentPerson, Dictionary<Person, int> currentTracker, int currentHappiness) 
    {
    if (currentTracker.All(x => x.Value >= 2))
        {
        if (currentHappiness > maxValue)
            {
            maxValue = currentHappiness;
            }
        }
    else
        {
        foreach (var item in currentPerson.happiness)
            {
                Person person = personName[item.Key];

                if ((currentTracker[person] < 2) && (currentTracker[currentPerson] < 2))
                {
                int newHappiness=currentHappiness+item.Value + person.happiness[currentPerson.name];
                Dictionary<Person, int> newTracker = currentTracker.ToDictionary();
                newTracker[person]++;
                newTracker[currentPerson]++;

                Calculate(person, newTracker, newHappiness);
                }

            }
        }
    
    }
