using Microsoft.EntityFrameworkCore;
using Microsoft.ML;
using Microsoft.ML.Data;
using MLDemo.ML.Data;
using MLDemo.ML.DTOs;

namespace MLDemo.ML.Services;

public class MatchTrainingService
{
    private readonly IDbContextFactory<MLDemoDbContext> _dbFactory;
    private readonly string _modelPath;

    public MatchTrainingService(IDbContextFactory<MLDemoDbContext> dbFactory)
    {
        _dbFactory = dbFactory;
        var baseDir = AppContext.BaseDirectory;
        _modelPath = Path.Combine(baseDir, "ML", "Models", "match-model.zip");
        Directory.CreateDirectory(Path.GetDirectoryName(_modelPath)!);
    }

    public bool ModelExists => File.Exists(_modelPath);
    public string ModelPath => _modelPath;

    public async Task TrainAsync()
    {
        using var context = await _dbFactory.CreateDbContextAsync();

        var rows = await context.MatchTrainingEntries
            .Select(e => new MatchData
            {
                CandidateSkills = e.CandidateSkills,
                JobRequiredSkills = e.JobRequiredSkills,
                Label = e.IsGoodMatch
            })
            .ToListAsync();

        foreach (var r in rows)
            SkillHelper.ComputeFeatures(r);

        var ml = new MLContext(seed: 0);
        var data = ml.Data.LoadFromEnumerable(rows);
        var split = ml.Data.TrainTestSplit(data, testFraction: 0.2);

        var pipeline = ml.Transforms.Text.FeaturizeText(
                "CandidateFeaturized", nameof(MatchData.CandidateSkills))
            .Append(ml.Transforms.Text.FeaturizeText(
                "JobFeaturized", nameof(MatchData.JobRequiredSkills)))
            .Append(ml.Transforms.Concatenate(
                "Features",
                "CandidateFeaturized",
                "JobFeaturized",
                nameof(MatchData.OverlapCount),
                nameof(MatchData.OverlapRatio)))
            .Append(ml.BinaryClassification.Trainers.SdcaLogisticRegression(
                labelColumnName: nameof(MatchData.Label),
                featureColumnName: "Features"));

        var model = pipeline.Fit(split.TrainSet);
        ml.Model.Save(model, data.Schema, _modelPath);
    }

    public async Task SaveFeedbackAsync(string candidateSkills, string jobSkills, bool isGoodMatch)
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        context.MatchTrainingEntries.Add(new MatchTrainingEntry
        {
            CandidateSkills = candidateSkills,
            JobRequiredSkills = jobSkills,
            IsGoodMatch = isGoodMatch,
            IsFeedback = true
        });
        await context.SaveChangesAsync();
    }

    public async Task<int> GetFeedbackCountAsync()
    {
        using var context = await _dbFactory.CreateDbContextAsync();
        return await context.MatchTrainingEntries
            .CountAsync(e => e.IsFeedback);
    }
}