using Microsoft.AspNetCore.Http;
using StargateAPI.Business.Data;
using StargateAPI.Business.Queries;

namespace StargateAPI.Tests
{
    public class GetAstronautDutiesByNameHandlerTests
    {
        private readonly StargateContext _context;
        private readonly GetAstronautDutiesByNameHandler _handler;

        public GetAstronautDutiesByNameHandlerTests()
        {
            _context = TestDbContextFactory.Create();
            _handler = new GetAstronautDutiesByNameHandler(_context);
        }

        [Fact]
        public async Task Handle_NonexistentPerson_ThrowsBadHttpRequestException()
        {
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _handler.Handle(new GetAstronautDutiesByNameRequest { Name = "Nobody" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_EmptyName_ThrowsBadHttpRequestException()
        {
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _handler.Handle(new GetAstronautDutiesByNameRequest { Name = "" }, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ExistingPerson_ReturnsPersonAndDuties()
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
            _context.AstronautDuties.Add(new AstronautDuty
            {
                PersonId = person.Id,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1)
            });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetAstronautDutiesByNameRequest { Name = "Alice" }, CancellationToken.None);

            Assert.NotNull(result.Person);
            Assert.Equal("Alice", result.Person.Name);
            Assert.Single(result.AstronautDuties);
        }

        [Fact]
        public async Task Handle_MultipleDuties_ReturnsAllOrderedByDateDesc()
        {
            var person = new Person { Name = "Alice" };
            _context.People.Add(person);
            await _context.SaveChangesAsync();

            _context.AstronautDuties.Add(new AstronautDuty { PersonId = person.Id, Rank = "1LT", DutyTitle = "Commander", DutyStartDate = new DateTime(2024, 1, 1) });
            _context.AstronautDuties.Add(new AstronautDuty { PersonId = person.Id, Rank = "CPT", DutyTitle = "Pilot", DutyStartDate = new DateTime(2024, 6, 1) });
            await _context.SaveChangesAsync();

            var result = await _handler.Handle(new GetAstronautDutiesByNameRequest { Name = "Alice" }, CancellationToken.None);

            Assert.Equal(2, result.AstronautDuties.Count);
            Assert.Equal(new DateTime(2024, 6, 1), result.AstronautDuties[0].DutyStartDate);
        }
    }
}
