using System.ComponentModel;

try
{    
    var radios = new List<Radio>
    {
        new Radio(0, 0, "Masculino"),
        new Radio(0, 1, "Feminino"),
        new Radio(0, 2, "Outro") 
    };
    
    var switches = new List<Switch>
    {
       new Switch(0, 0, "Bake a cake"),
       new Switch(0, 1, "Study for exam"),
       new Switch(0, 2, "Go to shopping")
    };

    Console.Clear();

    // RadioList radioList = new RadioList(0, 0, radios);

    // var radio = radioList.Draw(true);

    // Console.Clear();

    // SwitchList switchList = new SwitchList(0, 0, switches);
    
    // var checkeds = switchList.Draw(true);

    // System.Console.WriteLine($"Seu sexo é: {radio.Alt}");
    // System.Console.WriteLine("Tarefas: ");

    // foreach (var c in checkeds) 
    //     System.Console.WriteLine($"{(c.Checked ? "✔" : "X")} {c.Alt}");


    SemanticNavegation nav = new SemanticNavegation(0, 0, new List<Handlers>
    {
        new RadioList(0, 0, radios),
        new SwitchList(0, 0, switches)
    });

    Console.CursorVisible = false;
    nav.Draw();
}
catch (Exception ex)
{
    System.Console.WriteLine(ex.Message);
}