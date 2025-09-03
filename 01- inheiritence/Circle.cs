using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01__inheiritence
{
    internal class Circle : Shape
    {

        public double Radius
        public Circle(double radius)
        {
            Radius = radius;
            this.Height = radius * 2;
            this.Width = radius * 2;
            this.Area = Math.PI * (radius*radius);
        }
    }
}
