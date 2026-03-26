namespace DefaultNamespace;

abstract class Action : IElement
{
    public List<IElement> Elements { get; set; }
    public abstract void Execute();
}