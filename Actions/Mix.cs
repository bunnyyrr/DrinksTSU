namespace DefaultNamespace;

public class Mix : Action
{
    public override void Execute() {
        Console.WriteLine("Перемешиваю");
        
        if (Elements != null && Elements.count > 0)
        {
            if (element is Ingredient ingredient)
            {
                Console.WriteLine($"Перемешиваю {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г");
            }
            else if (element is Action action)
            {
                action.Execute();
            }
        }
        else
        {
            Console.WriteLine("Нечего перемешивать")
        }
    }
}