using System;

namespace Interfaces
{
    interface IOutput
    {
        void Show();
        void Show(string info);
    }

    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }

    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }

    class MyArr : IOutput, IMath, ISort
    {
        private int[] numbers;

        public MyArr(int[] numbers)
        {
            this.numbers = numbers;
        }

        public void Show()
        {
            foreach (int item in numbers)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        public void Show(string info)
        {
            Console.WriteLine(info);

            foreach (int item in numbers)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        public int Max()
        {
            int max = numbers[0];

            foreach (int item in numbers)
            {
                if (item > max)
                    max = item;
            }

            return max;
        }

        public int Min()
        {
            int min = numbers[0];

            foreach (int item in numbers)
            {
                if (item < min)
                    min = item;
            }

            return min;
        }

        public float Avg()
        {
            int sum = 0;

            foreach (int item in numbers)
            {
                sum += item;
            }

            return (float)sum / numbers.Length;
        }

        public bool Search(int valueToSearch)
        {
            foreach (int item in numbers)
            {
                if (item == valueToSearch)
                    return true;
            }

            return false;
        }

        public void SortAsc()
        {
            Array.Sort(numbers);
        }

        public void SortDesc()
        {
            Array.Sort(numbers);
            Array.Reverse(numbers);
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 5, 1, 9, 3, 7, 2 };

            MyArr arr = new MyArr(nums);

            Console.WriteLine("----- IOutput ------");
            arr.Show();
            arr.Show("Array elements :");

            Console.WriteLine("\n----- IMath ------");
            Console.WriteLine($"Max : {arr.Max()}");
            Console.WriteLine($"Min : {arr.Min()}");
            Console.WriteLine($"Average  : {arr.Avg()}");
            Console.WriteLine($"Search 7 : {arr.Search(7)}");
            Console.WriteLine($"Search 100 : {arr.Search(100)}");

            Console.WriteLine("\n----- ISort ------");

            arr.SortAsc();
            arr.Show("Ascending :");

            arr.SortDesc();
            arr.Show("Descending :");

            arr.SortByParam(true);
            arr.Show("SortByParam(true) :");

            arr.SortByParam(false);
            arr.Show("SortByParam(false) :");

            Console.ReadKey();
        }
    }
}