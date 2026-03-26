namespace DefaultNamespace;

public class Shed : Action
{
    public override void Execute() {
        Console.WriteLine("Проливаю");
        
        if (Elements != null && Elements.count > 0)
        {
            if (element is Ingredient ingredient)
            {
                Console.WriteLine($"Проливаю {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г");
            }
            else if (element is Action action)
            {
                action.Execute();
            }
        }
        else
        {
            Console.WriteLine("Нечего проливать")
        }
    }
}