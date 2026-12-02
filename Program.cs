using jk7testorg.Common;
using Humanizer;
using Serilog;

var startedAt = DateTime.UtcNow;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog((ctx, cfg) => cfg.WriteTo.Console());
var app = builder.Build();
app.UseSerilogRequestLogging();

var prefix = Environment.GetEnvironmentVariable("URL_PREFIX");
if (!string.IsNullOrEmpty(prefix)) app.UsePathBase(prefix);

app.UseDefaultFiles();   // / -> index.html
app.UseStaticFiles();    // wwwroot/*

var tasks = new List<TaskItem>();
var nextId = 1;

app.MapGet("/health", () => Results.Ok(new { status = "UP" }));
app.MapGet("/api/info", () => Results.Ok(new
{
    environment = Environment.GetEnvironmentVariable("APP_ENV") ?? "local",
    deployedAt = DateTime.UtcNow,
    uptime = (DateTime.UtcNow - startedAt).Humanize(2),
    title = "pipeline_test_successful".Humanize(LetterCasing.Title),
    privateLib = Greeter.Hello("DSSP")
}));
app.MapGet("/api/tasks", () => tasks);
app.MapPost("/api/tasks", (NewTask t) =>
{
    var item = new TaskItem(nextId++, t.Title, t.Priority, "todo");
    tasks.Add(item);
    return Results.Ok(item);
});
app.MapPut("/api/tasks/{id:int}", (int id, StatusUpdate s) =>
{
    var i = tasks.FindIndex(x => x.Id == id);
    if (i < 0) return Results.NotFound();
    tasks[i] = tasks[i] with { Status = s.Status };
    return Results.Ok(tasks[i]);
});
app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
    tasks.RemoveAll(x => x.Id == id);
    return Results.NoContent();
});

app.Run();

record TaskItem(int Id, string Title, string Priority, string Status);
record NewTask(string Title, string Priority);
record StatusUpdate(string Status);
