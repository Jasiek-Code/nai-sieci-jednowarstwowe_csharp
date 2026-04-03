namespace nai_sieci_jednowarstwowe;

public class SingleLayerNeuralNetwork
{
    private List<Perceptron> _neurons;
    private double _alpha;
    private double _beta;

    public List<Perceptron> GetNeurons()
    {
        return _neurons;
    }
    public SingleLayerNeuralNetwork(int inputDimension, int numberOfClasses, double alpha, double beta = 0.0)
    {
        _alpha = alpha;
        _beta = beta;
        _neurons = [];

        // Inicjalizujemy warstwę: Tworzymy jeden Perceptron dla każdej klasy
        for (var i = 0; i < numberOfClasses; i++)
        {
            _neurons.Add(new Perceptron(inputDimension, 0.0, _alpha, _beta));
        }
    }

    public void TrainLayer(List<double[]> inputs, List<int> labels)
    {
        for (var classId = 0; classId < _neurons.Count; classId++)
        {
            var dataset = new List<Observation>();
            
            for (var i = 0; i < inputs.Count; i++)
            {
                var thisNeuronsLabel = labels[i] == classId ? 1 : 0;
                
                dataset.Add(new Observation(inputs[i], thisNeuronsLabel));
            }
            
            _neurons[classId].Train(dataset, _alpha);
        }
    }

    public int Predict(double[] inputs)
    {
        var activatedNeurons = new List<int>();

        for (var i = 0; i < _neurons.Count; i++)
        {
            if (_neurons[i].Predict(inputs) == 1)
            {
                activatedNeurons.Add(i);
            }
        }

        if (activatedNeurons.Count == 1) return activatedNeurons[0];

        var best = 0;
        var maxNet = double.MinValue;

        for (var i = 0; i < _neurons.Count; i++)
        {
            var net = _neurons[i].CalculateNet(inputs);
            if (net > maxNet)
            {
                maxNet = net;
                best = i;
            }
        }
        
        return best;
    }
    
    public List<int> Predict(List<Observation> observations)
    {
        var predictions = new List<int>();
        
        foreach (var obs in observations)
        {
            predictions.Add(Predict(obs.Values)); 
        }
        
        return predictions;
    }
}