//using Android.Hardware.Lights;
using System;
using System.Collections.Generic;
using System.Text;
//using static Android.Icu.Text.ListFormatter;

namespace ShapeLibrary.Models
{
    public class CutCornerRectangle : Rectangle
    {
        public override string Name =>
            "Rectangle with Cut Corners";

        public double TopLeft { get; set; }

        public double TopRight { get; set; }

        public double BottomLeft { get; set; }

        public double BottomRight { get; set; }

        public override double CalculateArea()
        {
            double rectangleArea = base.CalculateArea();

            double cutArea =
                (Math.Pow(TopLeft, 2) +
                 Math.Pow(TopRight, 2) +
                 Math.Pow(BottomLeft, 2) +
                 Math.Pow(BottomRight, 2)) / 2;

            return rectangleArea - cutArea;
        }

        public override bool IsValid()
        {
            return base.IsValid() &&
                   TopLeft >= 0 &&
                   TopRight >= 0 &&
                   BottomLeft >= 0 &&
                   BottomRight >= 0 &&
                   TopLeft + TopRight <= Width &&
                   BottomLeft + BottomRight <= Width &&
                   TopLeft + BottomLeft <= Height &&
                   TopRight + BottomRight <= Height &&
                   CalculateArea() > 0;
        }
    }
}
