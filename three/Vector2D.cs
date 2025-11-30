using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text;

namespace three
    {
    public class Vector2D : IEqualityComparer<Vector2D> 
        {
        public int x;
        public int y;

        public static char NORTH = '^';
        public static char SOUTH = 'v';
        public static char EAST = '>';
        public static char WEST = '<';
        public Vector2D(int x, int y)
            {
            this.x = x;
            this.y = y;
            }

        public static Vector2D operator +(Vector2D first, Vector2D second)
            {
            return new Vector2D(first.x+second.x, first.y+second.y);
            }
        public override string ToString() { 
            return $"({x},{y})";
            
            }
        public override bool Equals(object? obj)
            {
            
            return (obj is Vector2D) && ((Vector2D)obj).x==this.x && ((Vector2D)obj).y == this.y;
            }


        public override int GetHashCode()
            {
            return base.GetHashCode();
            }

        public bool Equals(Vector2D? x, Vector2D? y)
            {
            return x.x==y.x && x.y==y.y;
            }

        public int GetHashCode([DisallowNull] Vector2D obj)
            {
            return base.GetHashCode();
            }
        }
    }
