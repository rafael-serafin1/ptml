public class Switch: SemanticTerminalComponents
{
    private bool _checked;
    public bool Checked { get => _checked; set => _checked = value; }

    public (int, int) Coordinates { get => (_left, _top); }
 
    public Switch(int left, int top, string alt) : base(left, top, alt)
    {

    }

    public void Draw(bool escape = false)
    {
        Console.SetCursorPosition(_left, _top);
        Console.Write($"{(Checked ? "■" : "□")} {_alt}{(escape ? '\n' : '\0')}");
    }

    public override void Draw()
    {
        Console.SetCursorPosition(_left, _top);
        Console.Write($"{(Checked ? "■" : "□")} {_alt}");
    }

    public void InvertState()
    {
        Checked = !Checked;
    }
}