using System;
using System.Diagnostics.Metrics;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task_ADV01
{
    internal class Program
    {
        static void Main(string[] args)
        {
        #region question1
        //The Bubble Sort algorithm has a time complexity of O(n^2) in its worst and average cases, which makes it inefficient for large datasets. How we can optimize the Bubble Sort algorithm
        //And implement the code of this optimized bubble sort algorithm
        //answer:
        //We stop the loop if no swapping occurs in any round(pass) because this means that the array is now sorted, and there is no need to continue the remaining rounds
        //optimized code:
        /*static void OptimizedBubbleSort(int[] arr)
        {
            int n = arr.Length;
            bool swapped;
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }
                if (!swapped)
                    break;
            }
        }*/
        #endregion


        #region question2
        //create a generic Range<T> class that represents a range of values from a minimum value to a maximum value.The range should support basic operations such as checking if a value is within the range and determining the length of the range.
        //Requirements:
        #region requirement 1
        //1-Create a generic class named Range<T> where T represents the type of values.

        /*public class Range<T> where T : IComparable<T>
        {
        public T Min { get; private set; }
        public T Max { get; private set; }
        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Min must less or equal Max");

            Min = min;
            Max = max;
        }*/
        #endregion

        #region requirement 2
        //Implement a constructor that takes the minimum and maximum values to define the range.
        //public bool IsInRange(T value)
        //{
        //   return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        //}

        #endregion

        #region requirement 3
        //Implement a method IsInRange(T value) that returns true if the given value is within the range, otherwise false.
        //public dynamic Length()
        //{
        //   dynamic max = Max;
        //   dynamic min = Min;
        //   return max - min;
        //}

        #endregion

        #region requirement 4
        //Implement a method Length() that returns the length of the range(the difference between the maximum and minimum values).
        //static void Main()
        //{
        //    var intRange = new Range<int>(10, 20);
        //    Console.WriteLine($"Is 15 in range: {intRange.IsInRange(15)}"); 
        //    Console.WriteLine($"Length: {intRange.Length()}");               

        //    var doubleRange = new Range<double>(1.5, 4.2);
        //    Console.WriteLine($"Is 3.1 in range: {doubleRange.IsInRange(3.1)}");
        //    Console.WriteLine($"Length: {doubleRange.Length()}");               
        //}
        #endregion
        


        #endregion

        }
}
}
