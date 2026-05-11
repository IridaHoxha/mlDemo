using Microsoft.ML.Data;

namespace MLDemo.ML.DTOs;

public class MatchData
{
    public string CandidateSkills { get; set; } = string.Empty;
    public string JobRequiredSkills { get; set; } = string.Empty;
    public bool Label { get; set; }
    public float OverlapCount { get; set; }
    public float OverlapRatio { get; set; }
}