public class EfRepository<TAggregate>(CookBookDbContext dbContext) : IRepository<TAggregate>
    where TAggregate : class, IAggregateRoot
{
    protected readonly DbSet<TAggregate> DbSet = dbContext.Set<TAggregate>();

    public virtual async Task<TAggregate?> GetByIdAsync(Guid id)
        => await DbSet.SingleOrDefaultAsync(aggregate => aggregate.Id == id);

    public void Add(TAggregate aggregate) => DbSet.Add(aggregate);

    public void Delete(TAggregate aggregate) => DbSet.Remove(aggregate);
}
