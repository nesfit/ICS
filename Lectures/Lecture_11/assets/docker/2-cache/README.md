# 2. An image for a .NET application

```sh
docker build -t recipes .
docker run --rm -p 8082:8080 recipes
```

Open <http://localhost:8082>.

1. Change the text in `Program.cs` and build again. `dotnet restore` is `CACHED`, because `Recipes.csproj` is the same.
2. Move `COPY . ./` above `dotnet restore` and try it again. Now every change downloads the packages.

The SDK can build an image without a `Dockerfile` too: `dotnet publish -t:PublishContainer`.
