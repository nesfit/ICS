using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Infrastructure;

/// <summary>
/// Writes the model as a Mermaid diagram. GitHub and Azure DevOps wiki can draw it.
/// </summary>
public static class ErDiagram
{
    #region er
    public static string Create(DbContext dbContext)
    {
        var text = new StringBuilder("erDiagram\n");
        foreach (var entity in dbContext.Model.GetEntityTypes())
        {
            text.Append($"    {entity.GetTableName()} {{\n");
            foreach (var property in entity.GetProperties())
                text.Append($"        {property.GetColumnType()} {property.GetColumnName()}{Key(property)}\n");
            text.Append("    }\n");

            foreach (var key in entity.GetForeignKeys())
                text.Append($"    {key.PrincipalEntityType.GetTableName()} ||--o{{ {entity.GetTableName()} : \"{key.DeleteBehavior}\"\n");
        }
        return text.ToString();
    }
    #endregion

    private static string Key(Microsoft.EntityFrameworkCore.Metadata.IReadOnlyProperty property)
        => property.IsPrimaryKey() ? " PK" : property.IsForeignKey() ? " FK" : "";
}
