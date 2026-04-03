namespace nai_sieci_jednowarstwowe;

public class Perceptron
{
    private int _dimension;
    private double[] _weights;
    private double _threshold;
    private double _alpha;
    private double _beta;
    
    public double[] GetWeights() => _weights;
    public double GetThreshold() => _threshold;

    public Perceptron(int dimension, double threshold, double alpha, double beta = 0.0)
    {
        _dimension = dimension;
        _weights = new double[dimension];
        _threshold = threshold;
        _alpha = alpha;
        _beta = beta;
        
        for (var i = 0; i < dimension; i++)
        {
            _weights[i] = new Random().NextDouble() * 2 - 1;
        }
    }
    
    public double CalculateNet(double[] inputs)
    {
        var net = 0.0;
        for (var i = 0; i < _dimension; i++)
        {
            net += inputs[i] * _weights[i];
        }
        net -= _threshold;
        return net;
    }
    
    public int Predict(double[] inputs)
    {
        return CalculateNet(inputs) >= 0 ? 1 : 0;
    }
    
    public bool Train(List<Observation> trainingData, double? learningRate = null)
    {
        var weightsUpdated = false;
        
        var currentAlpha = learningRate ?? _alpha;
        
        foreach (var obs in trainingData)
        {
            var target = obs.Label;
            var prediction = Predict(obs.Values);
            
            var error = target - prediction;

            if (error != 0)
            {
                weightsUpdated = true;
                
                for (var i = 0; i < _dimension; i++)
                {
                    _weights[i] += currentAlpha * error * obs.Values[i];
                }
                _threshold -= currentAlpha * error;
            }
        }
        
        return weightsUpdated;
    }
    
}