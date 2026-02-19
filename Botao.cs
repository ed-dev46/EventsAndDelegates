namespace EventsDelegatesII;

public delegate void Alertar();
public class Botao
{
    public event Alertar Alertado;

    public void Clique()
    {
        Console.WriteLine("Clique!");
        Alertado?.Invoke();
    }
}
