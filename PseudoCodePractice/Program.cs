using System;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;
public class Program
{
    public static void Main()
    {
        int choice = Convert.ToInt32(Console.ReadLine());
        switch (choice)
        {
            case 1:
               Findsecondlargestnumberinarray();
                break;
            case 2:
                Findsecondlowestnumberinarray();
                break;
            case 3:
                secondlargestnumberinarrayUsingLinq(); 
                break;
            case 4:
                secondlowestnumberinarrayUsingLinq();
            break;
            case 5:
                Reverseanarray();
                break;
        }

    }

    public static void Findsecondlowestnumberinarray() 
    {
        int[] arr = { 1, 5, 3, 4, 5,2 };
        int lowest = int.MaxValue;
        int secondLowest = int.MaxValue;
        foreach (int num in arr)
        {
            if (num < lowest)
            {
                secondLowest = lowest; // 0
                lowest = num; // 1 
            }
            else if (num < secondLowest && num != lowest)
            {
                secondLowest = num; //5 3 
            }
        }
        if (secondLowest == int.MinValue)
        {
            Console.WriteLine("There is no second lowest number.");
        }
        else
        {
            Console.WriteLine("The second lowest number is: " + secondLowest);
        }

    }

    public static void Findsecondlargestnumberinarray() 
    {
        int[] arr = { 1, 2, 4, 6, 5, 8 };
        int largest = int.MinValue;
        int secondLargest = int.MinValue;
        foreach (int num in arr)
        {
            if (num > largest)
            {
                secondLargest = largest;
                largest = num;
            }
            else if (num > secondLargest && num != largest)
            {
                secondLargest = num;
            }
        }
        if (secondLargest == int.MinValue)
        {
            Console.WriteLine("There is no second largest number.");
        }
        else
        {
            Console.WriteLine("The second largest number is: " + secondLargest);
        }

    }

    public static void secondlargestnumberinarrayUsingLinq() {
        int[] arr = new int[] { 1, 2, 4, 6, 5, 8 };
        var secondLargestlogic1 = arr.Distinct().OrderByDescending(k=>k).Skip(1).FirstOrDefault();
        var secondLargestlogic2 = arr.Distinct().OrderBy(k => k).Reverse().Skip(1).FirstOrDefault();
        var secondLargestlogic3 = arr.Distinct().OrderBy(k => k).Take(arr.Length - 1).Max();
        var secondLargestlogic4 = arr.Distinct().Max(k => k == arr.Max());
        var secondLargestlogic5 = arr.Distinct().Where(k => k != arr.Max()).Max();
        var secondLargestlogic6 = arr.Distinct().OrderByDescending(j=>j).Take(2).LastOrDefault();
        Console.WriteLine("The second largest number is: " + secondLargestlogic1 + secondLargestlogic2 + secondLargestlogic3 + secondLargestlogic4 + secondLargestlogic5 + secondLargestlogic6);

        int[] arr1 = { 20, 20, 20 }; 

        if (arr1.Length < 2 || arr1.Distinct().Count() < 2)
        {
            Console.WriteLine("No second largest found");
        }
        else
        {
            int max = arr.Max();
            int secondLargest = arr.Where(x => x < max).Max();
            Console.WriteLine("Second Largest: " + secondLargest);
        }

        int[] arr2 = { 50 }; // try changing test data

        int secondLargest2 = arr2
                            .Distinct()
                            .OrderByDescending(x => x)
                            .Skip(1)
                            .DefaultIfEmpty(int.MinValue) // ensures safe fallback
                            .First();

        if (secondLargest2 == int.MinValue)
            Console.WriteLine("No second largest found");
        else
            Console.WriteLine("Second Largest: " + secondLargest2);

        int[] arr3 = { 10, 25, 25, 50 };

        var topTwo = arr3
                     .Distinct()
                     .OrderByDescending(x => x)
                     .Take(2)
                     .ToList();

        if (topTwo.Count < 2)
            Console.WriteLine("No second largest found");
        else
            Console.WriteLine("Second Largest: " + topTwo.Last());

    }
    public static void secondlowestnumberinarrayUsingLinq()
    {
        int[] arr = new int[] { 1, 2, 4, 6, 5, 8 };
        var secondLowest = arr.Distinct().OrderBy(k => k).Skip(1).FirstOrDefault();

        Console.WriteLine("The second largest number is: " + secondLowest);
    }

    public static void Reverseanarray()
    {
        int[] arr = { 1, 2, 3, 4, 5 ,7};
        int n = arr.Length;
        for (int i = 0; i < n / 2; i++)
        {
            int temp = arr[i];
            arr[i] = arr[n - i - 1];
            arr[n - i - 1] = temp;
        }
        Console.WriteLine("Reversed array: " + string.Join(", ", arr));

        int[] arr2 = { 1, 2, 3, 4, 5 };
        int left = 0, right = arr2.Length - 1;
        while (left < right)
        {
            int temp = arr2[left];
            arr2[left] = arr2[right];
            arr2[right] = temp;
            left++;
            right--;
        }

        Console.WriteLine("Reversed Array: " + string.Join(", ", arr2));

        int[] arr3 = { 1, 2, 3, 4, 5 };
        Array.Reverse(arr3); // inbuilt method

        var revarr = arr3.Reverse().ToArray(); // using Linq
        Console.WriteLine("Reversed (Array.Reverse): " + string.Join(", ", arr3) + string.Join(", ", revarr));

        int[] arr4 = { 1, 2, 3, 4, 5 };
        Stack<int> stack = new Stack<int>(arr4); 
        int[] reversed = stack.ToArray(); // using Stack


        Console.WriteLine("Reversed (Stack): " + string.Join(", ", reversed));

        int[] arr5 = { 1, 2, 3, 4, 5 };
        ReverseRecursive(arr5, 0, arr5.Length - 1);

        Console.WriteLine("Reversed (Recursion): " + string.Join(", ", arr5));
    }

    static void ReverseRecursive(int[] arr, int left, int right)
    {
        if (left >= right) return;

        int temp = arr[left];
        arr[left] = arr[right];
        arr[right] = temp;

        ReverseRecursive(arr, left + 1, right - 1);
    }
}
