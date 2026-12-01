using API_VargasAnaCarolina.Data;
using API_VargasAnaCarolina.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions { Args = args, WebRootPath = Path.Combine(AppContext.BaseDirectory, "wwwroot") });
builder.Services.AddDbContext<TasksContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("TasksConnection")));
builder.Services.AddSingleton<StaticTokenFilter>();
builder.Services.AddControllers().ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(new ValidationProblemDetails(context.ModelState.ToDictionary(x => x.Key, x => x.Value!.Errors.Select(e => e.ErrorMessage.StartsWith("El ") || e.ErrorMessage.StartsWith("La ") || e.ErrorMessage.StartsWith("Indique ") ? e.ErrorMessage : "Verifique el formato JSON y el tipo de dato del campo.").Distinct().ToArray())) { Status = 400, Title = "Datos inválidos", Detail = "Revise los campos indicados antes de guardar." }));
builder.Services.AddProblemDetails();
var app = builder.Build();
app.UseExceptionHandler(a => a.Run(async context =>
{
    var feature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>();
    app.Logger.LogError(feature?.Error, "Error en la solicitud {Referencia}", context.TraceIdentifier);
    await Results.Problem(statusCode: 500, title: "No se pudo completar la operación", detail: "Intente nuevamente. Si el problema continúa, consulte a la persona administradora.", extensions: new Dictionary<string, object?> { { "referencia", context.TraceIdentifier } }).ExecuteAsync(context);
}));
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/api"))
        context.Response.Headers.CacheControl = "no-store";
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
// El token se comprueba al iniciar, incluso antes de recibir solicitudes.
app.Services.GetRequiredService<StaticTokenFilter>();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TasksContext>();
    await db.Database.EnsureCreatedAsync();
}

app.Run();
public partial class Program
{
}
