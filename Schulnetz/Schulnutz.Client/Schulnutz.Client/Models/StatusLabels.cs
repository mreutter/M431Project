namespace Schulnetz.Client.Models;

/// <summary>
/// public static class: StatusId -> Text.
/// </summary>
public static class StatusLabels
{
    public static string Label(int statusId) => statusId switch
    {
        1 => "Pending",
        2 => "Approved",
        3 => "Rejected",
        _ => $"Status#{statusId}"
    };
}
