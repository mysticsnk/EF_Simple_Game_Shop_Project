using GameShop.Entities;

namespace GameShop.Helpers;

// Зацініть, я інкапсулював LINQ фільтри для цих ігор. 
// Таким чином мій код не використовує GameShopDbContext на пряму,
// АЛЕ все одно має доступ до красивих динамічних методів
public static class GameQuerryExtensions
{
    public static IQueryable<Game> ByName(this IQueryable<Game> query, string name)
    {
        return query.Where(g => g.Name.Contains(name));
    }

    public static IQueryable<Game> ByStudio(this IQueryable<Game> query, string studio)
    {
        return query.Where(g => g.Studio == studio);
    }
    
    public static IQueryable<Game> ByNameAndStudio(this IQueryable<Game> query, string name, string studio)
    {
        return query.ByName(name).ByStudio(studio);
    }
    
    public static IQueryable<Game> ByStyle(this IQueryable<Game> query, Styles style)
    {
        return query.Where(g => g.Style == style);
    }
    
    public static IQueryable<Game> ByYear(this IQueryable<Game> query, int year)
    {
        return query.Where(g => g.ReleaseDate.Year == year);
    }
    
    public static IQueryable<Game> ByMode(this IQueryable<Game> query, Modes mode)
    {
        return query.Where(g => g.Mode == mode);
    }
}