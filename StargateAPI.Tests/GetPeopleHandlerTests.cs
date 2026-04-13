using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace StargateAPI.Tests
{
    public class GetPeopleHandlerTests
    {
        private readonly StargateContext _context;
        private readonly GetPeopleHandler _handler;

        public GetPeopleHandlerTests()
        {
            _context = TestDbContextFactory.Create();
            _handler = new GetPeopleHandler(_context);
        }

        [Fact]
        public async Task Handle_NoPeople_ReturnsEmptyList()
        {
            var result = await _handler.Handle(new GetPeople(), CancellationToken.None);

            Assert.NotNull(result);
            Assert.Empty(result.People);
        }

        [Fact]
        public async Task Handle_WithPeople_ReturnsAllPeople()
        {
            _context.People.Add(new Person { Name = "Alice" });
            _context.People.Add(new Person { Name = "Bob" });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetPeople(), CancellationToken.None);

            Assert.Equal(2, result.People.Count);
        }

        [Fact]
        public async Task Handle_PersonWithAstronautDetail_ReturnsDetailFields()
        {
            var person = new Person { Name = "Alice" };
            _context.People.Add(person);
            await _context.SaveChangesAsync();

            _context.AstronautDetails.Add(new AstronautDetail
            {
                PersonId = person.Id,
                CurrentRank = "1LT",
                CurrentDutyTitle = "Commander",
                CareerStartDate = new DateTime(2024, 1, 1)
            });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetPeople(), CancellationToken.None);

            Assert.Single(result.People);
            Assert.Equal("1LT", result.People[0].CurrentRank);
            Assert.Equal("Commander", result.People[0].CurrentDutyTitle);
        }

        [Fact]
        public async Task Handle_PersonWithoutAstronautDetail_ReturnsEmptyFields()
        {
            _context.People.Add(new Person { Name = "Alice" });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetPeople(), CancellationToken.None);

            Assert.Single(result.People);
            Assert.Equal(string.Empty, result.People[0].CurrentRank);
            Assert.Equal(string.Empty, result.People[0].CurrentDutyTitle);
            Assert.Null(result.People[0].CareerStartDate);
            Assert.Null(result.People[0].CareerEndDate);
        }
    }
}
