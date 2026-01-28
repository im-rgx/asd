using System;
using System.IO;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string inputFile = "In0208.txt";
        string outputFile = "Out0208.txt";

        string[] lines = File.ReadAllLines(inputFile);

        int n = int.Parse(lines[0]);

        int[] A = Array.ConvertAll(
            lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries),
            int.Parse);

        int[] B = Array.ConvertAll(
            lines[2].Split(' ', StringSplitOptions.RemoveEmptyEntries),
            int.Parse);

        Array.Sort(A);

        List<int> result = new List<int>();

        foreach (int x in B)
        {
            if (x % 2 == 0 && BinarySearch(A, x, 0, A.Length - 1))
            {
                result.Add(x);
            }
        }

        using StreamWriter writer = new StreamWriter(outputFile);
        writer.WriteLine(string.Join(" ", result));
        writer.WriteLine(result.Count);
    }

    static bool BinarySearch(int[] arr, int value, int left, int right)
    {
        if (left > right)
            return false;

        int mid = (left + right) / 2;

        if (arr[mid] == value)
            return true;
        
        if (arr[mid] < value)
            return BinarySearch(arr, value, mid + 1, right);
        else
            return BinarySearch(arr, value, left, mid - 1);
    }
}