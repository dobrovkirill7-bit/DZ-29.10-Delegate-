using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_29._10__Delegate_
{
    // Завдання 4 Реалізуйте додаток із другого практичного завдання з використанням виклику Invoke.
    delegate double Operation3(double num1, double num2);
    internal class Calculator3
    {
        public double Add(double num1, double num2)
        {
            return num1 + num2;
        }

        public double Minus(double num1, double num2)
        {
            return num1 - num2;
        }

        public double Multiply(double num1, double num2)
        {
            return num1 * num2;
        }
    }
}
