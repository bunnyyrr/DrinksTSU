namespace DefaultNamespace;

public class DrinkRepo
{
    private List<Drink> drinks = new List<Drink>();

    public void AddDrink(Drink drink)
    {
        drinks.Add(drink);
        Console.WriteLine($"Напиток '{drink.Name}' добавлен в список напитков.");
    }

    public List<Drink> GetAll()
    {
        return drinks;
    }

    public Drink GetById(Guid id)
    {
        return drinks.FirstOrDefault(i => i.Id == id);
    }

    public void Update(Guid id, IElement newStep)
    {
        var drink = GetById(id);
        if (drink != null)
        {
            drink.AddStep(newStep);
            Console.WriteLine($"[Система] В рецепт напитка '{drink.Name}' изменен.");
        }
        else
        {
            Console.WriteLine($"Напиток не найден.");
        }

    }

    public void Delete(Guid id)
    {
        var drink = GetById(id);
        if (drink != null)
        {
            drink.Remove(drink);
            Console.WriteLine($"Напиток '{drink.Name}' удален");
        }
        else 
        {
            Console.WriteLine($"Напиток '{drink.Name}' не найден");
        }
    }
    
}