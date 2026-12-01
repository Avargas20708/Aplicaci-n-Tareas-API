using System.ComponentModel.DataAnnotations;

namespace API_VargasAnaCarolina.Models;
/// <summary>Entidad solicitada. El alias TaskEntity evita confundirla con Task asíncrono.</summary>
public class Task
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Title { get; set; } = "";

    [StringLength(2000)]
    public string Description { get; set; } = "";
    public bool IsCompleted { get; set; }
}
