var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/git-commit", () =>
{
    return "git commit - creates shapshot";
});

app.Run();

