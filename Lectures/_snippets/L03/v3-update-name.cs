public Result UpdateName(RecipeName newName)
{
    if (Name != newName)
    {
        RaiseEvent(new RecipeNameUpdatedEvent(Id, Name.Value, newName.Value));
        Name = newName;
    }

    return Result.Success();
}
