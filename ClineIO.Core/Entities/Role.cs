namespace ClineIO.Core.Entities;

/// <summary>
/// Perfil de acesso. Os registros ficam na tabela Roles do banco.
/// </summary>
public class Role : BaseEntity
{
    protected Role() { }

    public string Name { get; private set; } = string.Empty;
}
