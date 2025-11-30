using System;
using System.Collections.Generic;
using System.Text;

namespace twelve
    {
    public static class Input
        {
        static string parentFolder = "../../../";
        public static string text = File.ReadAllText($"{parentFolder}json.txt");
        }
    }
