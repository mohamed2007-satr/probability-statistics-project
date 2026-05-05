using System;
class Program
{
    static void Main()
    {
        double[] data = {
            115, 182, 191, 31, 196, 1099, 5, 172, 10, 179,
            83, 21, 20, 21, 186, 177, 195, 193, 188, 199,
            62, 109, 105, 183, 110
        };

        int n = data.Length;

        Array.Sort(data);

        //Mean
        double mean = data.Average();
        Console.WriteLine("Mean: " + mean);

        //Mode
        var groups = data.GroupBy(x => x)
                         .OrderByDescending(g => g.Count());
        double mode = groups.First().Key;
        Console.WriteLine("Mode: " + mode);

        //Median
        double median = (n % 2 == 0) ?
            (data[n / 2 - 1] + data[n / 2]) / 2 :
            data[n / 2];
        Console.WriteLine("Median: " + median);

        //Variance
        double variance = data.Select(x => Math.Pow(x - mean, 2)).Average();
        Console.WriteLine("Variance: " + variance);

        //Percentile function
        double Percentile(double[] arr, double p)
        {
            double index = (p / 100.0) * (arr.Length - 1);
            int lower = (int)Math.Floor(index);
            int upper = (int)Math.Ceiling(index);

            if (lower == upper) return arr[lower];

            return arr[lower] + (arr[upper] - arr[lower]) * (index - lower);
        }

        // P20
        double p20 = Percentile(data, 20);
        Console.WriteLine("P20: " + p20);

        // P50
        double p50 = Percentile(data, 50);
        Console.WriteLine("P50: " + p50);

        //First Quartile (Q1)
        double q1 = Percentile(data, 25);
        Console.WriteLine("Q1: " + q1);

        //Second Quartile (Q2)
        double q2 = Percentile(data, 50);
        Console.WriteLine("Q2: " + q2);

        //Third Quartile (Q3)
        double q3 = Percentile(data, 75);
        Console.WriteLine("Q3: " + q3);

        //Range
        double range = data.Max() - data.Min();
        Console.WriteLine("Range: " + range);

        //Interquartile Range (IQR)
        double iqr = q3 - q1;
        Console.WriteLine("IQR: " + iqr);

        //Standard Deviation
        double stdDev = Math.Sqrt(variance);
        Console.WriteLine("Standard Deviation: " + stdDev);

        //Summation of Deviations
        double sumDeviation = data.Sum(x => (x - mean));
        Console.WriteLine("Sum of Deviations: " + sumDeviation);

        // Question 2: Outliers
        double lowerBound = q1 - 1.5 * iqr;
        double upperBound = q3 + 1.5 * iqr;

        Console.WriteLine("Outliers:");
        foreach (var x in data)
        {
            if (x < lowerBound || x > upperBound)
                Console.WriteLine(x);
        }
    }
}