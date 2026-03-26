namespace DefaultNamespace;

public class Boil : Action
{
    public override void Execute() {
        Console.WriteLine("Кипячу");
        
        if (Elements != null && Elements.count > 0)
        {
            if (element is Ingredient ingredient)
            {
                Console.WriteLine($"Кипячу {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г");
            }
            else if (element is Action action)
            {
                action.Execute();
            }
        }
        else
        {
            Console.WriteLine("Нечего кипятить")
        }
    }
}