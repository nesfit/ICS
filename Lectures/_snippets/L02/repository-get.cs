public virtual async Task<TAggregate?> GetByIdAsync(Guid id)
    => await DbSet.SingleOrDefaultAsync(aggregate => aggregate.Id == id);
