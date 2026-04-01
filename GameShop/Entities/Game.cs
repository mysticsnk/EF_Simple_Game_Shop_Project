namespace GameShop.Entities;

public class Game
{
    public int Id { get; set; }
    private string _name;

    public string Name
    {
        get => _name;
        set => _name = value ?? throw new ArgumentNullException(nameof(_name));
    }

    private string _studio;

    public string Studio
    {
        get => _studio;
        set => _studio = value ?? throw new ArgumentNullException(nameof(value));
    }

    public Styles Style { get; set; }

    private DateTime _releaseDate;

    public DateTime ReleaseDate
    {
        get => _releaseDate;
        set => _releaseDate = value <= DateTime.Now ? value : throw new ArgumentOutOfRangeException(nameof(_releaseDate));
    }
    
    public Modes Mode { get; set; }

    private int _copiesSold;

    public int CopiesSold
    {
        get => _copiesSold;
        set => _copiesSold = value < 0 ? throw new ArgumentOutOfRangeException(nameof(_copiesSold)) : value;
    }

    public Game(string name, string studio, Styles style, DateTime releaseDate, Modes mode, int copiesSold)
    {
        Name = name;
        Studio = studio;
        Style = style;
        ReleaseDate = releaseDate;
        Mode = mode;
        CopiesSold = copiesSold;
    }

    public override string ToString()
    {
        return $"{Name} ({ReleaseDate.Year}) by {Studio}\n" +
               $"A {Mode} {Style} game\n" +
               $"{CopiesSold} copies were sold";
    }
}