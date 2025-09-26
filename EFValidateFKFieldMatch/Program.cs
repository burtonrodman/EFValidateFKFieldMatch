// See https://aka.ms/new-console-template for more information
using EFValidateFKFieldMatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

Console.WriteLine("Hello, World!");

var services = new ServiceCollection();
services.AddDbContext<MyDbContext>(options =>
{
    options.UseSqlServer("server=(localdb)\\mssqllocaldb;Database=VisitingAngelsCorporateFrontend-dev;Trusted_Connection=true;");
});

var serviceProvider = services.BuildServiceProvider();
using (var scope = serviceProvider.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    var designs = context.Designs.ToList();
    Console.WriteLine(designs.Count);
}
