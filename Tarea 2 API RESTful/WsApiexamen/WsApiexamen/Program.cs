using Microsoft.EntityFrameworkCore;
using WsApiexamen.Data;
var builder = WebApplication.CreateBuilder(args);
// EF
builder.Services.AddDbContext<BdiExamenContext>(opts =>
    opts.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
//services
builder.Services.AddScoped<WsApiexamen.Services.IExamenService, WsApiexamen.Services.ExamenService>();
// Controllers
builder.Services.AddControllers();
// CORS para Angular (puerto por defecto del ng serve)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
// (Opcional) Authorization
builder.Services.AddAuthorization();
// Swagger UI (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowAngularDev");
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
