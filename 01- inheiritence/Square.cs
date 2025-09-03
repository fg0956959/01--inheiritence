using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01__inheiritence
{
    internal class Square : Shape
    {
        public Square(double length)
        {
            this.Width = length;
            this.Height = length;
            this.Area = length;
        }
    }
}
