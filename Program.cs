using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Task1()
        {
            Console.Write("Enter your score: ");
            int score = int.Parse(Console.ReadLine());
            if (score >= 90)
                Console.WriteLine("Grade : A");
            else if (score < 90 & score >= 80)
                Console.WriteLine("Grade : B");
            else if (score < 80 & score >= 70)
                Console.WriteLine("Grade : C");
            else if (score < 70)
                Console.WriteLine("Try again");
            else if (score < 0 | score > 100)
                Console.WriteLine("Invalid score");


        }
        static void Task2p1() 
        {
            Console.Write("Enter day number : ");
            int day = int.Parse(Console.ReadLine());
            switch (day) 
            {
                case 1:
                    Console.WriteLine("Saturday (Weekend)");
                    break;
                case 2:
                    Console.WriteLine("Sunday");
                    break;
                case 3:
                    Console.WriteLine("Monday");
                    break;
                case 4:
                    Console.WriteLine("Tuesday");
                    break;
                case 5:
                    Console.WriteLine("Wednesday");
                    break;
                case 6:
                    Console.WriteLine("Thrusday");
                    break;
                case 7:
                    Console.WriteLine("Friday (Weekend)");
                    break;
                default:
                    Console.WriteLine("Invalid day");
                    break;

            }
        }
        static void Task2p2() 
        {
            Console.Write("Enter day number : ");
            int day = int.Parse(Console.ReadLine());
            string dayname = day switch
            {
                1 => "Saturday(Weekend)",
                2 => "Sunday",
                3 => "Monday",
                4 => "Tuesday",
                5 => "Wednesday",
                6 => "Thursday",
                7 => "Friday (Weekend)",
                _ => "Invalid day"
            };
            Console.WriteLine(dayname);
        }
        static void Task3()
        {
            Console.Write("Enter a number : ");
            int number = int.Parse(Console.ReadLine());
            for (int i = 1; i <= 12; i++)
            {
                int result = number * i;
                Console.WriteLine("{0} * {1} ={2}",number, i,result);
            }
        }
        static void Task4()
        {
            int sum = 0;
            int count = 0;
            int number = 1;

            while (true)
            {
                Console.Write("Enter a number (0 to stop): ");
                string input = Console.ReadLine();

                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("Not a number, try again.");
                    continue;
                }

                if (number == 0)
                {
                    Console.WriteLine($"Sum = {sum}, Count = {count}");
                    break;
                }

                sum += number;
                count++;
            }
        }
        static void Task5()
        {
            string[] students = { "Ali", "Sara", "Omar", "Laila", "Mona" };
            foreach(string name in students)
            {
                if (name == "Sara")
                {
                    continue;
                }
                else if (name == "Laila")
                {
                    break;
                }
                else
                {
                    Console.WriteLine(name);
                }
            }
        }
        static bool IsEven(int n)
        {
 
            if (n % 2 == 0)
            {
                Console.Write("is even");
                return true;
            }
            else
            {
                Console.Write("is odd");
                return false;

            }
        }
        static int Max(int a, int b)
        {
            if (a > b)
            {
                Console.Write("a is the max");
                return a;
            }
            else if (b > a)
            {
                Console.Write("b is the max");
                return b;
            }
            else
            {
                Console.Write("a equal b");
                return a;
            }
        }
        static void PrintLine(string text)
        {
            Console.WriteLine(text);
            int n = text.Length;
            for(int i = 0; i < n; i++)
            {
                Console.Write("_");
            }
        }
        static void Calculate() 
        {
            Console.Write("Enter first number : ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Enter second number : ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Enter operator (+ - * /): ");
            double op = char.Parse(Console.ReadLine());
            double result = 0;
            switch (op) 
            {
                case '+':
                    result = a + b;
                    break;
                case '-':
                    result = a - b;
                    break;
                case '*':
                    result = a * b;
                    break;
                case '/':
                    if (b == 0)
                    {
                        Console.WriteLine("can not divide by zero");
                        break;
                    }
                    else
                    {
                        result = a / b;
                        break;
                    }
            }
            Console.Write("result = {0}",result);
                
        }
        static void PrintInvoice(string customer="judy", double amount=100, double taxRate =0.14, bool showTax = true) 
        {
            double tax = taxRate * 100;
            double total = amount + tax;
            if (showTax) 
            {
                Console.WriteLine("Customer: {0} | Amount: {1} | Tax({2}%): {2} | Total:{3}", customer, amount,tax,total);
            }
            else
            {
                Console.WriteLine("Customer: {0} | Amount: {1} |  Total:{2}", customer, amount,  total);
            }
            
        }
        static double Area(double radius)
        {
            double area = 3.14 * (radius * radius);
            return area;
        }
        static double Area(double width, double height)
        {
            double area = width * height;
            return area;
        }
        static double Area(double a, double b, double c)
        {
            double s = (a + b + c )/2;
            double area= Math.Sqrt(s * (s - a) * (s - b) * (s - c));
            return area;
        }
        static int ReadNumber()
        {
            Console.Write("GUESS THE NUMBER : ");
            int a = int.Parse(Console.ReadLine());
            return a;

        }
        static void Guessnum()
        {
            int attempts = 0;
            int num = new Random().Next(1, 101);
            while (true)
            {
                int a=ReadNumber();
                if (a > num)
                {
                    Console.WriteLine("Too High");
                    attempts += 1;
                }
                else if(a<num)
                {
                    Console.WriteLine("Too Low");
                    attempts +=1;
                }
                else
                {
                    attempts += 1;
                    Console.WriteLine("attempts : {0} number = {1}", attempts, num);
                    break;
                }
            }
        }
        static void FizzBuzz()
        {
            for (int i = 1; i <= 100; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("FizzBuzz");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Fizz");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("Buzz");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }
        }
        static int Sum(int max)
        {
            int total = 0;
            //i<max
            for (int i = 1; i <= max; i++)
            {

                //total = +i;
                total += i;
            }
            //return 
            return total;
        }




       
        static void Main(string[] args)
        {
            Console.WriteLine("=== Task 1: Grade Calculator ===");
            Task1();

            Console.WriteLine("\n=== Task 2: Day of the Week ===");
            Task2p1();
            Task2p2();

            Console.WriteLine("\n=== Task 3: Multiplication Table ===");
            Task3();

            Console.WriteLine("\n=== Task 4: Sum Until Zero ===");
            Task4();

            Console.WriteLine("\n=== Task 5: Student Names ===");
            Task5();

            Console.WriteLine("\n=== Task 6: Helper Methods ===");
            Console.WriteLine($"IsEven(4): {IsEven(4)}");
            Console.WriteLine($"Max(10, 25): {Max(10, 25)}");
            PrintLine("Hello");
            Console.WriteLine();

            Console.WriteLine("\n=== Task 7: Calculator ===");
            Calculate();

            Console.WriteLine("\n=== Task 8: Invoice ===");
            // 1. With the default values
            PrintInvoice("Ali", 100);
            // 2. Changing only taxRate
            PrintInvoice("Ali", 100, 0.20);
            // 3. With a named argument: showTax: false
            PrintInvoice("Ali", 100, showTax: false);
            // 4. With all arguments named, in a different order
            PrintInvoice(showTax: true, amount: 250, taxRate: 0.10, customer: "Sara");

            Console.WriteLine("\n=== Task 9: Area ===");
            Console.WriteLine($"Circle (r = 3): {Area(3):F2}");
            Console.WriteLine($"Rectangle (4 x 5): {Area(4, 5):F2}");
            Console.WriteLine($"Triangle (3, 4, 5): {Area(3, 4, 5):F2}");

            Console.WriteLine("\n=== Task 10: Find the Bugs ===");
            Console.WriteLine($"Sum(5): {Sum(5)}");

            Console.WriteLine("\n=== Bonus 1: Guess the Number ===");
            Guessnum();

            Console.WriteLine("\n=== Bonus 2: FizzBuzz ===");
            FizzBuzz();
        }
    }
}
