using System;
using System.Collections.Generic;
using System.Text;

namespace seven
    {
    public class Wire
        {
        public string name;
        public int value;
        public Wire(string name, int value)
            {
            this.name = name;
            this.value = value;
            }
        public override string ToString() 
            {
            return $"{name}:{value}";
            }
        }
    }
