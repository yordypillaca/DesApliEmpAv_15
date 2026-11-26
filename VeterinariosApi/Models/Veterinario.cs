namespace VeterinariosApi.Models;

public class Veterinario
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Colegiatura { get; set; } = null!;

    public string Especialidad { get; set; } = null!;
}
