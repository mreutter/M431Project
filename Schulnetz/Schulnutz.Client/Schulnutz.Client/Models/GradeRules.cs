namespace Schulnetz.Client.Models;

/// <summary>
/// public static class: UI-Regeln (User Story: Noten nur 0.5 Schritte).
/// </summary>
public static class GradeRules
{
    public static bool IsHalfStep(double value)
    {
        var d = value * 2.0;
        return Math.Abs(d - Math.Round(d)) < 1e-9;
    }
}
