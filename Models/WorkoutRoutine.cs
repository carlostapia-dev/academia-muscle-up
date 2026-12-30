namespace CalisteniaLab.Models;

public class RoutineExercise
{
    public string ExerciseId { get; set; } = string.Empty;
    public string ExerciseName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Sets { get; set; } = 4;
    public string RepsOrDuration { get; set; } = "8-10 reps";
    public int RestSeconds { get; set; } = 90;
    public string Notes { get; set; } = string.Empty;
    public string RirRecommendation { get; set; } = "RIR 1-2";
    public bool[] CompletedSets { get; set; } = Array.Empty<bool>();

    public void InitSets()
    {
        CompletedSets = new bool[Sets];
    }
}

public class TrickWeeklyDay
{
    public string DayName { get; set; } = string.Empty;
    public string Focus { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<RoutineExercise> Exercises { get; set; } = new();
}

public class WorkoutRoutine
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public DifficultyLevel Level { get; set; }
    public string CategoryTag { get; set; } = "Estáticos";
    public string EstimatedDuration { get; set; } = "50 min";
    public string Goal { get; set; } = string.Empty;
    public string Icon { get; set; } = "🎯";
    public string BadgeColor { get; set; } = "primary";
    public string Prerequisites { get; set; } = string.Empty;
    public List<RoutineExercise> Exercises { get; set; } = new();
    public List<TrickWeeklyDay> WeeklySchedule { get; set; } = new();
}
