using DomainDrivenDesign.Domain.Entities;

public abstract class AggregateRoot : Entity
{
    protected AggregateRoot() : base()
    {
    }

    protected AggregateRoot(Guid id) : base(id)
    {
    }
}