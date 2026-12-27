namespace CookBook.Presentation.Services;

public interface INavigationService
{
    Task GoToAsync(string route);
    Task GoBackAsync();
}

public class NavigationService : INavigationService
{
    public Task GoToAsync(string route) => Shell.Current.GoToAsync(route);

    public Task GoBackAsync() => Shell.Current.GoToAsync("..");
}
