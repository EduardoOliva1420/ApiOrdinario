var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "API Ordinario funcionando");

app.MapGet("/api/info", () => new {
    app = "ApiOrdinario",
    version = "2.0",
    mensaje = "Desplegada con Docker y GitHub Actions",
    fechaUtc = DateTime.UtcNow
});

var productos = new List<Producto> {
    new(1, "Teclado", 450m),
    new(2, "Mouse", 250m)
};

app.MapGet("/api/productos", () => productos);
app.MapPost("/api/productos", (Producto p) => {
    productos.Add(p);
    return Results.Created($"/api/productos/{p.Id}", p);
});


app.MapGet("/api/saludo", () => "Hola desde Azure");


app.Run();

record Producto(int Id, string Nombre, decimal Precio);