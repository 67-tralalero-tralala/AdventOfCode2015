using System;
using System.Collections.Generic;
using System.Text;

namespace seven
    {
    public static class Operator
        {
        public static string leftShift = "LSHIFT";
        public static string rightShift = "RSHIFT";
        public static string not = "NOT";
        public static string and = "AND";
        public static string or = "OR";

        public static ushort Or(int x, int y)
            {
            return (ushort)(x | y);
            }
        public static ushort And(int x, int y) 
            {
            return (ushort)(x & y); 
            }
        public static ushort Not(int x)
            {
            return (ushort)(~x);
            }
        public static ushort LeftShift(int x, int y)
            {
            return (ushort)(x << y);
            }
        public static ushort RightShift(int x, int y)
            {
            return (ushort)(x >> y);
            }
        }
    }
