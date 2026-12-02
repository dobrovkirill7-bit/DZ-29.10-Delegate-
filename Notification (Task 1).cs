using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;

// Завдання 1 Створіть додаток, що відображає текстове повідомлення. Використовуйте механізм делегатів.
// Делегат повинен повертати void і приймати один параметр типу string (текст повідомлення).
// Для тестування додатка створіть різні методи для виклику через делегат. 

namespace DZ_29._10__Delegate_
{
    public delegate void Message(string text);

    internal class Notification
    {
        public void PrintSystemInfo(string text)
        {
            if (text != null) // check if not a empty value
            {
                Console.WriteLine($"System Info: {text}"); 
            }
            else // if empty - throw error for user
            {
                throw new Exception("Mustnt input empty value"); // ps - чет не работает
            }
        }

        public void PrintWarning(string text)
        {
            if (text != null)
            {
                Console.WriteLine($"WARNING Info: {text}");
            }
            else
            {
                throw new Exception("Mustnt input empty value");
            }
        }
    }
}
