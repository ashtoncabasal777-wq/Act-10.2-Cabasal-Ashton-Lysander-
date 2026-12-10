
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // First Set
        string[] names1 = new string[]
        {
            "mahesh", "sabnis", "manish",
            "sharma", "saket", "karnik"
        };

        // Second Set
        string[] Names2 = new string[]
        {
            "suprotim", "agarwal", "vikram",
            "pendse", "mahesh", "mitkari"
        };

        // Create HashSets
        HashSet<string> hSetN1 = new HashSet<string>(names1);
        HashSet<string> hSetN2 = new HashSet<string>(Names2);

        // Display First Set
        Console.WriteLine("Data in First HashSet:");
        foreach (var n in hSetN1)
        {
            Console.WriteLine(n);
        }

        Console.WriteLine("\nData in Second HashSet:");
        foreach (var n in hSetN2)
        {
            Console.WriteLine(n);
        }

        // 1. UNION
        HashSet<string> union = new HashSet<string>(hSetN1);
        union.UnionWith(hSetN2);

        Console.WriteLine("\n========== UNION ==========");
        foreach (var n in union)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + union.Count);

        // 2. INTERSECTION
        HashSet<string> intersection = new HashSet<string>(hSetN1);
        intersection.IntersectWith(hSetN2);

        Console.WriteLine("\n========== INTERSECTION ==========");
        foreach (var n in intersection)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + intersection.Count);

        // 3. DIFFERENCE
        HashSet<string> difference = new HashSet<string>(hSetN1);
        difference.ExceptWith(hSetN2);

        Console.WriteLine("\n========== DIFFERENCE ==========");
        foreach (var n in difference)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + difference.Count);

        // 4. SYMMETRIC DIFFERENCE
        HashSet<string> symmetricDifference = new HashSet<string>(hSetN1);
        symmetricDifference.SymmetricExceptWith(hSetN2);

        Console.WriteLine("\n========== SYMMETRIC DIFFERENCE ==========");
        foreach (var n in symmetricDifference)
        {
            Console.WriteLine(n);
        }
        Console.WriteLine("Number of items: " + symmetricDifference.Count);

        Console.ReadKey();
    }
}
