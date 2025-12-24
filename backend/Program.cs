var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/git-init", () =>
{
    return "git init - initializes a repository";
});

app.Run();

