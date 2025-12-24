var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/git- push", () =>
{
    return "git push - uploads commits";
});

app.Run();

