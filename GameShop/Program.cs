using GameShop.Entities;
using GameShop.Helpers;
var context = new GameShopDbContext();
var service = new GameShopService(context);

// Deleting all items so that each test is a fresh start
service.DeleteAll();

var games = new List<Game>
{
    new Game("Babl Kvas", "Supercell", Styles.Action, DateTime.Parse("2017-12-12"), Modes.Multiplayer, 1000000),
    new Game("Clash Royale", "Supercell", Styles.Strategy, DateTime.Parse("2016-03-02"),Modes.Multiplayer, 2000000),
    new Game("Fortnite", "Epic Games", Styles.Shooter, DateTime.Parse("2016-06-21"), Modes.Multiplayer, 10000000),
    new Game("Soul knight", "ChillyRoom", Styles.RPG, DateTime.Parse("2017-01-17"),Modes.Singleplayer, 20000),
    new Game("C++", "Bjarne Stroustrup", Styles.Puzzle, DateTime.Parse("1985-01-01"), Modes.Singleplayer, 10000)
};

service.AddAll(games);

var readGames = service.GetAll();
Console.WriteLine("--- All games ---");
foreach (var g in readGames)
    Console.WriteLine(g + "\n");

var querriedGames = service.GetAllAsQuerryable()
    .ByStudio("Supercell")
    .ByYear(2017)
    .ToList();

Console.WriteLine("--- All querried games ---");
foreach (var g in querriedGames)
    Console.WriteLine(g + "\n");

Console.WriteLine("--- All singleplayer games ---");
service.ShowAllSingleplayer();

Console.WriteLine("--- All multiplayer games ---");
service.ShowAllMultiplayer();

Console.WriteLine("--- Top 3 games ---");
service.ShowTop3();

Console.WriteLine("--- Bottom 3 games ---");
service.ShowBottom3();

Console.WriteLine("--- Best game ---");
service.ShowMaxSold();

Console.WriteLine("--- Worst game ---");
service.ShowMinSold();

var bss = new Game("Bee swarm simulator", "Onnet", Styles.Simulation, DateTime.Parse("2018-03-21"), Modes.Multiplayer,
    200000000);
service.AddGame(bss);

Console.WriteLine("--- All games after adding ---");
service.ShowAll();

var bssId = service.GetAllAsQuerryable().ByName("Bee swarm Simulator").FirstOrDefault().Id;
service.UpdateGame(bssId, copiesSold:1);
Console.WriteLine("--- After changing copies sold ---");
Console.WriteLine(service.GetAllAsQuerryable().ByName("Bee swarm simulator").FirstOrDefault());

service.DeleteGame("Bee swarm simulator", "Onnet");
Console.WriteLine("--- After deleting ---");
service.ShowAll();

