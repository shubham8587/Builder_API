using TableAPI.BAL;
using TableAPI.Common;
using TableAPI.DAL;
using TableAPI.Interface;
using Serilog;

// ================= SERILOG CONFIG =================
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File(
        "Logs/log-.txt",
        rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

// ⭐ Attach Serilog
builder.Host.UseSerilog();

// ================= SERVICES =================
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<DbConnectionFactory>();
builder.Services.AddScoped<ProductDAL>();
builder.Services.AddScoped<ProductBAL>();
builder.Services.AddScoped<IDbExecutor, DbExecutor>();
builder.Services.AddScoped<DbDesignerBAL>();
builder.Services.AddScoped<DbDesignerDAL>();
builder.Services.AddScoped<IFormDAL, FormDAL>();
builder.Services.AddScoped<IFormBAL, FormBAL>();

// ================= CORS =================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact",
        policy =>
        {
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// ================= PIPELINE =================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("AllowReact");

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();