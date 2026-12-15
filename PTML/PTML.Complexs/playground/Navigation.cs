using System.ComponentModel;

public class SemanticNavegation
{
    private int _left;
    private int _top;

    private int _index;
    private List<Handlers> _handlers;
    private Handlers? _target_handler;

    public SemanticNavegation(int left, int top, List<Handlers> handlers)
    {
        _left = left;
        _top  = top;
        
        _index = 0;
        _handlers = handlers;
        _target_handler = _handlers[0];
    }

#region RESOLVERS
    private void ResolveComponents(Handlers handler)
    {
        int currentTop = handler.Top;

        foreach (var component in handler.Components)
        {
            component.Deslocate((handler.Left, currentTop));
            currentTop++;
        }
    }

    private void ResolveLeft(int index)
    {
        const int offset = 3;

        int newLeft = _left;

        for (int i = 0; i < index; ++i)
            newLeft += _handlers[i].GetGreatestElementWidth() + offset;

        _handlers[index].DeslocateLeft(newLeft);

        ResolveComponents(_handlers[index]);
    }

    private int ResolveTop(int index)
    {
        var handler = _handlers[index];
        
        return handler.Top;
    }

    private void Resolve()
    {
        for (int i = 0; i < _handlers.Count; ++i)
        {
            ResolveLeft(i);
        }
    }

#endregion

#region DRAWER
    public void Draw()
    {
        Resolve();

        ConsoleKey key = ConsoleKey.None;
        while (key != ConsoleKey.Escape)
        {    
            foreach (var h in _handlers)
                if (h == _target_handler)
                    h.Draw(true);
                else
                    h.Draw(false);
            
            key = Console.ReadKey().Key;
            
            int nextIndex = 0;

            if (key == ConsoleKey.UpArrow || key == ConsoleKey.DownArrow)
            {    
                _handlers[_index].ResolveKey(key);
            }

            if (key == ConsoleKey.LeftArrow)
            {
                nextIndex = _index - 1;

                if (nextIndex < 0)
                {
                    _index = _handlers.Count - 1;
                    _target_handler = _handlers[_index];
                    continue;
                }

                _index = nextIndex;
                _target_handler = _handlers[_index];
            }

            if (key == ConsoleKey.RightArrow)
            {
                nextIndex = _index + 1;

                if (nextIndex >= _handlers.Count)
                {
                    _index = 0;
                    _target_handler = _handlers[_index];
                    continue;
                }

                _index = nextIndex;
                _target_handler = _handlers[_index];
            }

            if (key == ConsoleKey.Enter)
            {
                _handlers[_index].ResolveKey(key);
            }
        }
    }
#endregion
}