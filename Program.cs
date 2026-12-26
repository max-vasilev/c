using Auto.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<Db>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();
var app = builder.Build();

using (var db = new Db())
{
    db.Database.EnsureCreated();
    if (!db.Cars.Any())
    {
        db.Cars.Add(new Car { Name = "Kia Rio X", Grade = "Эконом", Body = "Хэтчбек" });
        db.Cars.Add(new Car { Name = "Toyota", Grade = "Комфорт", Body = "Седан" });
        db.Cars.Add(new Car { Name = "Geely Monjaro", Grade = "Комфорт", Body = "Кроссовер" });
        db.Cars.Add(new Car { Name = "Wey 80", Grade = "Бизнес", Body = "Минивэн" });
        db.SaveChanges();
    }
}

app.UseStaticFiles();
app.UseSession();
app.MapDefaultControllerRoute();
app.Run();
