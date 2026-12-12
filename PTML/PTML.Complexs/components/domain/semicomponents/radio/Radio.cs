using complexs.components.structure;

namespace complexs.components.domain.semicomponents;
public class Radio : TerminalComponent
{
    private bool _checked;
    public string Alt { get => _placeholder; }

    public bool Checked { get => _checked; set => _checked = value; }

    public (int, int) Coordinates { get => (_position.Left, _position.Top); }
 
    public Radio(Coordinates coordinates, int width, int height, string alt): base(coordinates, width, height, alt)
    {
        
    }

    public void Draw(bool escape = false)
    {
        Console.SetCursorPosition(_position.Left, _position.Top);
        Console.Write($"{(Checked ? "●" : "○")} {Alt}{(escape ? '\n' : '\0')}");
    }
}