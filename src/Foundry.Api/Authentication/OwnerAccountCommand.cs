using System.Text;

namespace Foundry.Api.Authentication;

internal static class OwnerAccountCommand
{
    public static async Task<int> SetPasswordAsync(IServiceProvider services)
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Run this command in an interactive terminal.");
            return 1;
        }

        Console.Write("Owner username (Enter keeps the existing username): ");
        var username = Console.ReadLine()?.Trim();
        var password = ReadPassword("New owner password: ");
        var confirmation = ReadPassword("Confirm owner password: ");
        if (password.Length is < 15 or > 128 || password != confirmation)
        {
            Console.Error.WriteLine("Enter matching passwords with 15 to 128 characters.");
            return 1;
        }

        using var scope = services.CreateScope();
        var authentication = scope.ServiceProvider.GetRequiredService<OwnerAuthentication>();
        var result = await authentication.SetPasswordAsync(password, string.IsNullOrEmpty(username) ? null : username);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                Console.Error.WriteLine(error.Description);
            return 1;
        }

        Console.WriteLine("Owner credentials saved. Previous sessions are invalid.");
        return 0;
    }

    private static string ReadPassword(string prompt)
    {
        Console.Write(prompt);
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
                password.Length--;
            else if (!char.IsControl(key.KeyChar))
                password.Append(key.KeyChar);
        }
    }
}
