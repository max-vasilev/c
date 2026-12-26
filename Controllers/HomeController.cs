using Auto.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auto.Controllers;

[AutoValidateAntiforgeryToken]
public class HomeController(Db db) : Controller
{
    // null — гость, 0 — администратор, от 1 — клиент.
    int? UserId => HttpContext.Session.GetInt32("id");
    PasswordHasher<Client> hash = new();

    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register([Bind("Login,Password,Name,Phone,Email")] Client client)
    {
        if (client.Login == "Auto2027" || db.Clients.Any(x => x.Login == client.Login))
            ModelState.AddModelError("", "Логин занят");
        if (!ModelState.IsValid) return View(client);

        client.Password = hash.HashPassword(client, client.Password);
        db.Clients.Add(client);
        db.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Index() => View();

    [HttpPost]
    public IActionResult Index(string login, string password)
    {
        if (login == "Auto2027" && password == "Demo27")
        {
            HttpContext.Session.SetInt32("id", 0);
            return RedirectToAction("Orders");
        }
        var client = db.Clients.FirstOrDefault(x => x.Login == login);
        if (client == null || !ModelState.IsValid ||
            hash.VerifyHashedPassword(client, client.Password, password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("", "Неверный логин или пароль");
            return View();
        }
        HttpContext.Session.SetInt32("id", client.Id);
        return RedirectToAction("Orders");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index");
    }

    public IActionResult Orders(string? grade, string? status, DateTime? day)
    {
        if (UserId == null) return RedirectToAction("Index");
        ViewBag.Admin = UserId == 0;
        var list = db.Orders.Include(x => x.Client).Include(x => x.Car).AsQueryable();
        if (UserId != 0) list = list.Where(x => x.ClientId == UserId);
        if (grade != null) list = list.Where(x => x.Car!.Grade == grade);
        if (status != null) list = list.Where(x => x.Status == status);
        if (day != null) list = list.Where(x => x.Start.Date == day.Value.Date);
        return View(list.OrderByDescending(x => x.Id).ToList());
    }

    public IActionResult Create(string? grade = null, string? body = null)
    {
        if (UserId is null or 0) return RedirectToAction("Index");
        var list = db.Cars.Where(x => !x.Busy);
        if (grade != null) list = list.Where(x => x.Grade == grade);
        if (body != null) list = list.Where(x => x.Body == body);
        ViewBag.Cars = list.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create([Bind("CarId,Start,Pickup,Address,Payment")] Order order)
    {
        if (UserId is null or 0) return RedirectToAction("Index");
        if (!db.Cars.Any(x => x.Id == order.CarId && !x.Busy))
            ModelState.AddModelError("", "Выберите свободную машину");
        if (order.Start <= DateTime.Now)
            ModelState.AddModelError("", "Укажите будущую дату и время");
        if (order.Pickup == "Доставка" && string.IsNullOrWhiteSpace(order.Address))
            ModelState.AddModelError("", "Укажите адрес доставки");
        if (!ModelState.IsValid) return Create();

        if (order.Pickup == "Самовывоз") order.Address = null;
        order.ClientId = UserId.Value;
        db.Orders.Add(order);
        db.SaveChanges();
        return RedirectToAction("Orders");
    }

    [HttpPost]
    public IActionResult Change(int id)
    {
        if (UserId != 0) return RedirectToAction("Index");
        var order = db.Orders.Include(x => x.Car).FirstOrDefault(x => x.Id == id);
        if (order == null || order.Status == "Завершено") return BadRequest();
        if (order.Status == "Новая")
        {
            if (order.Car!.Busy) return BadRequest("Машина занята");
            order.Car.Busy = true;
            order.Status = "Машина назначена";
        }
        else
        {
            order.Car!.Busy = false;
            order.Status = "Завершено";
        }
        db.SaveChanges();
        return RedirectToAction("Orders");
    }

    [HttpPost]
    public IActionResult Review(int id, string text)
    {
        var order = db.Orders.FirstOrDefault(x => x.Id == id && x.ClientId == UserId);
        if (order == null || order.Status != "Завершено" || order.Review != null || !ModelState.IsValid)
            return BadRequest();
        order.Review = text;
        db.SaveChanges();
        return RedirectToAction("Orders");
    }
}
