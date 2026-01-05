// See https://aka.ms/new-console-template for more information
var date = DateTime.Now;
var christmas = new DateTime(2026, 12, 25);
var daysUntilChristmas = christmas.Subtract(date);
Console.WriteLine("Hello, World!");
Console.WriteLine($"The current time is {date}");
Console.WriteLine($"There are {daysUntilChristmas.Days} days until Christmas");