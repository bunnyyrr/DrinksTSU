namespace DefaultNamespace;

public class Menu
{
    private DrinkRepo repository;

    public Menu(DrinkRepo repository)
    {
        this.repository = repository;
    }

    public void ShowMenu()
    {
        bool isRunning = true;
        while (isRunning)
        {
            Console.WriteLine("Управление напитками");
            Console.WriteLine("1. Список напитков");
            Console.WriteLine("2. Изменить напиток");
            Console.WriteLine("3. Добавить напиток");
            Console.WriteLine("4. Удалить напиток");
            Console.WriteLine("5. Выход");
            Console.WriteLine();
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();
            
            switch (choice)
            {
                case "1":
                    ShowAllDrinks();
                    break;
                case "2":
                    UpdateDrink();
                    break;
                case "3":
                    AddDrink();
                    break;
                case "4":
                    DeleteDrink();
                    break;
                case "5":
                    isRunning = false;
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Попробуйте еще раз");	
            }
        }
    }

    private void ShowAllDrinks()
    {
        var drinks = repository.GetAll();
        if (drinks.Count == 0)
        {
            Console.WriteLine("Список напитков пуст.");
            return;
        }
        Console.WriteLine("Доступные напитки: ");
        foreach (var drink in drinks)
        {
            Console.WriteLine($"- {drink.Name}");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите Enter чтобы вернуться в Управление напитками");
        Console.ReadLine();
    }

    private void AddDrink()
    {
        Console.Write("Введите название нового напитка: ");
        string name = Console.ReadLine();
        
        if (!string.IsNullOrWhiteSpace(name))
        {
            Drink newDrink = new Drink(name);
            repository.Add(newDrink);
        }
        else
        {
            Console.WriteLine("Введите название!");
        }
    }

    private void UpdateDrink()
    {
        var test = repository.GetAll()
    }

    private void DeleteDrink()
    {
        
    }
}
