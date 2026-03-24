# Sorting Comparison Application

This repository contains an extended version of the **Insertion and Selection Sort** comparison program.  
It has been refactored and enhanced to be more modular, easier to maintain, and more feature rich.  
The application compares several sorting algorithms on arrays of different sizes, measures the number of comparisons, swaps and execution time, and optionally exports the results as a CSV file.

## Features

- **Modular design** – sorting algorithms are encapsulated in a dedicated static class (`SortingAlgorithms`), and statistics are represented by the `SortingStats` record.  
- **Additional algorithms** – besides insertion sort and selection sort, a simple bubble sort and a quick sort have been added for comparison.  
- **Performance metrics** – for each algorithm the application reports the number of comparisons, the number of swaps and the execution time in milliseconds.
- **Customizable parameters** – the user can specify how many arrays to process (up to seven), how many items from each array to display, the initial array size and the growth factor.  
- **CSV export** – results can be exported to a CSV file by providing the `--export <filename>` command‑line argument.
- **English output** – prompts and messages are now printed in English for wider audience, while code comments remain bilingual (English/Russian).

## Usage

Run the program from the command line using the .NET 6+ runtime:

```sh
dotnet run --project improved_repo -- --arrays 5 --display 10 --size 18 --factor 2 --export results.csv
```

Available options:

| Option       | Description                                                             |
|--------------|-------------------------------------------------------------------------|
| `--arrays`   | Number of arrays to process (1–7, default: 7).                          |
| `--display`  | Number of items from each array to display when printing results.       |
| `--size`     | Starting size of the first array (default: 18).                         |
| `--factor`   | Multiplicative factor used to compute subsequent array sizes (default: 2). |
| `--export`   | Path to a CSV file where the results should be saved (optional).        |

If no command‑line arguments are supplied, the program will prompt for input interactively.

## Structure

- `Program.cs` – entry point; parses command‑line arguments, generates arrays, invokes sorting algorithms, prints results and optionally writes them to a CSV file.
- `SortingAlgorithms.cs` – static class containing implementations of insertion sort, selection sort, bubble sort and quick sort (with statistics collection).
- `SortingStats.cs` – record representing the number of comparisons, swaps and elapsed time in milliseconds.
- `.gitignore` – ignores `bin/` and `obj/` build directories.
- `LICENSE` – MIT license.

## License

This project is licensed under the MIT License – see the [LICENSE](LICENSE) file for details.