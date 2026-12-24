public Result UpdateName(RecipeName newName)
{
    if (Name != newName)
    {
        Name = newName;
    }

    return Result.Success();
}
