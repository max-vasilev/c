using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Auto.Models;

[Index(nameof(Login), IsUnique = true)]
public class Client
{
    public int Id { get; set; }
    [Required, RegularExpression("[A-Za-z0-9]{6,}", ErrorMessage = "Логин от 6 знаков, только латиница и цифры")]
    public string Login { get; set; } = "";
    [Required, MinLength(8, ErrorMessage = "Пароль от 8 знаков")]
    public string Password { get; set; } = "";
    [Required, RegularExpression("[А-Яа-яЁё ]+", ErrorMessage = "ФИО — кириллица и пробелы")]
    public string Name { get; set; } = "";
    [Required, RegularExpression(@"8\([0-9]{3}\)[0-9]{3}-[0-9]{2}-[0-9]{2}", ErrorMessage = "Телефон в формате 8(999)123-45-67")]
    public string Phone { get; set; } = "";
    [Required, EmailAddress(ErrorMessage = "Проверьте почту")]
    public string Email { get; set; } = "";
}

public class Car
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Grade { get; set; } = "";
    public string Body { get; set; } = "";
    [ConcurrencyCheck]
    public bool Busy { get; set; }
}

public class Order
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public Client? Client { get; set; }
    public int CarId { get; set; }
    public Car? Car { get; set; }
    public DateTime Start { get; set; }
    [Required, RegularExpression("Самовывоз|Доставка", ErrorMessage = "Выберите получение")]
    public string Pickup { get; set; } = "";
    public string? Address { get; set; }
    [Required, RegularExpression("СБП|При получении", ErrorMessage = "Выберите оплату")]
    public string Payment { get; set; } = "";
    public string Status { get; set; } = "Новая";
    public string? Review { get; set; }
}

public class Db : DbContext
{
    public DbSet<Client> Clients { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=auto.db");
}
