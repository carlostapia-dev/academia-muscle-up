namespace CalisteniaLab.Models;

public class AthleteAssessment
{
    public int PullUps { get; set; }
    public int Dips { get; set; }
    public int PushUps { get; set; }
    public int Squats { get; set; }
    public int PlankSeconds { get; set; }

    public int TotalScore => (PullUps * 4) + (Dips * 3) + (PushUps * 2) + Squats + (PlankSeconds / 3);

    public string RankTier
    {
        get
        {
            var score = TotalScore;
            if (score >= 350) return "Rango S - Bestia de las Barras";
            if (score >= 230) return "Rango A - Atleta Avanzado";
            if (score >= 100) return "Rango B - Guerrero Calisténico";
            return "Rango C - Iniciado";
        }
    }

    public string RankBadgeColor
    {
        get
        {
            var score = TotalScore;
            if (score >= 350) return "#f59e0b"; // gold/amber
            if (score >= 230) return "#8b5cf6"; // purple
            if (score >= 100) return "#3b82f6"; // blue
            return "#10b981"; // green
        }
    }

    public string Recommendation
    {
        get
        {
            if (PullUps < 5)
            {
                return "Tu eslabón más débil es la tracción. Enfócate en dominadas australianas, negativas de dominadas y remos en barra.";
            }
            if (Dips < 8)
            {
                return "Debes potenciar la fuerza de empuje vertical con fondos en paralelas asistidos y flexiones diamante.";
            }
            if (PlankSeconds < 45)
            {
                return "Fortalece tu cadena central con Hollow Body, planchas con antebrazos y elevaciones de rodillas.";
            }
            if (TotalScore >= 350)
            {
                return "¡Felicidades! Tienes base sólida para progresiones estáticas de élite: Muscle-up estricto, Front Lever y Straddle Planche.";
            }
            if (TotalScore >= 230)
            {
                return "Tienes una base general sólida. Consolida la técnica y progresa gradualmente hacia variantes más exigentes, sin sacrificar el control.";
            }
            return "Construye una base equilibrada con repeticiones controladas, rangos cómodos y progresión gradual antes de priorizar trucos avanzados.";
        }
    }
}
