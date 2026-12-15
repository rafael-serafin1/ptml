using System.Collections.Specialized;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

public class RadioList : Handlers
{
    private int _index = 0;
    private Radio? _target = null;

    private List<Radio> radios;

    public RadioList(int left, int top, List<Radio> radios): base(left, top)
    {
        this.radios = radios;
        _components = radios;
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

#region EXTRACTED_METHODS
    private void CheckRadios()
    {
        if (radios.Count <= 0)
            throw new InvalidOperationException("Radio list is empty.");

        var checkedOne = radios.Where(r => r.Checked).ToList();

        if (checkedOne.Count() == 0)
            radios[0].Checked = true;

        if (checkedOne.Count() > 1)
            throw new ArgumentException("Too many radios checked!");
    }

    private void RadioDraw(ref int i)
    {
        for ( ; i < radios.Count; ++i)
        {
            IndexApplyStyle(i, false);

            radios[i].Draw();

            IndexResetStyle(i);
        }
    }

    private void RadioDrawing(ref int i, bool targeting)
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
            int radioIndex = radios.FindIndex(r => r.Checked);
            
            if (radioIndex < 0)
            {
                radios[_index].Checked = true;
                goto skip;
            }

            if (radioIndex == _index)
                goto skip;

            radios[radioIndex].Checked = false;
            radios[_index].Checked     = true;

        skip:
            _target = radios[_index];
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
        (int left, int top) = radios.Last().Coordinates;
        Console.SetCursorPosition(left, top + 1);
    }
#endregion

#region RESOLVERS
    public override void Draw(bool target = false)
    {
        CheckRadios();
        int i = 0;

        Console.SetCursorPosition(_left, _top);
        RadioDrawing(ref i, target);
    }

    public override void ResolveKey(ConsoleKey key)
    {
        HandleKey(key, radios.Count - 1);
    }
#endregion

    public override int GetGreatestElementWidth()
    {
        int maxWidth = radios.Max(r => r.Alt.Length);
        return maxWidth;
    }
}