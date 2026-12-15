using complexs.components.structure;

namespace complexs.components;
public abstract class SemanticTerminalComponents
{
    protected Coordinates _pos;
    protected string _alt;

    public int Left { get => _pos.Left; }
    public int Top  { get => _pos.Top; }
    public string Alt { get => _alt; }

    protected SemanticTerminalComponents(Coordinates pos, string alt)
    {
        _pos = pos;
        _alt = alt;
    }

    public Coordinates Deslocate(Coordinates pos)
    {
        Coordinates old = _pos;

        _pos = pos;

        return old;
    }

    public int DeslocateLeft(int left)
    {
        int old = _pos.Left;

        _pos.Left = left;

        return old;
    }

    public int DeslocateTop(int top)
    {
        int old = _pos.Top;

        _pos.Top = top;

        return old;
    }

    public virtual void Draw(bool target = false)
    {
        
    }
}