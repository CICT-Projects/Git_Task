var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/git-status", () =>
{
    return "git status - show reposizotory state";
});

app.Run();

