using System;
using System.Collections.Generic;
using System.Text;

namespace seven
    {
    public class Person
        {
        public Dictionary<string,int> happiness;

        public string name;

        public Person(Dictionary<string, int> happiness, string name)
            {
            this.happiness = happiness;
            this.name = name;
            }

        public override string? ToString()
            {
            string value = name+"\n";
            foreach (var item in happiness)
                {
                value += $"{item.Key}={item.Value}\n";
                }
            return value;
            }
        }
    }
