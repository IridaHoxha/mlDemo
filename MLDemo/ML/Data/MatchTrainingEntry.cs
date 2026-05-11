namespace MLDemo.ML.Data;

public class MatchTrainingEntry
{
    public int Id { get; set; }
    public string CandidateSkills { get; set; } = string.Empty;
    public string JobRequiredSkills { get; set; } = string.Empty;
    public bool IsGoodMatch { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsFeedback { get; set; } = false;
}