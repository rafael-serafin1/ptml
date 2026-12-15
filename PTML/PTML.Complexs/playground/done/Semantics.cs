public abstract class SemanticTerminalComponents: ISemantic
{
    protected int _left;
    protected int _top;
    protected string _alt;

    public int Left { get => _left; }
    public int Top  { get => _top; }
    public string Alt { get => _alt; }

    protected SemanticTerminalComponents(int left, int top, string alt)
    {
        _left = left;
        _top  = top;
        _alt  = alt;
    }

    public (int, int) Deslocate((int, int) pos)
    {
        (int, int) old = (_left, _top);

        _left = pos.Item1;
        _top  = pos.Item2;

        return old;
    }

    public int DeslocateLeft(int left)
    {
        int old = _left;
        _left = left;
        return old;
    }

    public int DeslocateTop(int top)
    {
        int old = _top;
        _top = top;
        return old;
    }

    public virtual void Draw()
    {
        
    }
}