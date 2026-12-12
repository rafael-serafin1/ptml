using complexs.components.structure;

namespace complexs.components.domain.semicomponents;
public class Switch: TerminalComponent
{
    private bool _checked;

    public bool Checked { get => _checked; set => _checked = value; }
    public string Alt { get => _placeholder; }
 
    public Switch(Coordinates coordinates, int width, int height, string alt) : base(coordinates, width, height, alt)
    {

    }

    public void Draw(bool escape = false)
    {
        Console.SetCursorPosition(_position.Left, _position.Top);
        Console.Write($"{(Checked ? "■" : "□")} {Alt}{(escape ? '\n' : '\0')}");
    }

    public void Draw()
    {
        Console.SetCursorPosition(_position.Left, _position.Top);
        Console.Write($"{(Checked ? "■" : "□")} {Alt}");
    }

    public void InvertState()
    {
        Checked = !Checked;
    }
}