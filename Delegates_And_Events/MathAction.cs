namespace DelegatesAndEvents;

public class MathAction
{
    public delegate void CalculateActionDelegate(int a, int b);
    
    public CalculateActionDelegate? CalculateAction;

    public void Calculate(int a, int b)
    {
        CalculateAction?.Invoke(a, b);
    }
    
}