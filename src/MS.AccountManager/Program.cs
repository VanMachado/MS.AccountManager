using MS.AccountManager.API.Extensions;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var configuration = builder.Configuration;

        builder.Services.AddServices();
        builder.Services.AddDatabase(configuration);

        var app = builder.Build();

        app.AddAppServices();

        app.Run();
    }
}