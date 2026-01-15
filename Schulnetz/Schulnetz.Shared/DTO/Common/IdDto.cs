namespace Schulnetz.Shared.DTO.Common;

/// <summary>
/// public class: Wrapper für Listen-Responses { id, dto }.
/// Liegt im Shared-Projekt, damit WebAPI und Services es ohne extra Referenzen nutzen können.
/// </summary>
public class IdDto<T>
{
    public int Id { get; set; }
    public T Dto { get; set; } = default!;
}
