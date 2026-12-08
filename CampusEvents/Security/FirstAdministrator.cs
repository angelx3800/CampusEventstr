using System.Data;
using System.Text;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CampusEvents.Security;

internal static class FirstAdministrator
{
    public static async Task<int> RunAsync(
        IServiceProvider services,
        string connectionString,
        bool forAzure)
    {
        var target = new SqlConnectionStringBuilder(connectionString);

        var validTarget = forAzure
            ? string.Equals(
                  target.DataSource,
                  "tcp:cems-lesson10-sql.database.windows.net,1433",
                  StringComparison.OrdinalIgnoreCase)
              && string.Equals(target.InitialCatalog, "cemsdb", StringComparison.OrdinalIgnoreCase)
              && target.Authentication == SqlAuthenticationMethod.ActiveDirectoryInteractive
              && target.Encrypt == SqlConnectionEncryptOption.Mandatory
              && !target.TrustServerCertificate
            : target.DataSource.StartsWith(@"(localdb)\", StringComparison.OrdinalIgnoreCase)
              && string.Equals(target.InitialCatalog, "CemsBootstrapLocal", StringComparison.OrdinalIgnoreCase);

        if (!validTarget)
        {
            Console.Error.WriteLine("La conexión no coincide con la base esperada para este modo.");
            return 1;
        }

        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Ejecuta el comando en una terminal interactiva.");
            return 1;
        }

        Console.Write("Correo del nuevo administrador: ");
        var email = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(email))
        {
            Console.Error.WriteLine("El correo es obligatorio.");
            return 1;
        }

        Console.Write("Contraseña nueva (oculta): ");
        var password = ReadPassword();

        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        if (await roles.RoleExistsAsync(RoleNames.Administrator) &&
            (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count > 0)
        {
            Console.Error.WriteLine("Ya existe un administrador.");
            return 1;
        }

        if (await users.FindByEmailAsync(email) is not null)
        {
            Console.Error.WriteLine("El correo ya pertenece a una cuenta. Usa un correo nuevo.");
            return 1;
        }

        foreach (var role in new[] { RoleNames.Administrator, RoleNames.Organizer })
        {
            if (!await roles.RoleExistsAsync(role) &&
                !Check(await roles.CreateAsync(new IdentityRole(role))))
            {
                return 1;
            }
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            DisplayName = "Administrador de prueba"
        };

        if (!Check(await users.CreateAsync(admin, password)) ||
            !Check(await users.AddToRoleAsync(admin, RoleNames.Administrator)))
        {
            return 1;
        }

        await transaction.CommitAsync();
        Console.WriteLine($"Administrador creado en {target.InitialCatalog}.");
        return 0;
    }

    private static bool Check(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine(error.Code);
        }

        return result.Succeeded;
    }

    private static string ReadPassword()
    {
        var password = new StringBuilder();

        while (true)
        {
            var key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return password.ToString();
            }

            if (key.Key == ConsoleKey.Backspace && password.Length > 0)
            {
                password.Length--;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                password.Append(key.KeyChar);
            }
        }
    }
}