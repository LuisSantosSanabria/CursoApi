using BibliotecaAPi.Datos;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);
// area de servicios
builder.Services.AddAutoMapper(typeof(Program));
// busca las conf q contiene en la clase progra de tod el pryec

//builder.Services.AddControllers().AddJsonOptions(opciones => 
//opciones.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);
// con el pach reem lo de arriba
builder.Services.AddControllers().AddNewtonsoftJson();

// voy a configuar el servicio application DbContext para reutilizarlo en cualquier parte de la app
builder.Services.AddDbContext<ApplicationDbContext>(opciones => 
opciones.UseSqlServer("name=DefaultConnection"));

var app = builder.Build();

// area de middlewares
app.MapControllers();


app.Run();
