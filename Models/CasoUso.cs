namespace Ejercicio2IA.Models;

public class CasoUso
{
    public int IdCasoUso { get; set; }

    public int IdSubproceso { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string? Descripcion { get; set; }

    public string? ActorPrincipal { get; set; }

    public short? TipoCasoUso { get; set; } // 1, 2, or 3

    public string? Precondiciones { get; set; }

    public string? Postcondiciones { get; set; }

    public string? CriteriosDeAceptacion { get; set; }

    // Navigation property
    public Subproceso Subproceso { get; set; } = null!;
}
