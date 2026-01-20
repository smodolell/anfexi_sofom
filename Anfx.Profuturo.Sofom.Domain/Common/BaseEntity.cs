namespace Anfx.Profuturo.Sofom.Domain.Common;

public abstract class BaseEntity
{
    public int Id { get; set; }
    //private readonly List<object> _domainEvents = new();
    //public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();
    //public void AddDomainEvent(object @event) => _domainEvents.Add(@event); public void ClearDomainEvents() => _domainEvents.Clear();

}
