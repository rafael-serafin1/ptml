using complexs.components;
using complexs.components.domain.semicomponents;
using complexs.components.events;
using complexs.components.structure;

namespace complexs.components.domain;

public class Signal: TerminalComponent
{
    private ESignal _type;
    private string _alt;
    // private readonly MouseSignalEvent mouseSignalEvent = new(MouseSignalEvent.MouseEventTypes.SingleClick);

    public Signal(Coordinates coordinates, int width, int height, string alt, ESignal type) : base(coordinates, width, height)
    {
        _type = type;
        _alt  = alt;
    }

    // public override void Draw(ref Thread thread, string placeholder = "~~ph~~")
    // {
    //     int finalW = _width / 2 - placeholder.Length;
    //     string component_image = $"[{new string(' ', finalW)}{placeholder}{new string(' ', finalW)}]";

    //     Console.SetCursorPosition(_position.Left, _position.Top);
    //     Console.Write(component_image);
    // }

    // public bool handleSingleClickEvent(Coordinates _clickCoordinates) 
    // {
    //     throw new NotImplementedException();
    // }

#region DRAWER
    public void Draw()
    {
        switch (_type)
        {
            case ESignal.RADIO:
                Radio rd = new Radio(_position.Left, _position.Top, _alt);
                return;

            case ESignal.SWITCH:
                Switch swt = new Switch(_position.Left, _position.Top, _alt);
                return;
        }
    }
#endregion
}