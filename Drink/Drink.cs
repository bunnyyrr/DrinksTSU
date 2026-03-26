namespace DefaultNamespace;

public class Drink
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; }
    public List<IElement> RecipeSteps { get; set; }

    public Drink(string name)
    {
        Name = name;
        RecipeSteps = new List<IElement>();
    }

    public void AddStep(IElement step)
    {
        RecipeSteps.Add(step);
    }

    public void Prepare()
    {
        Console.WriteLine($"Начинаю готовить напиток: {Name}");

        foreach (var step in RecipeSteps)
        {
            if (step is Action action)
            {
                action.Execute();
            }
            else if (step is Ingredient ingredient)
            {
                Console.WriteLine($"Беру ингредиент: {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г)");
            }
        }
        Console.WriteLine($"Напиток {Name} готов");
    }


}