namespace MLDemo.ML.DTOs;

public class FeedbackEntry
{
    public string CandidateSkills { get; set; } = string.Empty;
    public string JobSkills { get; set; } = string.Empty;
    public bool IsGoodMatch { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
}