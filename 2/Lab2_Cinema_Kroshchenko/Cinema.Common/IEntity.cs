using System;

namespace Cinema.Common;

/// <summary>
/// Мінімальний контракт для сутностей з ідентифікатором.
/// </summary>
public interface IEntity
{
    Guid Id { get; set; }
}
