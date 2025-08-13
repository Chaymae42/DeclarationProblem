// src/Core/Declaration.Domain/Common/BaseEntity.cs
namespace Declaration.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; protected set; }
    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; protected set; }

    public void Touch() => UpdatedAt = DateTime.UtcNow;
}
