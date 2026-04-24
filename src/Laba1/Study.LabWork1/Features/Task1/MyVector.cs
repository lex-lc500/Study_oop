using System;
using System.Collections.Generic;
using System.Text;

namespace Study.LabWork1.Features.Task1
{
    public class MyVector
    {
        public double DirectionX {get; set;}
        public double DirectionY {get; set;}
        public MyVector(double x, double y)
        {
            DirectionX = x;
            DirectionY = y;
        }
        public double Length => Math.Sqrt(DirectionX * DirectionX + DirectionY * DirectionY);
        public static MyVector operator +(MyVector a, MyVector b)
        {
            return new MyVector(a.DirectionX + b.DirectionX, a.DirectionY + b.DirectionY);
        }
        public static MyVector operator -(MyVector a, MyVector b)
        {
            return new MyVector(a.DirectionX - b.DirectionX, a.DirectionY - b.DirectionY);
        }
        public static double operator *(MyVector a, MyVector b)
        {
            return a.DirectionX * b.DirectionX + a.DirectionY * b.DirectionY;
        }
        public static MyVector operator *(MyVector a, double scalar)
        {
            return new MyVector(a.DirectionX * scalar, a.DirectionY * scalar);
        }
        public static MyVector operator *(double scalar, MyVector a)
        {
            return a * scalar;
        }
        public static bool operator ==(MyVector a, MyVector b)
        {
            if (ReferenceEquals(a, b)) return true;
            if (a is null || b is null) return false;
            return a.DirectionX == b.DirectionX && a.DirectionY == b.DirectionY;
        }
        public static bool operator !=(MyVector a, MyVector b)
        {
            return !(a == b);
        }
        public override bool Equals(object obj)
        {
            return obj is MyVector vector && this == vector;
        }
        public override int GetHashCode()
        {
            return HashCode.Combine(DirectionX, DirectionY);
        }
        public override string ToString()
        {
            return $"({DirectionX}, {DirectionY})";
        }
    }
}
