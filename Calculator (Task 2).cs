using System;
using System.Collections.Generic;
using System.Text;

namespace DZ_29._10__Delegate_
{
    // Завдання 2 Створіть додаток для виконання арифметичних операцій. Підтримувані операції:
    // Додавання двох чисел; Віднімання двох чисел; Множення двох чисел.
    // Код програми обов'язково повинен використовувати механізм делегатів.
    delegate double Operation(double num1, double num2);
    internal class Calculator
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
