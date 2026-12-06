using CEConsole;

class Program
{
    static void Main()
    {
        var repo = AppContextInitializer.CreateRepository();
        var app = new Menu(repo);
        app.Run();
    }
}