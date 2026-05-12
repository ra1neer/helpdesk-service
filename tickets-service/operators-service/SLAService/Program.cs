var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var sla = new[]
{
    new { id = 1, level = "Critical", response = "2 hours" },
    new { id = 2, level = "Normal", response = "24 hours" }
};

app.MapGet("/sla", () => sla);

app.Run("http://localhost:5003");