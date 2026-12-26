namespace Lecture07.Final;

#region message
public record IngredientsChangedMessage;
#endregion

#region navigation
public interface INavigationService
{
    Task GoToAsync(string route);
    Task GoBackAsync();
}
#endregion
