//using System;
//using System.Reflection.Metadata.Ecma335;

//namespace Demo173
//{

//    public class Display<T>
//    {
//        public static void Show(T[] arr)
//        {
//            foreach (T t in arr)
//            {
//                Console.WriteLine(t);
//            }
//        }


//        // public static void Show1(T[] arr)
//        //{
//        //    foreach (T item in arr)
//        //    {
//        //        Console.WriteLine(item);
//        //    }
//        //}

//    //public class Program
//    //{
//        //public static void DisplayAges(int[] ages)
//        //{
//        //    Console.WriteLine("Ages in the array are:");
//        //    for (int i = 0; i < ages.Length; i++)
//        //    {
//        //        Console.WriteLine(ages[i]);
//        //    }
//        //}

//        //public static void UI(ref int[] ages) {
//        //    for (int i = 0; i < ages.Length; i++)
//        //    {
//        //        Console.WriteLine($"Enter age for arr[{i}]:");
//        //        a[i] = int.Parse(Console.ReadLine());
//        //    }
//              //}
//        public static void Main(string[]args)
//        {
//            //int[] ages = { 12, 15, 18, 20, 25, 30, 35, 40, 45, 50 };
//            //int[] arr;
//            //arr = new int[5];

//            int[] ages = {1,5,6,7,6};

//            Display<int>.Show(ages);








//        }


//        //string[] names = new string[5] { "pooja", "ram", "sita", "gita", "laxman" };
//        //areay declaration and creation
//        //names ={ "pooja", "ram", "sita", "gita", "laxman" };
//        //its not correct way to declare and initialize an array

//        //int[] numbers = new int[5] { 1, 3, 5, 7, 9 };

//        //arr[0]= int.Parse(Console.ReadLine());
//        //arr[1]= 15;
//        //arr[2]= 18;
//        //arr[3]= 20;
//        //arr[4]= 25;


//        // user input for array elements

//        //DisplayAges(arr);


//    }
//}
//================================================================================================================================================
//================================================================================================================================================
//================================================================================================================================================


using System;

class Program
{
    public static void Main(String[] args)
    {
        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //Console.WriteLine("Elements of the array are:");
        //foreach (int num in arr)
        //{
        //    Console.WriteLine(num);
        //}

        //================================================================
        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        //int sum = 0;
        //foreach (int num in arr)
        //{
        //    sum += num;

        //}
        //Console.WriteLine("Sum of Array is:" + sum);
        //================================================================

        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

        //int max = arr[0];
        //int min = arr[0];

        //foreach(int num in arr)
        //{
        //    if (num > max)
        //    {
        //        max = num;
        //    }
        //    if (num < min)
        //    {
        //        min = num;
        //    }
        //}
        //Console.WriteLine("Maximum value in the array is: " + max);
        //Console.WriteLine("Minimum value in the array is: " + min);
        //================================================================

        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
        //int evenCount = 0;
        //int oddCount = 0;
        //foreach(int num in arr)
        //{
        //    if (num % 2 == 0)
        //    {
        //        evenCount++;
        //    }
        //    else
        //    {
        //        oddCount++;
        //    }

        //}
        //Console.WriteLine("Total even numbers: " + evenCount);
        //Console.WriteLine("Total odd numbers: " + oddCount);
        //=========================================================


        //Reverse Order
        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //Console.WriteLine("Array elements in reverse order:");
        //for (int i = arr.Length - 1; i >= 0; i--)
        //{
        //    Console.WriteLine(arr[i]);
        //}
        //Console.WriteLine("");
        //===============================================================


        //Sorting Array in Ascending Order
        //int[]arr = { 11, 2, 31, 44, 5, 6, 7, 8, 9, 10 };
        //var res = arr.OrderBy(e => e);
        //Console.WriteLine("Array elements in ascending order:");
        //foreach (var item in res)
        //{
        //    Console.WriteLine(item);
        //}
        //==================================================================

        //Second Largest Element
        //int[] arr = { 11, 2, 31, 44, 5, 6, 7, 8, 9, 10 };

        //int secondLargest = arr
        //    .OrderByDescending(e => e)
        //    .Distinct()
        //    .Skip(1)
        //    .First();
        //Console.WriteLine("Second largest element in the array is: " + secondLargest);
        //==========================================================

        //Find Duplicates

        //int[] arr = { 1, 2, 3, 4, 5, 3, 6, 7, 8, 2, 9, 10 };

        //int[]uniqueArr=arr.Distinct().ToArray();

        //Console.WriteLine("After removing duplicates, the array elements are:");
        //foreach(int num in uniqueArr)
        //{
        //    Console.WriteLine(num+"");
        //}

        //===============================================================


        //Merged Two array
        //int[] arr1 = { 1, 2, 3, 4, 5 };
        //int[] arrr2 = {2,4,5,6};

        //int[]merged=arr1.Concat(arrr2).ToArray();
        //Console.WriteLine("Merged array elements are:");
        //foreach(int num in merged)
        //{
        //    Console.WriteLine(num + "");
        //}
        //int[] uniqueArr = merged.Distinct().ToArray();

        //Console.WriteLine("After removing duplicates, the array elements are:");
        //foreach (int num in uniqueArr)
        //{
        //    Console.WriteLine(num + "");
        //}

        //==============================================================

        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //var res = arr.Where(e => e % 2 == 0).ToArray();
        //Console.WriteLine("Even numbers in the array are:");
        //foreach (int i in res)
        //{
        //    Console.WriteLine(i+"");
        //}

        //============================================================


        //Greater than 50
        //int[] arr = {23,35,50,55,60, 75, 80, 90 };
        //var res=arr.Where(e=>e>50).ToArray();
        //Console.WriteLine("Numbers Greater than 50 in the array are:");
        //foreach(int i in res)
        //{
        //    Console.WriteLine(i + "");
        //}
        //====================================================================


        //sum and avg of numbers
        //int[]arr = { 23, 35, 50, 55, 60, 75, 80, 90 };
        //int sum = arr.Where(a => a % 2 == 0).Sum();
        //Console.WriteLine("Sum of even numbers in the array is: " + sum);
        //double avg = arr.Average();
        //Console.WriteLine($"Average age is: {avg}");
        //====================================================================

        //Min and Max
        //int[] elements = { 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, };
        //int Min= elements.Min();
        //Console.WriteLine("Minimum element in the array is: " + Min);
        //int Max = elements.Max();
        //Console.WriteLine("Maximum element in the array is: " + Max);

        //====================================================================


        //Descending
        //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //var res=arr.OrderByDescending(e => e);
        //Console.WriteLine("Array elements in descending order:");
        //foreach (var item in res)
        //{
        //    Console.WriteLine(item);
        //}
        //===================================================================

        //Remove Duplicates elements

        //int[] elements = { 1, 2, 3, 4, 5, 3, 6, 7, 8, 2, 9, 10 };
        //Console.WriteLine("Array elements before removing duplicates:");
        //Console.WriteLine(string.Join(", ", elements));
        //var res=elements.Distinct().ToArray();
        //Console.WriteLine("Array elements after removing duplicates:");
        //foreach (var item in res)
        //{
        //    Console.WriteLine(item);
        //}
        //====================================================================

        int[] arr = { 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23 };
        var res = arr.First(e => e>15);
        Console.WriteLine("First element greater than 15 is: " + res);
















    }
}



