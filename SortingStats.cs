using System;

namespace SortingComparisonApp
{
    /// <summary>
    /// Represents statistics collected during a single sorting operation.
    /// </summary>
    public record SortingStats
    {
        /// <summary>
        /// Number of element comparisons performed by the sorting algorithm.
        /// </summary>
        public int Comparisons { get; init; }

        /// <summary>
        /// Number of swaps (assignments that move values) performed by the sorting algorithm.
        /// </summary>
        public int Swaps { get; init; }

        /// <summary>
        /// Elapsed time in milliseconds.
        /// </summary>
        public double ElapsedMilliseconds { get; init; }

        /// <summary>
        /// Deconstruct method for pattern matching.
        /// </summary>
        public void Deconstruct(out int comparisons, out int swaps, out double elapsedMs)
        {
            comparisons = Comparisons;
            swaps = Swaps;
            elapsedMs = ElapsedMilliseconds;
        }
    }
}