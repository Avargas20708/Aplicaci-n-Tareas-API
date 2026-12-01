using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace API_VargasAnaCarolina.Contracts;
/// <summary>El Id lo asigna el servidor y no forma parte de los datos editables.</summary>
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class TaskInput
{
    [Required(ErrorMessage = "El título es obligatorio."), StringLength(120, ErrorMessage = "El título admite como máximo 120 caracteres.")]
    public string Title { get; set; } = "";

    [StringLength(2000, ErrorMessage = "La descripción admite como máximo 2000 caracteres.")]
    public string? Description { get; set; } = "";

    [Required(ErrorMessage = "Indique si la tarea está completada (true o false).")]
    public bool? IsCompleted { get; set; }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public class TaskStatusInput
{
    [Required(ErrorMessage = "Indique el estado de la tarea (true o false).")]
    public bool? IsCompleted { get; set; }
}
