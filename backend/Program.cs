var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/git-add", () =>
{
    return "git add - stages changes";
});

app.Run();

