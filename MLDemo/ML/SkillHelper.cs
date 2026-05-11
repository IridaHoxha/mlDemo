using MLDemo.ML.DTOs;

namespace MLDemo.ML;

public static class SkillHelper
{
    public static string Normalize(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        return string.Join(" ", input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeToken)
            .Where(t => !string.IsNullOrWhiteSpace(t)));
    }

    public static string NormalizeToken(string token)
    {
        token = token.Trim().ToLowerInvariant();
        return token switch
        {
            ".net" => "dotnet",
            "dotnet" => "dotnet",
            "asp.net" => "dotnet",
            "aspnet" => "dotnet",
            "asp.netcore" => "dotnet",
            "aspnetcore" => "dotnet",

            "c#" => "csharp",
            "js" => "javascript",
            "ts" => "typescript",

            "ml" => "machinelearning",
            "machine-learning" => "machinelearning",
            "machinelearning" => "machinelearning",

            "ui/ux" => "uiux",
            "uiux" => "uiux",

            "database" => "sql",
            "databases" => "sql",

            "rest" => "api",
            "restful" => "api",

            "oop" => "objectoriented",
            "object-oriented" => "objectoriented",

            "skill" => string.Empty,
            _ => token
        };
    }

    public static float GetOverlapRatio(string candidate, string job)
    {
        var cSet = Tokenize(candidate);
        var jSet = Tokenize(job);
        if (jSet.Count == 0) return 0f;
        return (float)cSet.Intersect(jSet, StringComparer.OrdinalIgnoreCase).Count() / jSet.Count;
    }

    public static float GetOverlapCount(string candidate, string job)
    {
        var cSet = Tokenize(candidate);
        var jSet = Tokenize(job);
        return cSet.Intersect(jSet, StringComparer.OrdinalIgnoreCase).Count();
    }

    private static HashSet<string> Tokenize(string? text) =>
        (text ?? string.Empty)
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(NormalizeToken)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public static void ComputeFeatures(MatchData row)
    {
        row.CandidateSkills = Normalize(row.CandidateSkills);
        row.JobRequiredSkills = Normalize(row.JobRequiredSkills);
        row.OverlapCount = GetOverlapCount(row.CandidateSkills, row.JobRequiredSkills);
        row.OverlapRatio = GetOverlapRatio(row.CandidateSkills, row.JobRequiredSkills);
    }
}