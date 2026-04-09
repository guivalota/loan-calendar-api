var builder = WebApplication.CreateBuilder(args);

// 🔹 Serviços
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 Injeção de dependência
builder.Services.AddScoped<CalendarService>();

var app = builder.Build();

// 🔹 Middlewares
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "LoanCalendar API v1");
    c.RoutePrefix = ""; // 🔥 Swagger abre direto na raiz
});

app.UseHttpsRedirection();

app.UseAuthorization();

// 🔹 Mapear controllers
app.MapControllers();

app.Run();
