namespace DefaultNamespace;

public class Grind : Action
{
    public override void Execute() {
        Console.WriteLine("Перемалываю");
        
        if (Elements != null && Elements.count > 0)
        {
            if (element is Ingredient ingredient)
            {
                Console.WriteLine($"Перемалываю {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г");
            }
            else if (element is Action action)
            {
                action.Execute();
            }
        }
        else
        {
            Console.WriteLine("Нечего перемалывать")
        }
    }
}