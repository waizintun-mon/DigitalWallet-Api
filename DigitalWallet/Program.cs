using DigitalWallet.BL;
using DigitalWallet.BL.Extensions;
using DigitalWallet.DA;
using DigitalWallet.DA.Extensions;
using DigitalWallet.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;
using Serilog;


Log.Logger = new LoggerConfiguration()
           .MinimumLevel.Debug()
           .WriteTo.Console()
           .WriteTo.File("logs/myapp.txt", rollingInterval: RollingInterval.Day)
           .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    // Add services to the container.
    builder.Services.AddSerilog();

    builder.Services.AddControllers();

    //builder.Services.AddDbContext<AppDbContext>(opt =>
    //{
    //    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConnection"));
    //});
    builder.Services.AddDataAccess(builder.Configuration);
    builder.Services.AddServices();
   
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    //builder.Services.AddScoped<DigitalWallet.Middlewares.ErrorHandlingMiddleware>();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
  //  app.UseMiddleware<DigitalWallet.Middlewares.ErrorHandlingMiddleware>(); 
    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch(Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectly");
}
finally
{
    Log.CloseAndFlush();
}