// See https://aka.ms/new-console-template for more information

using Carfinty.Controllers;
using Carfinty.Data;
using Carfinty.Extensions;
using Carfinty.Systems;

Console.WriteLine("Hello, World!");

var db = new AppDbContext();
Console.WriteLine("Seeding data...");
db.Seed();
Console.WriteLine("Seeding data completed.");



var routing = new Routing(db);
routing.Context();


Console.ReadKey();