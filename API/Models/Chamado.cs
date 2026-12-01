namespace API.Models;

public class Chamado
{
    public int Id { get; set; }
    public string? Descricao { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.Now;
    public string? Status { get; set; } = "Aberto";

    internal static object? Where(string status, string v)
    {
        throw new NotImplementedException();
    }

    internal object? Where(object chamado, bool v)
    {
        throw new NotImplementedException();
    }
}
