using System.Text.Json;
using ConsoleAppBitmask;

var clientes = new List<Cliente>
{
    new Cliente()
    {
        CorrelationId =  Guid.NewGuid(),
        CpfCnpj = null,
        Email = "11999999999",
        Telefone = null
    }.CalcularFlags(),
    new Cliente()
    {
        CorrelationId =  Guid.NewGuid(),
        CpfCnpj = null,
        Email = "teste@noemail.com",
        Telefone = null
    }.CalcularFlags(),
    new Cliente
    {
        CorrelationId = Guid.NewGuid(),
        Email = null,
        CpfCnpj = null,
        Telefone = "11944444444"
    }.CalcularFlags()
    ,new Cliente
    {
        CorrelationId = Guid.NewGuid(),
        Email = null,
        CpfCnpj = null,
        Telefone = "11955555555"
    }.CalcularFlags(),
    new Cliente
    {
        CorrelationId = Guid.NewGuid(),
        CpfCnpj = "96325874125",
        Email = "teste@moemail.com",
        Telefone = "11963258741"
    }.CalcularFlags()
};

var filtro = MatchFields.CorrelationId | MatchFields.Telefone;

var preSelecionados = clientes
    .Where(c => c.MatchFlags == filtro && c.Telefone != "11955555555")
    .ToList();

Console.WriteLine($"{preSelecionados.Count} clientes selecionados");
Console.WriteLine($"{JsonSerializer.Serialize(preSelecionados)} :: clientes selecionados");