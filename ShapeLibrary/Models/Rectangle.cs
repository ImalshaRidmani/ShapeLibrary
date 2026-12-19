using System;
using System.Collections.Generic;
using System.Text;

namespace ShapeLibrary.Models
{
    public class Rectangle : Shape
    {
        public override string Name => "Rectangle";

        public double Width { get; set; }

        public double Height { get; set; }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override bool IsValid()
        {
            return double.IsFinite(Width) &&
                   double.IsFinite(Height) &&
                   Width > 0 && Height > 0;
        }
    }
}
