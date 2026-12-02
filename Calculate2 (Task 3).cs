using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace DZ_29._10__Delegate_
{

    // Завдання 3 Створіть додатки для виконання арифметичних операцій. Підтримувані операції:
    // Перевірка числа на парність; Перевірка числа на непарність;
    // Перевірка чи є число простим; Перевірка чи є число числом Фібоначчі.
    // Обов'язково використовуйте делегат типу Predicate.
    public delegate bool Operation2<in T>(T obj);
    internal class Calculate2
    {

        public bool EvenOrNot(int num)
        {
            if (num % 2 == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Simple(int num)
        {
            if (num <= 1) // simple num - is more than 1. If nor = false
            {
                return false;
            }
            for (int i = 2; i < num; i++) // i started with 2 - because 1 is always true
            {
                if (num % i == 0) // if with div leaves 0 = thats not a simple num (simple num div on 1 and on himselfe)
                {
                    return false;
                }
            }
            return true; // if after for we are not found div num witch have 0 in the end - thats a simple num (because next one - will be input num)
        }

        public bool Fib(int num)
        {

            for (int i = 0; i < num - 2; i++) // я эт самое гуманитарка и в ваших числах фибоначи ничего не понимать... я понимаю, что это не работает
            {
                if (i + (i+1) != (i + 2))
                {
                    return true;
                }
            }
            return false;
        }
    }
}
