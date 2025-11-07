namespace Ejercicio2IA.Models;

public class Proceso
{
    public int IdProceso { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    // Navigation property
    public ICollection<Subproceso> Subprocesos { get; set; } = new List<Subproceso>();
}
