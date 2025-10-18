using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Rectangle : Shape
    {
        private double width = 1.0;
        private double length = 1.0;

        public Rectangle() { }

        public Rectangle(double width, double length)
        {
            this.width = width;
            this.length = length;
        }

        public Rectangle(double width, double length, string color, bool filled) : base(color, filled)
        {
            this.width = width;
            this.length = length;
        }

        public double GetWidth() => width;
        public virtual void SetWidth(double width) => this.width = width;
        public double GetLength() => length;
        public virtual void SetLength(double length) => this.length = length;

        public double GetArea() => width * length;
        public double GetPerimeter() => 2 * (width + length);

        public override string ToString()
        {
            return $"A Rectangle with width={width} and length={length}, which is a subclass of {base.ToString()}";
        }
    }
}
