using static System.Formats.Asn1.AsnWriter;
using static System.Net.Mime.MediaTypeNames;

namespace HM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("2");
            for (int i = 0; i < 20; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
            Console.WriteLine("q2");
            int num1 = 0;
            int num2 = 1;
            int num3;
            for (int i = 0; i < 15; i++)
            {
                Console.WriteLine(num1);
                num3 = num1 + num2;
                num1 = num2;
                num2 = num3;
            }
            //q3
                Console.WriteLine("q3");
                int number = 2;
                int power = 1;
                for (int i = 0; i < 10; i++)
                {
                    Console.WriteLine(power);
                    power *= number;


                }
                Console.WriteLine("q4");

            int[] numbers = new int[10] { 12, 14, 13, 43, 65, 34, 87, 45, 54, 90 };
                int bigger = 0;
                for (int i = 0; i < numbers.Length; i++)
                {
                    if (numbers[i] > bigger)
                    {
                        bigger = numbers[i];
                    }
                }
                Console.WriteLine(bigger);

                Console.WriteLine("q5");
                string elem = "*";

                for (int i = 0; i < 5; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        Console.Write(elem);
                    }
                    Console.WriteLine();
                }
                Console.WriteLine("q6");
                Console.WriteLine("enter a number to check if its a prime number");
                int prime = int.Parse(Console.ReadLine());

                bool isprime = true;
                if (prime < 1)
                {
                    isprime = false;
                }
                else
                {
                    for (int i = 2; i < prime; i++)
                    {
                        if (prime % i == 0)
                        {
                            isprime = false;
                            break;
                        }
                    }
                }
                if (isprime == true)
                {
                    Console.WriteLine("the number is prime");
                }
                else
                {
                    Console.WriteLine("the number is not prime");
                }


                Console.WriteLine("q7");
                
                Console.WriteLine("Enter a number");
                int number1 = int.Parse(Console.ReadLine());

                Console.WriteLine("Enter a number");
                int number2 = int.Parse(Console.ReadLine());

                int summ = number1 + number2;

                Console.WriteLine($"the total is {summ}");

                Console.WriteLine("q8");
              
                Console.WriteLine("Enter a string to reverse");
                string sent = Console.ReadLine();

                string reve = "";

                for (int i = sent.Length - 1; i >= 0; i--)
                {
                    reve += sent[i];
                }
                Console.WriteLine(reve);

                Console.WriteLine("q9");
                Console.WriteLine("Enter a sentens");
                string vowels = Console.ReadLine();

                int counter = 0;

                for (int i = 0; i < vowels.Length; i++)
                {
                    char cha = vowels[i];
                    if (cha == 'a' || cha == 'e' || cha == 'i' || cha == 'o' || cha == 'u' || cha == 'y')
                    {
                        counter++;
                    }
                }
                Console.WriteLine("number of vowels :" + counter);

                Console.WriteLine("q10");
                int sum2 = 0;

                for (int i = 1; i <= 100; i++)
                {
                    if (i % 2 == 0)
                    {
                        sum2 += i;
                    }
                }
                Console.WriteLine(sum2);

                Console.WriteLine("q11");

                Console.WriteLine("enter a number");
                int numberr = int.Parse(Console.ReadLine());
                int totalofproduct = 1;

                for (int i = numberr; i >= 0; i--)
                {
                    totalofproduct *= i;
                }
                Console.WriteLine(totalofproduct);


                Console.WriteLine("q12");

                int[] array = new int[5] { 2, 3, 5, 1, 8 };
                int[] ascen_array = new int[5];

                for (int i = 0; i < array.Length - 1; i++)
                {
                    for (int j = 0; j < array.Length - 1 - i; j++)
                    {
                        if (array[j] > array[j + 1])
                        {
                            int temp = array[j];
                            array[j] = array[j + 1];
                            array[j + 1] = temp;
                        }
                    }
                }
                foreach (int i in array)
                {
                    Console.WriteLine(i + " ");
                }

            }
        }
    }

