namespace CalisteniaLab.Models;

public enum ExerciseCategory
{
    Estaticos,
    Basicos,
    StreetLifting,
    Freestyle,
    Empuje,
    Traccion,
    Piernas,
    Core,
    Movilidad,
    Yoga,
    Flexibilidad
}

public enum DifficultyLevel
{
    Principiante,
    Intermedio,
    Avanzado,
    Elite
}

public class Exercise
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public ExerciseCategory Category { get; set; }
    public string SectionTag { get; set; } = "Estáticos"; // "Estáticos", "Básicos", "Street Lifting", "Freestyle"
    public DifficultyLevel Difficulty { get; set; }
    public string TargetMuscles { get; set; } = string.Empty;
    public string SecondaryMuscles { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RecommendedSets { get; set; } = 4;
    public string RecommendedDose { get; set; } = "8-10 reps";
    public List<string> Instructions { get; set; } = new();
    public List<string> Tips { get; set; } = new();
    public string ProgressionPrevious { get; set; } = string.Empty;
    public string ProgressionNext { get; set; } = string.Empty;
    public string Icon { get; set; } = "⚡";
}
