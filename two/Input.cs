using System;
using System.Collections.Generic;
using System.Text;

namespace two
    {
    public static class Input
        {
        static string parentFolder="../../../";
        public static string[] linesBox = File.ReadAllLines($"{parentFolder}InputBoxText.txt");
        public static string[] linesRibbion = File.ReadAllLines($"{parentFolder}InputRibbonText.txt");

        }
    }
