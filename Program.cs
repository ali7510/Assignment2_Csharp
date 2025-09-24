using System.Threading.Channels;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Route_S4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Problem1
            //int.TryParse(Console.ReadLine(), out int num);
            //if(num%3==0 && num % 4 == 0)
            //{
            //    Console.WriteLine("YES");
            //}
            //else
            //{
            //    Console.WriteLine("NO");
            //}
            #endregion

            #region Problem2
            //int.TryParse(Console.ReadLine(), out int n);
            //if (n < 0)
            //{
            //    Console.WriteLine("Negative");
            //}
            //else
            //{
            //    Console.WriteLine("Positive");
            //} 
            #endregion

            #region Problem3
            //int.TryParse(Console.ReadLine(), out int n1);
            //int.TryParse(Console.ReadLine(), out int n2);
            //int.TryParse(Console.ReadLine(), out int n3);
            //int[] arr = { n1, n2, n3 };
            //Console.WriteLine($"Max element: {arr.Max()}");
            //Console.WriteLine($"Min element: {arr.Min()}");
            #endregion

            #region Problem4
            //int.TryParse(Console.ReadLine(), out int n);
            //if(n % 2 == 0)
            //{
            //    Console.WriteLine("Even");
            //}
            //else
            //{
            //    Console.WriteLine("Odd");
            //}
            #endregion

            #region Problem5
            //char.TryParse(Console.ReadLine().ToLower(), out char x);
            //char[] vowels = {'a', 'e', 'i', 'o', 'u' };
            //if (vowels.Contains(x))
            //{
            //    Console.WriteLine("Vowel");
            //}
            //else
            //{
            //    Console.WriteLine("Consonant");
            //}
            #endregion

            #region Problem6
            //int.TryParse(Console.ReadLine(), out int n);
            //for(int i = 1; i <= n; i++)
            //{
            //    Console.WriteLine(i);
            //}
            #endregion

            #region Problem7
            //int.TryParse(Console.ReadLine(), out int n);
            //for(int i = 1; i <= 12; i++)
            //{
            //    Console.WriteLine(i*n);
            //}
            #endregion

            #region Problem8
            //int.TryParse(Console.ReadLine(), out int n);
            //for(int i = 1; i <= n; i++)
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //    }
            //}
            #endregion

            #region Problem9
            //int.TryParse(Console.ReadLine(), out int n);
            //int.TryParse(Console.ReadLine(), out int y);
            //Console.WriteLine(Math.Pow(n, y));

            // another way (not using Math library
            //int sum = n;
            //for(int i = 1; i < y; i++)
            //{
            //    sum*=n;
            //}
            //Console.WriteLine(sum);
            #endregion

            #region Problem10
            //Console.Write("Enter marks of five subjects: ");
            //float[] marks = new float[5];
            //for(int i = 0; i < 5; i++)
            //{
            //    float num = float.Parse(Console.ReadLine());
            //    marks[i] = num;
            //}
            //double total = marks.Sum();
            //double average = total/5;
            //double percentage = (total / 500) * 100;
            //Console.WriteLine($"Total: {total}");
            //Console.WriteLine($"average: {average}");
            //Console.WriteLine($"percentage: {percentage}");
            #endregion

            #region Problem11
            //Console.Write("month number: ");
            //int.TryParse(Console.ReadLine(), out int month);
            //switch (month)
            //{
            //    case 1:
            //    case 3:
            //    case 5:
            //    case 7:
            //    case 8:
            //    case 10:
            //    case 12:
            //        Console.WriteLine("Days in month: 31");
            //        break;
            //    case 2:
            //        Console.WriteLine("Days in month: 29");
            //        break;
            //    case 4:
            //    case 6:
            //    case 9:
            //    case 11:
            //        Console.WriteLine("Days in month: 30");
            //        break;
            //    default:
            //        Console.WriteLine("invalid month number!");
            //        break;
            //}
            #endregion

            #region Problem12
            //Console.WriteLine("======= Simple Calculator =======");
            //Console.Write("Enter the first number: ");
            //int.TryParse(Console.ReadLine(), out int num1);
            //Console.Write("Enter the second number: ");
            //int.TryParse(Console.ReadLine(), out int num2);
            //Console.Write("Enter an operator (+, -, *, /): ");
            //char.TryParse(Console.ReadLine(), out char op);
            //switch (op)
            //{
            //    case '+':
            //        Console.WriteLine($"{num1} + {num2} = {num1 + num2}");
            //        break;
            //    case '-':
            //        Console.WriteLine($"{num1} - {num2} = {num1 - num2}");
            //        break;
            //    case '*':
            //        Console.WriteLine($"{num1} * {num2} = {num1 * num2}");
            //        break;
            //    case '/':
            //        if (num2 != 0)
            //        {
            //            Console.WriteLine($"{num1} / {num2} = {(float)num1 / num2}");
            //        }
            //        else
            //        {
            //            Console.WriteLine("Error: Division by zero is not allowed.");
            //        }
            //        break;
            //    default:
            //        Console.WriteLine("Invalid operator. Please use one of +, -, *, /");
            //        break;
            //}
            #endregion

            #region Problem13
            //char[] str = Console.ReadLine().ToArray();
            //char[] reveresed = str.Reverse().ToArray();
            //string rev = reveresed.ToString();
            //Console.WriteLine(reveresed);
            #endregion

            #region Problem14
            //int.TryParse(Console.ReadLine(), out int n);
            //char[] nums = n.ToString().ToArray();
            //Array.Reverse(nums);
            //int newNum = int.Parse(nums);
            //Console.WriteLine(newNum);
            #endregion

            #region Problem15
            //int.TryParse(Console.ReadLine(), out int first);
            //int.TryParse(Console.ReadLine(), out int last);
            //List<int> primes = new List<int>();
            //for (int i = first; i <= last; i++)
            //{
            //    bool isPrime = true;
            //    for (int j = 2; j <= Math.Sqrt(i); j++)
            //    {
            //        if (i % j == 0)
            //        {
            //            isPrime = false;
            //            break;
            //        }
            //    }
            //    if (isPrime)
            //    {
            //        primes.Add(i);
            //    }
            //}
            //foreach (int prime in primes)
            //{
            //    Console.Write($"{prime} ");
            //}
            #endregion

            #region Problem16
            //int.TryParse(Console.ReadLine(), out int num);
            //string binary = Convert.ToString(num, 2);
            //Console.WriteLine(binary);
            #endregion

            #region Problem17
            //Console.WriteLine("Enter 3 points of (x, y)");
            //List<float> points = new List<float>();

            //for (int i = 1; i <= 3; i++)
            //{
            //    Console.WriteLine($"Enter the x y of point number {i}");
            //    float.TryParse(Console.ReadLine(), out float x);
            //    float.TryParse(Console.ReadLine(), out float y);
            //    points.Add(x);
            //    points.Add(y);
            //}
            //float horizontal = points[0] + points[2] + points[4];
            //float vertical = points[1] + points[3] + points[5];
            //if (horizontal / vertical == 1)
            //{
            //    Console.WriteLine("These 3 points lie on a single straight line");
            //}
            //else
            //{
            //    Console.WriteLine("NOT A STRAIGHT LINE");
            //}
            #endregion

            #region Problem18
            //float.TryParse(Console.ReadLine(), out float duration);
            //switch(duration)
            //{
            //    case float val when (val >= 2 && val < 3):
            //        Console.WriteLine("Highly Efficient!");
            //        break;
            //    case float val when (val >= 3 && val < 4):
            //        Console.WriteLine("Increase your speed!");
            //        break;
            //    case float val when (val >= 4 && val < 5):
            //        Console.WriteLine("U have a training to enhance your speed!");
            //        break;
            //    case float val when (val >= 5):
            //        Console.WriteLine("Leave the company!");
            //        break;
            //    default:
            //        Console.WriteLine("Invalid duration!");
            //        break;
            //}
            #endregion

            #region Problem19
            //int.TryParse(Console.ReadLine(), out int n);
            //for(int i = 0; i < n; i++)
            //{
            //    for (int j = 0; j < n; j++)
            //    {
            //        if (i == j)
            //        {
            //            Console.Write("1 |");
            //        }
            //        else
            //        {
            //            Console.Write("0 |");
            //        }
            //    }
            //    Console.WriteLine();
            //}
            #endregion

            #region Problem20
            //double[] nums = new double[5];
            //for(int i = 0; i < 5; i++)
            //{
            //    double.TryParse(Console.ReadLine(), out double num);
            //    nums[i] = num;
            //}
            //double sum = nums.Sum();
            //Console.WriteLine(sum);
            #endregion

            #region Problem21
            //int[] arr1 = { 7, 3, 5, 3 };
            //int[] arr2 = { 3, 1, 4, 2 };
            //int[] result = new int[arr1.Length+arr2.Length];
            //result = arr1.Concat(arr2).ToArray();
            //Array.Sort(result);
            //foreach(int i in result)
            //{
            //    Console.Write($"{i}, ");
            //}
            #endregion

            #region Problem22
            //int[] arr = { 1, 2, 4, 2, 4, 6, 3, 1, 4, 7, 3, 2, 4, 6, 4, 2, 3, 5 };
            //int[] distinct = arr.Distinct().ToArray();
            //int[] count = new int[distinct.Length];
            //for (int i = 0; i < distinct.Length; i++)
            //{
            //    int sum = 0;
            //    for (int j = 0; j < arr.Length; j++)
            //    {
            //        if (distinct[i] == arr[j])
            //        {
            //            sum++;
            //        }
            //        count[i] = sum;
            //    }
            //}
            //for (int i = 0; i < distinct.Length; i++)
            //{
            //    Console.WriteLine($"{distinct[i]}: {count[i]} times");
            //}
            #endregion

            #region Problem23
            //int[] arr = { 4, 7, 2, 1, 9, 5, 0, 8 };
            //Console.WriteLine($"Max = {arr.Max()}, Min = {arr.Min()}");
            #endregion

            #region Problem24
            //int[] arr = { 1, 10, 8, 3, 2, 0, 6, 4, 7, 9, 5 };
            //Array.Sort(arr);
            //Console.WriteLine($"Second largest number is: {arr[arr.Length - 2]}");
            #endregion

            #region Problem25
            //int[] arr = new int[12];
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    int.TryParse(Console.ReadLine(), out int num);
            //    arr[i] = num;
            //}
            //int[] distinct = arr.Distinct().ToArray();
            //Array.Sort(distinct);
            //List<int> distances = new List<int>();
            //for (int i = 0; i< distinct.Length; i++)
            //{
            //    int distance = Array.IndexOf(arr , distinct[i]);
            //    int intermediate = distance;
            //    for(int j = distance; j < arr.Length; j++)
            //    {
            //        if (arr[j] == arr[distance])
            //        {
            //            intermediate = j;
            //        }
            //    }
            //    int diff = intermediate - distance;
            //    distances.Add(diff-1);
            //}
            //int win_index = distances.IndexOf(distances.Max());
            //Console.WriteLine($"The max distances is {distances.Max()} for number {distinct[win_index]}");
            #endregion

            #region Problem26
            //string str = Console.ReadLine();
            //string[] words = str.Split(' ').ToArray();
            //for(int i = words.Length-1; i >= 0; i--)
            //{
            //    Console.Write(words[i] + " ");
            //}
            #endregion

            #region Problem27
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //Array.Reverse(arr);
            //foreach (int i in arr)
            //{
            //    Console.Write(i + " ");
            //}
            #endregion


        }
    }
}
