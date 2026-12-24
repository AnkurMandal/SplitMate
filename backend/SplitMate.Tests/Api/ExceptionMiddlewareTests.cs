using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using SplitMate.Api.Exceptions;
using SplitMate.Api.Middleware;

namespace SplitMate.Tests.Api;

public class ExceptionMiddlewareTests
{
    public static TheoryData<Exception, int> KnownErrors => new()
    {
        { new BadRequestException("Test message"), 400 },
        { new UnauthorizedException("Test message"), 401 },
        { new ForbiddenException("Test message"), 403 },
        { new NotFoundException("Test message"), 404 },
        { new ConflictException("Test message"), 409 }
    };

    [Theory]
    [MemberData(nameof(KnownErrors))]
    public async Task KnownError_ReturnsItsStatusCodeAndMessage(Exception exception, int expectedStatus)
    {
        var (status, body) = await RunAsync(exception);

        Assert.Equal(expectedStatus, status);
        Assert.Contains("Test message", body);
    }

    [Fact]
    public async Task UnexpectedError_Returns500AndHidesTheDetails()
    {
        var (status, body) = await RunAsync(new InvalidOperationException("secret detail"));

        Assert.Equal(500, status);
        Assert.DoesNotContain("secret detail", body);
    }

    private static async Task<(int Status, string Body)> RunAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();
        var middleware = new ExceptionMiddleware(_ => throw exception, NullLogger<ExceptionMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Position = 0;
        return (context.Response.StatusCode, await new StreamReader(context.Response.Body).ReadToEndAsync());
    }
}
