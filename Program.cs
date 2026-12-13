// See https://aka.ms/new-console-template for more information

using Carfinty.Controllers;
using Carfinty.Data;

Console.WriteLine("Hello, World!");

var db = new AppDbContext();
Console.WriteLine("Seeding data...");
db.Seed();
Console.WriteLine("Seeding data completed.");
Console.Clear();
Console.WriteLine("================================================");

var home = new HomeController(db);

home.Index();

