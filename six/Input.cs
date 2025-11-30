using System;
using System.Collections.Generic;
using System.Text;

namespace six
    {
    public static class Input
        {
        static string parentFolder = "../../../";
        public static string[] lines = File.ReadAllLines($"{parentFolder}Lights.txt");
        public static string TurnOn = "turn on";
        public static string TurnOff = "turn off";
        public static string Toggle = "toggle";

        }
    }
