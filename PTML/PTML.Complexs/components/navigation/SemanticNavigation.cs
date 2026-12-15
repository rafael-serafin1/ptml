using complexs.components.structure;

namespace complexs.components.navigation;
public class SemanticNavigation
{
    private readonly int _left;
    private readonly int _top;
    private int _index;
    private readonly List<NavigationHandler> _handlers;
    private NavigationHandler? _target;

    public SemanticNavigation(int left, int top, List<NavigationHandler> handlers)
    {
        if (handlers is null)
            throw new ArgumentNullException(nameof(handlers));

        if (handlers.Count == 0)
            throw new ArgumentException("Navigation requires at least one handler.", nameof(handlers));
            
        if (handlers.Any(handler => handler is null))
            throw new ArgumentException("Navigation handlers cannot contain null.", nameof(handlers));

        _left = left;
        _top  = top;
        _index = 0;
        _handlers = handlers;
        _target = _handlers[0];
    }

    private void Resolve()
    {
        const int offset = 2;
        int newLeft = _left;

        for (int i = 0; i < _handlers.Count; ++i)
        {
            _handlers[i].Layout(newLeft, _top);
            newLeft += _handlers[i].GetGreatestElementWidth() + offset;
        }
    }

    public void Draw()
    {
        Resolve();

        ConsoleKey key = ConsoleKey.None;
        while (key != ConsoleKey.Escape)
        {
            Console.Clear();
            foreach (var h in _handlers)
                h.Draw();

            key = Console.ReadKey().Key;
            
            switch (key)
            {
                case ConsoleKey.UpArrow:
                case ConsoleKey.DownArrow:
                case ConsoleKey.Enter:
                    _handlers[_index].ResolveKey(key);
                    break;

                case ConsoleKey.LeftArrow:
                    _index = _index == 0 ? _handlers.Count - 1 : _index - 1;
                    _target = _handlers[_index];
                    break;

                case ConsoleKey.RightArrow:
                    _index = (_index + 1) % _handlers.Count;
                    _target = _handlers[_index];
                    break;
            }
        }
    }
}