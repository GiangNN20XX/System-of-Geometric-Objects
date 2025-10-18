using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Shape
    {
        private string color = "green";
        private bool filled = true;

        // Constructor mặc định
        public Shape() { }

        // Constructor có tham số
        public Shape(string color, bool filled)
        {
            this.color = color;
            this.filled = filled;
        }

        // Getter và Setter
        public string GetColor() => color;
        public void SetColor(string color) => this.color = color;
        public bool IsFilled() => filled;
        public void SetFilled(bool filled) => this.filled = filled;

        public override string ToString()
        {
            return $"A Shape with color of {color} and {(filled ? "filled" : "not filled")}";
        }
    }
}
