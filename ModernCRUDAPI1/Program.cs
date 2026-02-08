
using Microsoft.EntityFrameworkCore;
using ModernCRUDAPI1.Data;
using ModernCRUDAPI1.Repositories;
using ModernCRUDAPI1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(Options => Options.UseSqlServer(builder.Configuration.GetConnectionString("constr")));
//builder.Services.AddDbContext<TestDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("constr")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserServices, UserServices>();
var app = builder.Build();
app.UseExceptionHandler(ApplicationBuilder =>
{
    ApplicationBuilder.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "applications/json";
        await context.Response.WriteAsJsonAsync(new { message = "Internal server Error" });
    });
});
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
