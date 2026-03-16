using Dottor14FirstWeb.ConsoleApp.Proxies;
using Dottor14FirstWeb.Models;

var ap = new ActorsProxy();

Console.WriteLine(await ap.GetActorByIdAsync(204));

Console.ReadKey();