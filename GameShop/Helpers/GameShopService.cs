using GameShop.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameShop.Helpers;

public class GameShopService
{
    private readonly GameShopDbContext _context;

    public GameShopService(GameShopDbContext context)
    {
        _context = context;
    }

    public IQueryable<Game> GetAllAsQuerryable()
    {
        return _context.Games;
    }
    
    // Task 2
    public void ShowAllSingleplayer()
    {
        var games = _context.Games.ByMode(Modes.Singleplayer);
        foreach (var g in games)
            Console.WriteLine(g);
    }
    
    public void ShowAllMultiplayer()
    {
        var games = _context.Games.ByMode(Modes.Multiplayer);
        foreach (var g in games)
            Console.WriteLine(g);
    }

    public void ShowMaxSold()
    {
        var maxGame = _context.Games.FirstOrDefault(g => g.CopiesSold == _context.Games.Max(g2 => g2.CopiesSold));
        Console.WriteLine(maxGame);
    }
    
    public void ShowMinSold()
    {
        var minGame = _context.Games.FirstOrDefault(g => g.CopiesSold == _context.Games.Min(g2 => g2.CopiesSold));
        Console.WriteLine(minGame);
    }

    public void ShowTop3()
    {
        var top3Games = _context.Games.OrderByDescending(g => g.CopiesSold).Take(3);
        foreach (var g in top3Games)
            Console.WriteLine(g);
    }
    
    public void ShowBottom3()
    {
        var bottom3Games = _context.Games.OrderBy(g => g.CopiesSold).Take(3);
        foreach (var g in bottom3Games)
            Console.WriteLine(g);
    }
    
    // Task 3

    public void AddGame(Game game)
    {
        if (!_context.Games.Contains(game)) _context.Games.Add(game);
        _context.SaveChanges();
    }

    public void UpdateGame(int id, string? name = null, string? studio = null, Styles? style = null,
        DateTime? releaseDate = null, Modes? mode = null, int? copiesSold = null)
    {
        var game = _context.Games.Find(id) ?? throw new NullReferenceException();
        if (!string.IsNullOrEmpty(name)) game.Name = name;
        if (!string.IsNullOrEmpty(studio)) game.Studio = studio;
        if (style.HasValue) game.Style = (Styles)style;
        if (releaseDate.HasValue) game.ReleaseDate = (DateTime)releaseDate;
        if (mode.HasValue) game.Mode = (Modes)mode;
        if (copiesSold.HasValue) game.CopiesSold = (int)copiesSold;
        _context.SaveChanges();
    }

    public void DeleteGame(string name, string studio)
    {
        var game = _context.Games.ByNameAndStudio(name, studio).FirstOrDefault();
        Console.WriteLine("Do you really want to delete this game?");
        Console.WriteLine(game);
        Console.WriteLine("1 - Yes, 2 - No");
        int userInput = Convert.ToInt32(Console.ReadLine());
        if (userInput == 1) _context.Games.Remove(game);
        else Console.WriteLine("Ok bro");
        _context.SaveChanges();
    }

    public void DeleteAll()
    {
        _context.Games.RemoveRange(_context.Games);
    }

    public void AddAll(List<Game> games)
    {
        _context.Games.AddRange(games);
        _context.SaveChanges();
    }

    public List<Game> GetAll()
    {
        return _context.Games.ToList();
    }

    public void ShowAll()
    {
        foreach (var g in _context.Games)
            Console.WriteLine(g + "\n");
    }
}