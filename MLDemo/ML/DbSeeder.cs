using MLDemo.ML.Data;

namespace MLDemo.ML;

public static class DbSeeder
{
    public static async Task SeedAsync(MLDemoDbContext context)
    {
        if (context.MatchTrainingEntries.Any()) 
            return;

        var entries = new List<MatchTrainingEntry>
        {
            // Good matches
            new() { CandidateSkills = "csharp dotnet sql backend",       JobRequiredSkills = "csharp dotnet backend api sql",        IsGoodMatch = true },
            new() { CandidateSkills = "csharp dotnet api",               JobRequiredSkills = "csharp dotnet backend api sql",        IsGoodMatch = true },
            new() { CandidateSkills = "csharp dotnet backend api sql",   JobRequiredSkills = "csharp dotnet backend api sql",        IsGoodMatch = true },
            new() { CandidateSkills = "dotnet sql api csharp",           JobRequiredSkills = "csharp dotnet backend api",            IsGoodMatch = true },
            new() { CandidateSkills = "csharp javascript dotnet",        JobRequiredSkills = "csharp dotnet backend api",            IsGoodMatch = true },
            new() { CandidateSkills = "javascript react typescript",     JobRequiredSkills = "javascript react frontend typescript", IsGoodMatch = true },
            new() { CandidateSkills = "react typescript frontend",       JobRequiredSkills = "javascript react frontend typescript", IsGoodMatch = true },
            new() { CandidateSkills = "javascript css html frontend",    JobRequiredSkills = "javascript react frontend typescript", IsGoodMatch = true },
            new() { CandidateSkills = "python machinelearning sql data", JobRequiredSkills = "python machinelearning data sql",      IsGoodMatch = true },
            new() { CandidateSkills = "machinelearning python",          JobRequiredSkills = "python machinelearning data sql",      IsGoodMatch = true },
            new() { CandidateSkills = "figma uiux design photoshop",     JobRequiredSkills = "figma uiux design frontend",          IsGoodMatch = true },
            new() { CandidateSkills = "uiux design figma",               JobRequiredSkills = "figma uiux design frontend",          IsGoodMatch = true },
            new() { CandidateSkills = "dotnet csharp sql api backend",   JobRequiredSkills = "csharp dotnet sql api",               IsGoodMatch = true },
            new() { CandidateSkills = "csharp sql dotnet",               JobRequiredSkills = "csharp dotnet sql api",               IsGoodMatch = true },
            new() { CandidateSkills = "typescript javascript react css", JobRequiredSkills = "typescript react css frontend",       IsGoodMatch = true },

            // Bad matches
            new() { CandidateSkills = "figma uiux design",               JobRequiredSkills = "csharp dotnet backend api sql",       IsGoodMatch = false },
            new() { CandidateSkills = "python machinelearning data",     JobRequiredSkills = "csharp dotnet backend api sql",       IsGoodMatch = false },
            new() { CandidateSkills = "javascript react frontend",       JobRequiredSkills = "csharp dotnet backend api sql",       IsGoodMatch = false },
            new() { CandidateSkills = "java spring backend",             JobRequiredSkills = "csharp dotnet backend api sql",       IsGoodMatch = false },
            new() { CandidateSkills = "csharp dotnet backend",           JobRequiredSkills = "javascript react frontend typescript",IsGoodMatch = false },
            new() { CandidateSkills = "python data sql",                 JobRequiredSkills = "javascript react frontend typescript",IsGoodMatch = false },
            new() { CandidateSkills = "figma uiux",                      JobRequiredSkills = "javascript react frontend typescript",IsGoodMatch = false },
            new() { CandidateSkills = "csharp dotnet backend",           JobRequiredSkills = "python machinelearning data sql",     IsGoodMatch = false },
            new() { CandidateSkills = "javascript react",                JobRequiredSkills = "python machinelearning data sql",     IsGoodMatch = false },
            new() { CandidateSkills = "csharp dotnet backend",           JobRequiredSkills = "figma uiux design frontend",         IsGoodMatch = false },
            new() { CandidateSkills = "python data sql",                 JobRequiredSkills = "figma uiux design frontend",         IsGoodMatch = false },
            new() { CandidateSkills = "javascript react",                JobRequiredSkills = "csharp dotnet sql api",              IsGoodMatch = false },
            new() { CandidateSkills = "figma uiux",                      JobRequiredSkills = "csharp dotnet sql api",              IsGoodMatch = false },
            new() { CandidateSkills = "python machinelearning",          JobRequiredSkills = "csharp dotnet sql api",              IsGoodMatch = false },
            new() { CandidateSkills = "csharp sql dotnet",               JobRequiredSkills = "typescript react css frontend",      IsGoodMatch = false },
        };

        context.MatchTrainingEntries.AddRange(entries);
        await context.SaveChangesAsync();
    }
}