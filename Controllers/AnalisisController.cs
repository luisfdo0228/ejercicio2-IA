using Ejercicio2IA.Data;
using Ejercicio2IA.Models;
using Ejercicio2IA.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Ejercicio2IA.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalisisController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IOpenRouterService _openRouterService;
    private readonly ILogger<AnalisisController> _logger;

    public AnalisisController(
        ApplicationDbContext context,
        IOpenRouterService openRouterService,
        ILogger<AnalisisController> logger)
    {
        _context = context;
        _openRouterService = openRouterService;
        _logger = logger;
    }

    [HttpPost("analizar")]
    public async Task<IActionResult> AnalizarRequerimientos([FromBody] RequerimientoRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Texto))
            {
                return BadRequest(new { error = "El texto de requerimientos es obligatorio" });
            }

            _logger.LogInformation($"Analizando requerimientos: {request.Texto.Substring(0, Math.Min(100, request.Texto.Length))}...");

            // 1. Llamar a la IA para analizar
            var jsonResponse = await _openRouterService.AnalyzeRequirements(request.Texto);

            _logger.LogInformation($"Respuesta de IA: {jsonResponse}");

            // 2. Parsear el JSON
            var analisisResult = JsonSerializer.Deserialize<AnalisisResult>(jsonResponse, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (analisisResult == null || analisisResult.Procesos == null || analisisResult.Procesos.Count == 0)
            {
                return BadRequest(new { error = "No se pudo parsear la respuesta de la IA o no contiene procesos" });
            }

            // 3. Guardar en la base de datos
            foreach (var procesoDto in analisisResult.Procesos)
            {
                var proceso = new Proceso
                {
                    Nombre = procesoDto.Nombre,
                    Descripcion = procesoDto.Descripcion,
                    Subprocesos = new List<Subproceso>()
                };

                if (procesoDto.Subprocesos != null)
                {
                    foreach (var subprocesoDto in procesoDto.Subprocesos)
                    {
                        var subproceso = new Subproceso
                        {
                            Nombre = subprocesoDto.Nombre,
                            Descripcion = subprocesoDto.Descripcion,
                            CasosUso = new List<CasoUso>()
                        };

                        if (subprocesoDto.CasosUso != null)
                        {
                            foreach (var casoUsoDto in subprocesoDto.CasosUso)
                            {
                                var casoUso = new CasoUso
                                {
                                    Nombre = casoUsoDto.Nombre,
                                    Descripcion = casoUsoDto.Descripcion,
                                    ActorPrincipal = casoUsoDto.ActorPrincipal,
                                    TipoCasoUso = casoUsoDto.TipoCasoUso,
                                    Precondiciones = casoUsoDto.Precondiciones,
                                    Postcondiciones = casoUsoDto.Postcondiciones,
                                    CriteriosDeAceptacion = casoUsoDto.CriteriosDeAceptacion
                                };

                                subproceso.CasosUso.Add(casoUso);
                            }
                        }

                        proceso.Subprocesos.Add(subproceso);
                    }
                }

                _context.Procesos.Add(proceso);
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Análisis guardado exitosamente en la base de datos");

            return Ok(new
            {
                mensaje = "Análisis completado exitosamente",
                procesos = analisisResult.Procesos.Count
            });
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error al parsear JSON de la IA");
            return BadRequest(new { error = "Error al procesar la respuesta de la IA", detalle = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al analizar requerimientos");
            return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
        }
    }

    [HttpGet("procesos")]
    public async Task<IActionResult> ObtenerProcesos()
    {
        try
        {
            var procesos = await _context.Procesos
                .Include(p => p.Subprocesos)
                .ThenInclude(s => s.CasosUso)
                .OrderByDescending(p => p.IdProceso)
                .ToListAsync();

            return Ok(procesos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener procesos");
            return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
        }
    }

    [HttpDelete("procesos/{id}")]
    public async Task<IActionResult> EliminarProceso(int id)
    {
        try
        {
            var proceso = await _context.Procesos.FindAsync(id);
            if (proceso == null)
            {
                return NotFound(new { error = "Proceso no encontrado" });
            }

            _context.Procesos.Remove(proceso);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Proceso eliminado exitosamente" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar proceso");
            return StatusCode(500, new { error = "Error interno del servidor", detalle = ex.Message });
        }
    }
}

// DTOs
public class RequerimientoRequest
{
    public string Texto { get; set; } = string.Empty;
}

public class AnalisisResult
{
    public List<ProcesoDto> Procesos { get; set; } = new();
}

public class ProcesoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public List<SubprocesoDto>? Subprocesos { get; set; }
}

public class SubprocesoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public List<CasoUsoDto>? CasosUso { get; set; }
}

public class CasoUsoDto
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string? ActorPrincipal { get; set; }
    public short? TipoCasoUso { get; set; }
    public string? Precondiciones { get; set; }
    public string? Postcondiciones { get; set; }
    public string? CriteriosDeAceptacion { get; set; }
}
