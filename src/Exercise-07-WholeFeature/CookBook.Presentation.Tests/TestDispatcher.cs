using System.Runtime.CompilerServices;
using Microsoft.Maui.Dispatching;

namespace CookBook.Presentation.Tests;

/// <summary>
/// A binding redraws the page through a dispatcher of the platform. The tests have no platform, so this one runs everything at once.
/// </summary>
internal class TestDispatcher : IDispatcher, IDispatcherProvider
{
    [ModuleInitializer]
    internal static void Initialize() => DispatcherProvider.SetCurrent(new TestDispatcher());

    public bool IsDispatchRequired => false;

    public bool Dispatch(Action action)
    {
        action();
        return true;
    }

    public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();

    public IDispatcherTimer CreateTimer() => throw new NotSupportedException();

    public IDispatcher GetForCurrentThread() => this;
}
