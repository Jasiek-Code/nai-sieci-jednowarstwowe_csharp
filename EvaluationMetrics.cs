namespace nai_sieci_jednowarstwowe;

public class EvaluationMetrics 
{
    private static double MeasureAccuracy(List<int> real, List<int> predicted)
    {
        if (real.Count == 0 || real.Count != predicted.Count)
            throw new Exception("[EvaluationMetrics] Lists of classes are not the same size or empty!");

        var correctPredictions = 0;
        for (var i = 0; i < real.Count; i++)
        {
            if (real[i].Equals(predicted[i])) {
                correctPredictions++;
            }
        }

        return (double) correctPredictions / real.Count;
    }

    public static void PrintMultiClassMetrics(List<int> realClasses, List<int> predictedClasses, string[] classNames)
    {
        Console.WriteLine("\n-----------------------------------");
        Console.WriteLine("[EvaluationMetrics] ewaluacja sieci");
        
        var accuracy = MeasureAccuracy(realClasses, predictedClasses);
        Console.WriteLine($"\nOgólna dokładność: {accuracy * 100.0:F2}%\n");
        
        for (var classId = 0; classId < classNames.Length; classId++)
        {
            // ten sam język 1, Inny  0
            var binaryReal = realClasses.Select(label => label == classId ? 1 : 0).ToList();
            var binaryPred = predictedClasses.Select(label => label == classId ? 1 : 0).ToList();
            
            var precision = MeasurePrecision(binaryReal, binaryPred);
            var recall = MeasureRecall(binaryReal, binaryPred);
            var fMeasure = CalculateFMeasure(binaryReal, binaryPred);

            Console.WriteLine($"-- Klasa: {classNames[classId]}");
            Console.WriteLine($"- Precyzja (Precision) : {precision * 100.0:F2}%");
            Console.WriteLine($"- Pełność  (Recall)    : {recall * 100.0:F2}%");
            Console.WriteLine($"- F-miara  (F1-Score)  : {fMeasure * 100.0:F2}%\n");
        }
        Console.WriteLine("-----------------------------------");
    }


    private static double MeasurePrecision(List<int> real, List<int> predicted)
    {
        if (real.Count == 0 || real.Count != predicted.Count)
            throw new Exception("[EvaluationMetrics] Lists of classes are not the same size or empty!");
        
        var tp = 0;
        var fp = 0;
        
        for (var i = 0; i < real.Count; i++)
        {
            if (predicted[i] == 1)
            {
                if (real[i] == 1)
                    tp++;
                else
                    fp++;
            }
        }
        
        if (tp + fp == 0) return 0.0;
        
        return (double) tp / (tp + fp);
    }

    private static double MeasureRecall(List<int> real, List<int> predicted)
    {
        if (real.Count == 0 || real.Count != predicted.Count)
            throw new Exception("[EvaluationMetrics] Lists of classes are not the same size or empty!");
        
        var tp = 0;
        var fn = 0;
        
        for (var i = 0; i < real.Count; i++)
        {
            if (real[i] == 1)
            {
                if (predicted[i] == 1)
                    tp++;
                else 
                    fn++;
            }
        }
        
        if (tp + fn == 0) return 0.0;
        
        return (double) tp / (tp + fn);
    }

    private static double CalculateFMeasure(List<int> realClasses, List<int> predictedClasses)
    {
        var precision = MeasurePrecision(realClasses, predictedClasses);
        var recall = MeasureRecall(realClasses, predictedClasses);
        
        if (precision + recall == 0) return 0.0;
        
        return 2 * precision * recall / (precision + recall);
    }
}
