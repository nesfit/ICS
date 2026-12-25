private Ingredient(Guid id, string name, string? description, ImageUrl? imageUrl) : base(id)
{
    Name =  name;
    Description = description;
    ImageUrl = imageUrl;
}
