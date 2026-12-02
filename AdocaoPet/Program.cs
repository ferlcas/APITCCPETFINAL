using AdocaoPet.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("ConexaoSomee")));

builder.Services.AddControllers();   // <- registra os controllers
builder.Services.AddOpenApi();       // (pode variar, veja a observação abaixo)

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();                // <- ativa as rotas dos controllers

app.Run();