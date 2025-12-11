// Task 1
// using System;

// class Program
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//         int count = 1; 

//         for (int i = 1; i < n; i++)
//         {
//             if (arr[i] != arr[i - 1])
//                 count++;
//         }

//         Console.WriteLine(count);
//     }
// }





// Task 2
// using System;

// class Program
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
//         int k = int.Parse(Console.ReadLine());

        
//         for (int i = 0; i < n; i++)
//         {
//             if (i != k)
//                 Console.Write(arr[i] + " ");
//         }
//     }
// }


// Task 3

// using System;

// class Program
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         int[] a = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

//         int minIndex = 0, maxIndex = 0;

//         for (int i = 1; i < n; i++)
//         {
//             if (a[i] < a[minIndex]) minIndex = i;
//             if (a[i] > a[maxIndex]) maxIndex = i;
//         }

        
//         int start = Math.Min(minIndex, maxIndex);
//         int end = Math.Max(minIndex, maxIndex);

        
//         for (int i = start; i <= end; i++)
//         {
//             Console.Write(a[i] + " ");
//         }
//     }
// }


// Task 4
// using System;

// class Program
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         string[] parts = Console.ReadLine().Split();
//         int[] arr = new int[n];

//         for (int i = 0; i < n; i++)
//         {
//             arr[i] = int.Parse(parts[i]);
//             if (arr[i] > 0)
//                 arr[i] = 0;
//         }

//         Console.WriteLine(string.Join(" ", arr));
//     }
// }


// Task5
// using System;

// class Program
// {
//     static void Main()
//     {
//         int N = int.Parse(Console.ReadLine());
//         string[] parts = Console.ReadLine().Split();
//         int[] arr = new int[N];

//         for (int i = 0; i < N; i++)
//             arr[i] = int.Parse(parts[i]);

//         int B = int.Parse(Console.ReadLine());

//         int count = 0;
//         for (int i = 0; i < N; i++)
//         {
//             if (arr[i] == B)
//                 count++;
//         }

//         Console.WriteLine(count);
//     }
// }


// Task 6
// void Fibonacci(int n)
// {
//     int a = 0;
//     int b = 1;

//     for (int i = 0; i < n; i++)
//     {
//         Console.Write(a + " ");
//         int c = a + b;
//         a = b;
//         b = c;
//     }
// }


// Task 7

// using System;

// class Program
// {
//     static void Main()
//     {
//         int n = int.Parse(Console.ReadLine());
//         Console.WriteLine(SumOfDigits(n));
//     }

//     static int SumOfDigits(int n)
//     {
//         int sum = 0;
//         while (n > 0)
//         {
//             sum += n % 10; 
//             n /= 10;       
//         }
//         return sum;
//     }
// }

// Task 8
// using System;

// class Program
// {
//     static void Swap(ref int a, ref int b)
//     {
//         int temp = a;
//         a = b;
//         b = temp;
//     }

//     static void Main()
//     {
//         int x = 5;
//         int y = 10;

//         Swap(ref x, ref y);

//         Console.WriteLine("x = " + x);
//         Console.WriteLine("y = " + y);
//     }
// }

// Task 9
// using System;

// class Program
// {
//     static void Main()
//     {
//         int size = int.Parse(Console.ReadLine());
//         string[] parts = Console.ReadLine().Split();
//         int[] arr = new int[size];

//         for (int i = 0; i < size; i++)
//             arr[i] = int.Parse(parts[i]);

//         int n = int.Parse(Console.ReadLine());

//         IncrementArrayElements(ref arr, ref n);

//         // вывод массива
//         Console.Write("[");
//         for (int i = 0; i < arr.Length; i++)
//         {
//             Console.Write(arr[i]);
//             if (i != arr.Length - 1)
//                 Console.Write(", ");
//         }
//         Console.WriteLine("]");
//     }

//     static void IncrementArrayElements(ref int[] arr, ref int n)
//     {
//         for (int i = 0; i < arr.Length; i++)
//         {
//             arr[i] = arr[i] + n;
//         }
//     }
// }

