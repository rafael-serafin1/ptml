using System.Formats.Tar;

public class SwitchList: Handlers
{
    private int _index = 0;
    private List<Switch> switches;

    public SwitchList(int left, int top, List<Switch> switches): base(left, top)
    {
        this.switches = switches;
        _components   = switches;
    }

#region STYLES
    private void IndexApplyStyle(int i, bool target)
    {
        if (_index != i)
            return;

        if (target)
            Console.BackgroundColor = ConsoleColor.DarkGreen;
        else
            Console.ForegroundColor = ConsoleColor.DarkGreen;
    }

    private void IndexResetStyle(int i)
    {
        if (_index == i)
            Console.ResetColor();
    }
#endregion

#region DESLOCAMENTO
    public int DeslocateLeft(int index, int left)
    {
        return switches[index].DeslocateLeft(left);
    }
#endregion

#region EXTRACTED_METHODS
    private void SwitchDraw(ref int i)
    {
        for ( ; i < switches.Count; ++i)
        {
            IndexApplyStyle(i, false);

            switches[i].Draw();

            IndexResetStyle(i);
        }
    }

    private void SwitchDrawing(ref int i, bool targeting)
    {
        for ( ; i < _components.Count(); ++i)
        {
            IndexApplyStyle(i, targeting);

            _components.ToList()[i].Draw();

            IndexResetStyle(i);
        }
    }

    private bool HandleKey(ConsoleKey key, int max)
    {
        if (key == ConsoleKey.Enter)
        {    
            int switchIndex = switches.FindIndex(r => r.Checked);
            
            if (switchIndex < 0)
            {
                switches[_index].Checked = true;
                goto skip;
            }

            switches[_index].InvertState();

        skip:
            return true;
        }

        int nextIndex = 0;
        if (key == ConsoleKey.UpArrow)
        {
            nextIndex = _index - 1;

            if (nextIndex < 0)
                nextIndex = max;

            if (nextIndex == _index)
            {
                _index -= 1;
                return true;
            }

            _index = nextIndex;
        }
        
        if (key == ConsoleKey.DownArrow)
        {
            nextIndex = _index + 1;
            
            if (nextIndex > max)
                _index = 0;
            else
                _index = nextIndex;
        }
    
        return true;
    }

    private void SetCursorPositionToNormal()
    {
        (int left, int top) = switches.Last().Coordinates;
        Console.SetCursorPosition(left, top + 1);
    }

    private List<Switch> GetCheckedSwitches()
    {
        return 
            switches
                .Where(s => s.Checked)
                .ToList();
    }
#endregion

#region RESOLVERS
    public override void Draw(bool target = false)
    {
        int i = 0;
        Console.SetCursorPosition(_left, _top);
        SwitchDrawing(ref i, target);
    }

    public override void ResolveKey(ConsoleKey key)
    {
        HandleKey(key, _components.Count() - 1);
    }
#endregion

    public override int GetGreatestElementWidth()
    {
        int maxWidth = switches.Max(s => s.Alt.Length);
        
        return maxWidth;
    }
}