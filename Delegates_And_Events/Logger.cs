namespace DelegatesAndEvents;

public class Logger
{
    public delegate void LogDelegate(string message);

    public LogDelegate? Log;
    
    public void Run(string message)
    {
        // Log?.Invoke(message);
        if (Log != null)
        {
            Log(message);
        }
    }
}