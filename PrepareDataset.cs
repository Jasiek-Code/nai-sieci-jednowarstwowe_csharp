using System.Globalization;
using System.Runtime.InteropServices;

namespace nai_sieci_jednowarstwowe;

public class PrepareDataset(string path)
{
    public List<Observation> FullDataset { get; } = LoadDataset(path);

    public record SplitResult(
            List<Observation> TrainSet,
            List<Observation> TestSet
    ) {}

    private static List<Observation> LoadDataset(string path) {
        List<Observation> dataset = [];
        const string separator = ",";

        try
        {
            using var br = new StreamReader(path);

            // header skip
            br.ReadLine();

            while (br.ReadLine() is { } line)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                var values = line.Split(separator);
                
                var vector = new double[4];
                for (var i = 0; i < 4; i++)
                {
                    vector[i] = double.Parse(values[i].Trim(), CultureInfo.InvariantCulture);
                }
                
                var stringLabel = values[4].Trim().ToLower();

                if (stringLabel.Equals("virginica"))
                {
                    continue;
                }
                
                int intLabel;
                if (stringLabel.Contains("setosa"))
                {
                    intLabel = 1;
                }
                else if (stringLabel.Contains("versicolor"))
                {
                    intLabel = 0;
                }
                else
                {
                    continue; // Pomijamy ewentualne uszkodzone wiersze
                }

                dataset.Add(new Observation(vector, intLabel));
            }
        } catch (IOException e) {
            Console.WriteLine($"Error while reading file, {e.Message}");
        }

        return dataset;
    }

    public SplitResult TrainTestSplit(List<Observation> dataset)
    {
        var trainSet = new List<Observation>();
        var testSet = new List<Observation>();

        var groupedByClass = dataset
            .GroupBy(obs => obs.Label)
            .ToDictionary(group => group.Key, group => group.ToList());

        foreach (var entry in groupedByClass)
        {
            var classObservations = entry.Value;
                
            Random.Shared.Shuffle(CollectionsMarshal.AsSpan(classObservations));
                
            var splitIndex = (int)Math.Round(classObservations.Count * 0.7, MidpointRounding.AwayFromZero);

            for (var i = 0; i < classObservations.Count; i++)
            {
                if (i < splitIndex)
                {
                    trainSet.Add(classObservations[i]);
                }
                else
                {
                    testSet.Add(classObservations[i]);
                }
            }
        }
            
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(trainSet));
        Random.Shared.Shuffle(CollectionsMarshal.AsSpan(testSet));

        return new SplitResult(trainSet, testSet);
    }
}