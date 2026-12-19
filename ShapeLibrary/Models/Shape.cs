using System;
using System.Collections.Generic;
using System.Text;

namespace ShapeLibrary.Models
{
    public abstract class Shape
    {
        public abstract string Name { get; }

        public abstract double CalculateArea();

        public double CalculateAreaInSquareMeters()
        {
            return CalculateArea() / 1_000_000;
        }

        public abstract bool IsValid();
    }
}
