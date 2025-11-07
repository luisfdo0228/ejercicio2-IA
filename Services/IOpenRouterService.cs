namespace Ejercicio2IA.Services;

public interface IOpenRouterService
{
    Task<string> AnalyzeRequirements(string requirements);
}
