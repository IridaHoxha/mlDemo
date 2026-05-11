using Microsoft.ML;
using MLDemo.ML.DTOs;

namespace MLDemo.ML.Services;

public class MatchPredictionService
{
    private readonly MLContext _ml = new(seed: 0);
    private PredictionEngine<MatchData, MatchPrediction>? _engine;
    private readonly MatchTrainingService _trainer;
    private readonly List<FeedbackEntry> _feedback = new();
    private const int RetrainThreshold = 10;

    public event Action? OnModelUpdated;
    public int FeedbackCount => _feedback.Count;
    public int NextRetrainIn => RetrainThreshold - (_feedback.Count % RetrainThreshold);
    public bool IsRetraining { get; private set; }
    public DateTime? LastRetrained { get; private set; }

    public MatchPredictionService(MatchTrainingService trainer)
    {
        _trainer = trainer;
        if (trainer.ModelExists)
            LoadModel();
    }

    public void LoadModel()
    {
        var model = _ml.Model.Load(_trainer.ModelPath, out _);
        _engine = _ml.Model.CreatePredictionEngine<MatchData, MatchPrediction>(model);
    }

    public MatchResult Predict(string candidateSkills, string jobSkills)
    {
        if (_engine == null)
            throw new InvalidOperationException("Model not loaded. Train first.");

        var input = new MatchData
        {
            CandidateSkills = candidateSkills,
            JobRequiredSkills = jobSkills
        };
        SkillHelper.ComputeFeatures(input);

        var prediction = _engine.Predict(input);
        var overlapRatio = SkillHelper.GetOverlapRatio(
            input.CandidateSkills,
            input.JobRequiredSkills);
        var finalScore = (prediction.Probability * 0.7f) + (overlapRatio * 0.3f);

        return new MatchResult
        {
            PredictedLabel = prediction.PredictedLabel,
            Probability = prediction.Probability,
            OverlapRatio = overlapRatio,
            FinalScore = finalScore
        };
    }

    public async Task SubmitFeedbackAsync(string candidateSkills, string jobSkills, bool isGoodMatch)
    {
        _feedback.Add(new FeedbackEntry
        {
            CandidateSkills = candidateSkills,
            JobSkills = jobSkills,
            IsGoodMatch = isGoodMatch
        });

        await _trainer.SaveFeedbackAsync(candidateSkills, jobSkills, isGoodMatch);

        if (_feedback.Count % RetrainThreshold == 0)
        {
            IsRetraining = true;
            OnModelUpdated?.Invoke();

            await Task.Run(async () =>
            {
                await _trainer.TrainAsync();
                LoadModel();
                LastRetrained = DateTime.UtcNow;
                IsRetraining = false;
            });

            OnModelUpdated?.Invoke();
        }
    }
}