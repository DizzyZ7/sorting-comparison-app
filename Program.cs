using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SortingComparisonApp
{
    /// <summary>
    /// Entry point of the sorting comparison application.  
    /// It parses command‑line arguments or prompts the user interactively, generates random arrays,
    /// applies different sorting algorithms and reports their statistics.
    /// </summary>
    internal class Program
    {
        private static void Main(string[] args)
        {
            // Default configuration
            int arrayCount = 7;
            int elementsToShow = 10;
            int startSize = 18;
            int sizeFactor = 2;
            string? exportPath = null;

            // Simple command‑line parser. Example usage:
            // --arrays 5 --display 15 --size 20 --factor 3 --export results.csv
            for (int i = 0; i < args.Length; i++)
            {
                switch (args[i])
                {
                    case "--arrays":
                        if (i + 1 < args.Length && int.TryParse(args[i + 1], out var count))
                        {
                            arrayCount = Math.Clamp(count, 1, 7);
                            i++;
                        }
                        break;
                    case "--display":
                        if (i + 1 < args.Length && int.TryParse(args[i + 1], out var show))
                        {
                            elementsToShow = Math.Max(1, show);
                            i++;
                        }
                        break;
                    case "--size":
                        if (i + 1 < args.Length && int.TryParse(args[i + 1], out var s))
                        {
                            startSize = Math.Max(1, s);
                            i++;
                        }
                        break;
                    case "--factor":
                        if (i + 1 < args.Length && int.TryParse(args[i + 1], out var f))
                        {
                            sizeFactor = Math.Max(1, f);
                            i++;
                        }
                        break;
                    case "--export":
                        if (i + 1 < args.Length)
                        {
                            exportPath = args[i + 1];
                            i++;
                        }
                        break;
                }
            }

            // If no options were provided, prompt the user interactively (Russian prompts for original audience)
            if (args.Length == 0)
            {
                Console.Write("How many arrays should be processed? (1–7): ");
                if (int.TryParse(Console.ReadLine(), out var inputCount))
                {
                    arrayCount = Math.Clamp(inputCount, 1, 7);
                }
                Console.Write("How many elements of each array should be displayed?: ");
                if (int.TryParse(Console.ReadLine(), out var inputShow))
                {
                    elementsToShow = Math.Max(1, inputShow);
                }
                Console.Write("Enter the starting array size (default 18): ");
                if (int.TryParse(Console.ReadLine(), out var inputStart))
                {
                    startSize = Math.Max(1, inputStart);
                }
                Console.Write("Enter the size multiplier (default 2): ");
                if (int.TryParse(Console.ReadLine(), out var inputFactor))
                {
                    sizeFactor = Math.Max(1, inputFactor);
                }
            }

            // Compute array sizes based on startSize and sizeFactor
            var sizes = new List<int>();
            int currentSize = startSize;
            for (int i = 0; i < arrayCount; i++)
            {
                sizes.Add(currentSize);
                try
                {
                    checked { currentSize *= sizeFactor; }
                }
                catch (OverflowException)
                {
                    // Stop increasing if the size would overflow
                    break;
                }
            }

            var results = new List<ComparisonResult>();

            foreach (int size in sizes)
            {
                Console.WriteLine($"\n=== Array size: {size} ===");

                int[] original = GenerateRandomArray(size);
                Console.WriteLine($"Original (first {elementsToShow} values): [{string.Join(", ", original.Take(elementsToShow))}]");

                // Insertion sort
                var insertionArray = (int[])original.Clone();
                var insertionStats = SortingAlgorithms.InsertionSort(insertionArray);
                Console.WriteLine($"Insertion Sort:\n  Comparisons: {insertionStats.Comparisons}, Swaps: {insertionStats.Swaps}, Time: {insertionStats.ElapsedMilliseconds:F3} ms");
                Console.WriteLine($"  Sorted first {elementsToShow}: [{string.Join(", ", insertionArray.Take(elementsToShow))}]\n");
                results.Add(new ComparisonResult("Insertion", size, insertionStats));

                // Selection sort
                var selectionArray = (int[])original.Clone();
                var selectionStats = SortingAlgorithms.SelectionSort(selectionArray);
                Console.WriteLine($"Selection Sort:\n  Comparisons: {selectionStats.Comparisons}, Swaps: {selectionStats.Swaps}, Time: {selectionStats.ElapsedMilliseconds:F3} ms");
                Console.WriteLine($"  Sorted first {elementsToShow}: [{string.Join(", ", selectionArray.Take(elementsToShow))}]\n");
                results.Add(new ComparisonResult("Selection", size, selectionStats));

                // Bubble sort
                var bubbleArray = (int[])original.Clone();
                var bubbleStats = SortingAlgorithms.BubbleSort(bubbleArray);
                Console.WriteLine($"Bubble Sort:\n  Comparisons: {bubbleStats.Comparisons}, Swaps: {bubbleStats.Swaps}, Time: {bubbleStats.ElapsedMilliseconds:F3} ms");
                Console.WriteLine($"  Sorted first {elementsToShow}: [{string.Join(", ", bubbleArray.Take(elementsToShow))}]\n");
                results.Add(new ComparisonResult("Bubble", size, bubbleStats));

                // Quick sort
                var quickArray = (int[])original.Clone();
                var quickStats = SortingAlgorithms.QuickSort(quickArray);
                Console.WriteLine($"Quick Sort:\n  Comparisons: {quickStats.Comparisons}, Swaps: {quickStats.Swaps}, Time: {quickStats.ElapsedMilliseconds:F3} ms");
                Console.WriteLine($"  Sorted first {elementsToShow}: [{string.Join(", ", quickArray.Take(elementsToShow))}]\n");
                results.Add(new ComparisonResult("Quick", size, quickStats));
            }

            // Export results if requested
            if (!string.IsNullOrWhiteSpace(exportPath))
            {
                try
                {
                    using var writer = new StreamWriter(exportPath, false, System.Text.Encoding.UTF8);
                    writer.WriteLine("Algorithm,Size,Comparisons,Swaps,ElapsedMilliseconds");
                    foreach (var r in results)
                    {
                        writer.WriteLine($"{r.Algorithm},{r.Size},{r.Stats.Comparisons},{r.Stats.Swaps},{r.Stats.ElapsedMilliseconds:F3}");
                    }
                    Console.WriteLine($"Results exported to {exportPath}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to export results: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Generates an array of random integers in the range [0, 9999].
        /// </summary>
        private static int[] GenerateRandomArray(int size)
        {
            var random = new Random();
            var array = new int[size];
            for (int i = 0; i < size; i++)
            {
                array[i] = random.Next(0, 10000);
            }
            return array;
        }

        // Simple record to bundle results for exporting
        private record ComparisonResult(string Algorithm, int Size, SortingStats Stats);
    }
}