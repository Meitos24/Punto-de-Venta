using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast")
.WithOpenApi();

app.MapGet("/salud", () =>
{
    var cadena = builder.Configuration.GetConnectionString("PuntoVenta");
    using var conexion = new MySqlConnection(cadena);
    conexion.Open();
    var cmd = new MySqlCommand("SELECT DATABASE()", conexion);
    return cmd.ExecuteScalar();
});

app.MapGet("/productos", () =>
{
    string queryString = "SELECT * FROM productos;";
    var cadena = builder.Configuration.GetConnectionString("PuntoVenta");
    using var conexion = new MySqlConnection(cadena);
    conexion.Open();

    MySqlCommand cmd = new MySqlCommand(queryString, conexion);
    using MySqlDataReader reader = cmd.ExecuteReader();

    List<Producto> productos = new List<Producto>();
    
    while (reader.Read())
    {
        productos.Add(new Producto(
            id: reader.GetInt32("id"),
            nombre: reader.GetString("nombre"),
            precio: reader.GetDecimal("precio"),
            stock: reader.GetInt32("stock")
        ));
    }
    
    return productos;
});

app.MapPost("/productos", async (ProductoNuevo p) =>
{
    if (!p.EsValido()) return Results.BadRequest("El producto no es válido");
    
    try
    {
        var cadena = builder.Configuration.GetConnectionString("PuntoVenta");
        using var connection = new MySqlConnection(cadena);
        await connection.OpenAsync();
        using var command = new MySqlCommand("INSERT INTO productos (nombre, precio, stock) VALUES (@nombre, @precio, @stock)", connection);
        command.Parameters.AddWithValue("@nombre", p.nombre);
        command.Parameters.AddWithValue("@precio", p.precio);
        command.Parameters.AddWithValue("@stock", p.stock);

        await command.ExecuteNonQueryAsync();
    }
    catch (MySqlException e)
    {
        if (e.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) return Results.Conflict("El nombre del producto está duplicado");
        throw;
    }

    return Results.Ok();
});

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}

record Producto(int id, string nombre, decimal precio, int stock);

public record ProductoNuevo(string nombre, decimal precio, int stock)
{
    public bool EsValido()
    {
        return !string.IsNullOrWhiteSpace(nombre) && precio > 0 && stock >= 0;
    }
}