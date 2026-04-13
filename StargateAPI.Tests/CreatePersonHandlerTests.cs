using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;

namespace StargateAPI.Tests;

public static class TestDbContextFactory
{
    public static StargateContext Create()
    {
        var options = new DbContextOptionsBuilder<StargateContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        var context = new StargateContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}

public class CreatePersonHandlerTests
{
    private readonly StargateContext _context;
    private readonly CreatePersonHandler _handler;

    public CreatePersonHandlerTests()
    {
        _context = TestDbContextFactory.Create();
        _handler = new CreatePersonHandler(_context);
    }

    [Fact]
    public async Task Handle_ValidRequest_CreatesAPerson()
    {
        var request = new CreatePerson { Name = "John Doe" };

        var result = await _handler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotEqual(0, result.Id);
        var person = await _context.People.FirstAsync();
        Assert.Equal("John Doe", person.Name);
    }

    [Fact]
    public async Task Handle_CreateMultiplePersons_AllCreatedWithUniqueIds()
    {
        var person1 = new CreatePerson { Name = "Alice" };
        var person2 = new CreatePerson { Name = "Bob" };
        await _handler.Handle(person1, CancellationToken.None);
        await _handler.Handle(person2, CancellationToken.None);

        var people = await _context.People.ToListAsync();
        Assert.Equal(2, people.Count);
        Assert.NotEqual(people[0].Id, people[1].Id);
    }
}











