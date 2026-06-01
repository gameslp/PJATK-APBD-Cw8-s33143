using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s33143.Context;
using PJATK_APBD_Cw8_s33143.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<IDbService, DbService>();
builder.Services.AddDbContext<MyDbContext>(opt =>
{
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")
    );
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(opt => opt.SwaggerEndpoint("/openapi/v1.json", "V1"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();

