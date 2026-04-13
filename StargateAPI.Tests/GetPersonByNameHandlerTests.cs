using Microsoft.AspNetCore.Http;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace StargateAPI.Tests
{
    public class GetPersonByNameHandlerTests
    {
        private readonly StargateContext _context;
        private readonly GetPersonByNameHandler _handler;

        public GetPersonByNameHandlerTests()
        {
            _context = TestDbContextFactory.Create();
            _handler = new GetPersonByNameHandler(_context);
        }

        [Fact]
        public async Task Handle_ExistingPerson_ReturnsPerson()
        {
            _context.People.Add(new Person { Name = "Alice" });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetPersonByName { Name = "Alice" }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("Alice", result.Person?.Name);
        }

        [Fact]
        public async Task Handle_NonexistentPerson_ReturnsNullPerson()
        {
            var result = await _handler.Handle(new GetPersonByName { Name = "Nobody" }, CancellationToken.None);

            Assert.NotNull(result);
            Assert.Null(result.Person);
        }

        [Fact]
        public async Task Handle_EmptyName_ThrowsBadHttpRequestException()
        {
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _handler.Handle(new GetPersonByName { Name = "" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_PersonWithDetail_ReturnsDetailFields()
        {
            var person = new Person { Name = "Alice" };
            _context.People.Add(person);
            await _context.SaveChangesAsync();

            _context.AstronautDetails.Add(new AstronautDetail
            {
                PersonId = person.Id,
                CurrentRank = "CPT",
                CurrentDutyTitle = "Pilot",
                CareerStartDate = new DateTime(2023, 5, 1)
            });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetPersonByName { Name = "Alice" }, CancellationToken.None);

            Assert.Equal("CPT", result.Person!.CurrentRank);
            Assert.Equal("Pilot", result.Person.CurrentDutyTitle);
        }
    }
}
