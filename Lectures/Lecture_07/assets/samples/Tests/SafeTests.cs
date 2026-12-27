using Microsoft.Extensions.Logging.Abstractions;

namespace Lecture07.Tests;

public class SafeTests
{
    private readonly IIngredientRepository _repository = Substitute.For<IIngredientRepository>();

    private Safe.IngredientListViewModel CreateViewModel()
        => new(new IngredientService(_repository), NullLogger<Safe.IngredientListViewModel>.Instance);

    [Fact]
    public async Task Load_WhenDatabaseFails_ShowsMessage()
    {
        _repository.GetListAsync().Returns<List<IngredientListResponse>>(_ => throw new IOException("The disk is full."));
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Equal("Something went wrong. Please try it again.", viewModel.ErrorMessage);
    }

    [Fact]
    public async Task Load_AfterAFailure_ClearsTheMessage()
    {
        _repository.GetListAsync().Returns(
            _ => throw new IOException("The disk is full."),
            _ => new List<IngredientListResponse> { new(Guid.NewGuid(), "Salt", 0) });
        var viewModel = CreateViewModel();

        await viewModel.LoadCommand.ExecuteAsync(null);
        await viewModel.LoadCommand.ExecuteAsync(null);

        Assert.Null(viewModel.ErrorMessage);
        Assert.Single(viewModel.Ingredients);
    }
}
