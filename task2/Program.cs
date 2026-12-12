using System.Runtime.InteropServices.Marshalling;
using System.Transactions;

namespace task2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<int> numbers = new List<int>();




            do
            {
                Console.WriteLine("Menu Options :");
                Console.WriteLine("P - Print Numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - Find a number in the list");
                Console.WriteLine("C - Clear the list");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice : ");
                char ch = Convert.ToChar(Console.ReadLine());


                if (ch == 'P' || ch == 'p')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - the list is empty");

                    }
                    else
                    {
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.Write("[");
                            Console.Write(numbers[i]);
                            Console.Write("]");
                        }
                    }


                }


                else if (ch == 'A' || ch == 'a')
                {
                    Console.Write("Enter an inger to add : ");
                    int num = Convert.ToInt32(Console.ReadLine());


                    numbers.Add(num);
                    Console.WriteLine($"{num} added");


                }


                else if (ch == 'M' || ch == 'm')
                {
                    double sum = 0;
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - The list is empty");


                    }
                    else
                    {
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            sum += numbers[i];
                        }
                        double mean = sum / numbers.Count;
                        Console.WriteLine($"Mean : {mean}");
                    }



                }


                else if (ch == 'S' || ch == 's')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - The list is empty");
                    }
                    else
                    {
                        int smallest = numbers[0];
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                            {
                                smallest = numbers[i];
                            }

                        }
                        Console.WriteLine($"The smallest number is {smallest}");
                    }



                }


                else if (ch == 'L' || ch == 'l')
                {
                    if (numbers.Count == 0)
                    {

                        Console.WriteLine("[] - The list is empty");
                    }
                    else
                    {
                        int largest = numbers[0];
                        for (int i = 0; i < numbers.Count; i++)
                        {
                            if (numbers[i] > largest)
                            {
                                largest = numbers[i];
                            }
                        }
                        Console.WriteLine($"The largest number is {largest}");
                    }


                }

                else if (ch == 'f' || ch == 'F')
                {
                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - The list is empty");
                    }
                    else
                    {
                        Console.Write("Enter a number to find :");
                        int find = Convert.ToInt32(Console.ReadLine());
                        if (numbers.Contains(find))
                        {
                            Console.WriteLine($"{find} found at index {numbers.IndexOf(find)}");
                        }
                        else
                        {
                            Console.WriteLine($"{find} is not in the list");
                        }
                    }



                }

                else if (ch == 'c' || ch == 'C')
                {
                    numbers.Clear();
                    Console.WriteLine("List cleared.");
                }



                else if (ch == 'q' || ch == 'Q')
                {
                    break;
                }


                Console.WriteLine("");

            } while (true);









        }
    }




}
