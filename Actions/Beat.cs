namespace DefaultNamespace;

public class Beat : Action
{
    public override void Execute() {
        Console.WriteLine("Взбиваю");
        
        if (Elements != null && Elements.count > 0)
        {
            if (element is Ingredient ingredient)
            {
                Console.WriteLine($"Взбиваю {ingredient.GetType().Name}, масса нетто: {ingredient.NetWeight}г");
            }
            else if (element is Action action)
            {
                action.Execute();
            }
        }
        else
        {
            Console.WriteLine("Нечего взбивать")
        }
    }
}