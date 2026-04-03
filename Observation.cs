namespace nai_sieci_jednowarstwowe;

public class Observation(double[] values, int label)
{
    public double[] Values { get; set; } = values;
    public int Label { get; set; } = label;
}