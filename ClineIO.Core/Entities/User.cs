namespace ClineIO.Core.Entities;

/// <summary>
/// Credenciais de acesso. Compartilha o Id com o Patient/Professional dono da conta (relação 1:1).
/// </summary>
public class User : BaseEntity
{
    protected User() { }

    public User(Guid id, string email, string passwordHash, Role role)
    {
        Id = id;
        Email = NormalizeEmail(email);
        PasswordHash = passwordHash;
        RoleId = role.Id;
    }

    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Guid RoleId { get; private set; }
    public Role? Role { get; private set; }

    public void ChangeEmail(string email)
    {
        Email = NormalizeEmail(email);
        ModifiedOn = DateTime.UtcNow;
    }

    public void ChangePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        ModifiedOn = DateTime.UtcNow;
    }

    public void Delete()
    {
        IsDeleted = true;
        ModifiedOn = DateTime.UtcNow;
    }

    public static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();
}
