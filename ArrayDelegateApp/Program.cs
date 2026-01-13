namespace ArrayDelegateApp
{
    internal class Program
    {
        public delegate int[] ArrayOperation(int[] arr);
        static void Main(string[] args)
        {
            ArrayProcessor processor = new ArrayProcessor();
            ArrayOperation operation;

            Console.Write("Enter number of elements: ");
            int n = int.Parse(Console.ReadLine());

            int[] numbers = new int[n];
            Console.WriteLine("Enter array elements:");
            for (int i = 0; i < n; i++)
            {
                numbers[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("\nChoose Operation:");
            Console.WriteLine("1. Sort Array");
            Console.WriteLine("2. Reverse Array");
            Console.Write("Enter choice: ");
            int choice = int.Parse(Console.ReadLine());

            if (choice == 1)
                operation = processor.SortArray;
            else
                operation = processor.ReverseArray;

            int[] result = operation(numbers);

            Console.WriteLine("\nResulting Array:");
            foreach (int num in result)
                Console.Write(num + " ");

            Console.ReadLine();
        }
    }

   

    class ArrayProcessor
    {
        public int[] SortArray(int[] arr)
        {
            Array.Sort(arr);
            return arr;
        }

        public int[] ReverseArray(int[] arr)
        {
            Array.Reverse(arr);
            return arr;
        }
    }




}