using System;
using System.Collections.Generic;
using System.Text;

namespace ShapeLibrary.Models
{
    public class Hexagon : Shape
    {
        public override string Name => "Hexagon";

        public double SideLength { get; set; }

        public override double CalculateArea()
        {
            return (3 * Math.Sqrt(3) / 2) *
                   Math.Pow(SideLength, 2);
        }

        public override bool IsValid()
        {
            return double.IsFinite(SideLength) &&
                   SideLength > 0;
        }
    }
}
