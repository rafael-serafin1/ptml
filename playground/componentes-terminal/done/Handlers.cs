public abstract class Handlers: SemanticTerminalComponents
{
    protected IEnumerable<SemanticTerminalComponents> _components;

    public IEnumerable<SemanticTerminalComponents> Components { get => _components; set => _components = value; }

    protected Handlers(int left, int top): base(left, top, " ")
    {
        
    }

    public virtual int GetGreatestElementWidth()
    {
        return -1;
    }

    public virtual void Draw(bool target = false)
    {
        
    }

    public virtual void ResolveKey(ConsoleKey key)
    {
        
    }
}