namespace DefaultNamespace;

public class Program
{
    public static void Main(string[] args)
    {
        var repository = new DrinkRepo();
        var menu = new Menu(repository);
        menu.ShowMenu();
    }
}