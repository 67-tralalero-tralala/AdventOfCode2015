using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace two
    {
    public static class Input
        {
        static string parentFolder = "../../../";
        public static string[] words = File.ReadAllLines($"{parentFolder}Strings.txt");

        }
    }
