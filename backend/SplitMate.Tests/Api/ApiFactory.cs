using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace SplitMate.Tests.Api;

// Starts the real API in memory, with its own signing key. These tests stop before the database is used.
public class ApiFactory : WebApplicationFactory<Program>
{
    public const string Key = "a-key-that-is-only-used-in-these-tests";

    protected override void ConfigureWebHost(IWebHostBuilder builder) => builder.UseSetting("Jwt:Key", Key);
}
