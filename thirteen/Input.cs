using System;
using System.Collections.Generic;
using System.Text;

namespace six
    {
    public static class Input
        {
        static string parentFolder = "../../../";
        public static string[] lines = File.ReadAllLines($"{parentFolder}Placements.txt");

        }
    }
