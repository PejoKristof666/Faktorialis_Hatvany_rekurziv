using System;

namespace ConsoleApp3

{
    class Fibonacci
    {
        public int num1, num2, res, count;
        public Fibonacci(int a1, int b2, int c)
        {
            this.num1 = a1;
            this.num2 = b2;
            this.res = this.num1 + this.num2;
            this.count = c;
        }

        public void CountFibonacci()
        {
            if (this.count > 1)
            {
                this.num2 = this.num1;
                this.num1 = this.res;
                this.res += this.num2;
                this.count--;
                CountFibonacci();
            }
        }
    }

    class Factorial
    {
        public int num;
        public int res;

        public Factorial(int n)
        {
            this.num = n;
            this.res = 1;
        }

        public void CountFactorial()
        {
            if (this.num > 1)
            {
                this.res *= this.num;
                this.num--;
                CountFactorial();
            }
        }
    }

    class Power
    {
        public double baseNum;
        public int exponent;
        public double res;

        public Power(double a, int n)
        {
            this.baseNum = a;
            this.exponent = n;
            this.res = 1;
        }

        public void CountPower()
        {
            if (this.exponent > 0)
            {
                this.res *= this.baseNum;
                this.exponent--;
                CountPower();
            }
            else if (this.exponent < 0)
            {
                this.res /= this.baseNum;
                this.exponent++;
                CountPower();
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Fibonacci fb = new Fibonacci(1, 1, 9);
            fb.CountFibonacci();
            Console.WriteLine("{0}", fb.res);

            Factorial fac = new Factorial(5);
            fac.CountFactorial();
            Console.WriteLine("Faktoriális: {0}", fac.res);

            Power p1 = new Power(2, 5);
            p1.CountPower();
            Console.WriteLine("2^5 = {0}", p1.res);

            Power p2 = new Power(2, -3);
            p2.CountPower();
            Console.WriteLine("2^-3 = {0}", p2.res);

            Power p3 = new Power(5, 0);
            p3.CountPower();
            Console.WriteLine("5^0 = {0}", p3.res);

            Console.ReadKey();
        }
    }
}
