namespace MLDemo.ML.DTOs;

public class MatchResult
{
    public bool PredictedLabel { get; set; }
    public float Probability { get; set; }
    public float OverlapRatio { get; set; }
    public float FinalScore { get; set; }
}