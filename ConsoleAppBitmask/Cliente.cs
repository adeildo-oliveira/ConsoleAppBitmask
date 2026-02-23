using ConsoleAppBitmask;

public struct Cliente
{
    public Guid CorrelationId { get; init; }
    public string Email { get; init; }
    public string CpfCnpj { get; init; }
    public string Telefone { get; init; }
    public MatchFields MatchFlags { get; private set; }

    public Cliente CalcularFlags()
    {
        MatchFlags = MatchFields.None;

        if (Guid.Empty != CorrelationId)
            MatchFlags |= MatchFields.CorrelationId;

        if (!string.IsNullOrWhiteSpace(Email))
            MatchFlags |= MatchFields.Email;

        if (!string.IsNullOrWhiteSpace(Telefone))
            MatchFlags |= MatchFields.Telefone;

        if (!string.IsNullOrWhiteSpace(CpfCnpj))
            MatchFlags |= MatchFields.CpfCnpj;

        return this;
    }
}