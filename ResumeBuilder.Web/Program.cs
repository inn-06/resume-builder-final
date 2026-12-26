using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using ResumeBuilder.Web.Data; // Убедись, что этот namespace совпадает с папкой Data
using Microsoft.Extensions.DependencyInjection; // Для CreateScope / GetRequiredService

var builder = WebApplication.CreateBuilder(args);

// --- НАЧАЛО ИЗМЕНЕНИЙ: УМНАЯ СТРОКА ПОДКЛЮЧЕНИЯ ---
// Пытаемся взять строку из конфига (Docker или appsettings.json),
// если нет - используем локальную заглушку для dotnet run
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=resume_db;Username=postgres;Password=086425";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
// --- КОНЕЦ ИЗМЕНЕНИЙ ---

// Регистрация сервисов MVC
builder.Services.AddControllersWithViews();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
    });

var app = builder.Build();

// --- АВТОПРИМЕНЕНИЕ МИГРАЦИЙ ПРИ СТАРТЕ ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();

    for (int i = 1; i <= 10; i++)
    {
        try
        {
            db.Database.Migrate(); // Создаст БД и применит все миграции (таблицы Users, Resumes и т.д.)
            Console.WriteLine("Миграции успешно применены.");
            break;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Попытка {i}/10 применить миграции не удалась: {ex.Message}");
            Thread.Sleep(3000); // Ждём 3 секунды, если PostgreSQL в Docker ещё не готов принимать запросы
        }
    }
}
// ------------------------------------------

// Настройка конвейера запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();