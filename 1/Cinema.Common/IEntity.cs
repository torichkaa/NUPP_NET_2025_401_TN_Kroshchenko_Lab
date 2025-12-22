using System;

namespace Cinema.Common
{
    // інтерфейс сутності з Id
    public interface IEntity
    {
        Guid Id { get; set; }
    }
}
