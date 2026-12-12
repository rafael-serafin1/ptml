using complexs.components.structure;

namespace complexs.components;

public abstract class NavigationHandler : SemanticTerminalComponents
{
    protected NavigationHandler(Coordinates position) : base(position, " ")
    {
    }

    public abstract int GetGreatestElementWidth();

    public abstract void ResolveKey(ConsoleKey key);

    public virtual void Layout(int left, int top)
    {
        Deslocate(new Coordinates(left, top));
    }
}
