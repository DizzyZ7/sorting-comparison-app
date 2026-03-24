using System.Diagnostics;

namespace SortingComparisonApp
{
    /// <summary>
    /// Contains static implementations of various sorting algorithms with statistics gathering.
    /// </summary>
    public static class SortingAlgorithms
    {
        /// <summary>
        /// Sorts the given array using the insertion sort algorithm.
        /// </summary>
        /// <param name="array">Array to be sorted in place.</param>
        /// <returns>Statistics collected during sorting.</returns>
        public static SortingStats InsertionSort(int[] array)
        {
            int comparisons = 0;
            int swaps = 0;
            var sw = Stopwatch.StartNew();

            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;
                // Move elements of array[0..i-1] that are greater than key to one position ahead
                // of their current position. Russian: сдвигаем элементы вправо, пока они больше ключа
                while (j >= 0)
                {
                    comparisons++;
                    if (array[j] > key)
                    {
                        array[j + 1] = array[j];
                        swaps++;
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
                array[j + 1] = key;
                if (j + 1 != i) swaps++;
            }

            sw.Stop();
            return new SortingStats { Comparisons = comparisons, Swaps = swaps, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
        }

        /// <summary>
        /// Sorts the given array using the selection sort algorithm.
        /// </summary>
        /// <param name="array">Array to be sorted in place.</param>
        /// <returns>Statistics collected during sorting.</returns>
        public static SortingStats SelectionSort(int[] array)
        {
            int comparisons = 0;
            int swaps = 0;
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < array.Length; j++)
                {
                    comparisons++;
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }
                if (minIndex != i)
                {
                    (array[i], array[minIndex]) = (array[minIndex], array[i]);
                    swaps++;
                }
            }

            sw.Stop();
            return new SortingStats { Comparisons = comparisons, Swaps = swaps, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
        }

        /// <summary>
        /// Sorts the given array using the bubble sort algorithm.
        /// </summary>
        /// <param name="array">Array to be sorted in place.</param>
        /// <returns>Statistics collected during sorting.</returns>
        public static SortingStats BubbleSort(int[] array)
        {
            int comparisons = 0;
            int swaps = 0;
            var sw = Stopwatch.StartNew();

            bool swapped;
            for (int i = 0; i < array.Length - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    comparisons++;
                    if (array[j] > array[j + 1])
                    {
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                        swaps++;
                        swapped = true;
                    }
                }
                // If no two elements were swapped by inner loop, break
                if (!swapped)
                    break;
            }

            sw.Stop();
            return new SortingStats { Comparisons = comparisons, Swaps = swaps, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
        }

        /// <summary>
        /// Sorts the given array using the quick sort algorithm.
        /// </summary>
        /// <param name="array">Array to be sorted in place.</param>
        /// <returns>Statistics collected during sorting.</returns>
        public static SortingStats QuickSort(int[] array)
        {
            int comparisons = 0;
            int swaps = 0;
            var sw = Stopwatch.StartNew();

            void Sort(int left, int right)
            {
                if (left >= right)
                    return;
                int pivotIndex = Partition(left, right);
                Sort(left, pivotIndex - 1);
                Sort(pivotIndex + 1, right);
            }

            int Partition(int left, int right)
            {
                int pivot = array[right];
                int i = left;
                for (int j = left; j < right; j++)
                {
                    comparisons++;
                    if (array[j] < pivot)
                    {
                        (array[i], array[j]) = (array[j], array[i]);
                        swaps++;
                        i++;
                    }
                }
                (array[i], array[right]) = (array[right], array[i]);
                swaps++;
                return i;
            }

            Sort(0, array.Length - 1);

            sw.Stop();
            return new SortingStats { Comparisons = comparisons, Swaps = swaps, ElapsedMilliseconds = sw.Elapsed.TotalMilliseconds };
        }
    }
}