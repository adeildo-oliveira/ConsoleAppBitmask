namespace ConsoleAppBitmask;

[Flags]
public enum MatchFields
{
    None = 0,
    CorrelationId = 1, // 0001
    Email = 2, // 0010
    Telefone = 4, // 0100
    CpfCnpj = 8 // 1000
}