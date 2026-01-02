namespace Schulnetz.Client.Models;

/// <summary>
/// public class: Standard-Response für Listen: { id, dto }.
/// </summary>
public class ApiWrap<TDto>
{
    public int Id { get; set; }
    public TDto Dto { get; set; } = default!;
}
