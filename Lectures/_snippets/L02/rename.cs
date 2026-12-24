public void Rename(string newName)
{
    CheckName(newName);
    Name = newName;
}

private static void CheckName(string name)
{
    if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < MinNameLength)
        throw new CookBookException($"Recipe name must have at least {MinNameLength} characters.");
}
