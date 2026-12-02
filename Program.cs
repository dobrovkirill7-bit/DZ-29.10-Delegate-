namespace DZ_29._10__Delegate_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task1
            //Notification notification = new Notification();

            //Message message = notification.PrintSystemInfo;
            //message("blbaksfap[isdnmfg");

            //Message message1 = notification.PrintWarning;
            //message1("blbaksfap[isdnmfg2");
            #endregion

            #region Task2
            //Calculator calculator = new Calculator();

            //double num1 = 10;
            //double num2 = 10;

            //Operation operation = calculator.Add;
            //Console.WriteLine(operation(num1, num2));

            //Operation operation2 = calculator.Minus;
            //Console.WriteLine(operation2(num1, num2));

            //Operation operation3 = calculator.Multiply;
            //Console.WriteLine(operation3(num1, num2));
            #endregion

            #region Task3
            //Calculate2 calculate2 = new Calculate2();

            //int num = 10;

            //Operation2<int> operation2 = calculate2.EvenOrNot;
            //Console.WriteLine(operation2(num));

            //Operation2<int> operation3 = calculate2.Simple;
            //Console.WriteLine(operation3(num));

            //Operation2<int> operation4 = calculate2.Fib; // :(
            //Console.WriteLine(operation4(num));
            #endregion

            #region Task4
            Calculator3 calculator3 = new Calculator3();

            double num1 = 10;
            double num2 = 10;

            Operation operation = calculator3.Add;
            Console.WriteLine(operation.Invoke(num1, num2));

            Operation operation2 = calculator3.Minus;
            Console.WriteLine(operation2.Invoke(num1, num2));

            Operation operation3 = calculator3.Multiply;
            Console.WriteLine(operation3.Invoke(num1, num2));
            #endregion
        }
    }
}
