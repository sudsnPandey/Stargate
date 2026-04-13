using Microsoft.AspNetCore.Http;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests
{
    public class CreateAstronautDutyPreProcessorTests
    {
        private readonly StargateContext _context;
        private readonly CreateAstronautDutyPreProcessor _preProcessor;

        public CreateAstronautDutyPreProcessorTests()
        {
            _context = TestDbContextFactory.Create();
            _preProcessor = new CreateAstronautDutyPreProcessor(_context);
        }

        [Fact]
        public async Task Process_NonexistentPerson_ThrowsBadHttpRequestException()
        {
            var request = new CreateAstronautDuty
            {
                Name = "Nobody",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            };

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }

        [Fact]
        public async Task Process_ExistingPersonValidRequest_DoesNotThrow()
        {
            _context.People.Add(new Person { Name = "Test" });
            await _context.SaveChangesAsync();

            var request = new CreateAstronautDuty
            {
                Name = "Test",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            };

            await _preProcessor.Process(request, CancellationToken.None);
        }

        [Fact]
        public async Task Process_DuplicateDuty_ThrowsBadHttpRequestException()
        {
            var person = new Person { Name = "Test" };
            _context.People.Add(person);
            var startDate = new DateTime(2024, 1, 1);
            _context.AstronautDuties.Add(new AstronautDuty
            {
                PersonId = 1,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = startDate
            });
            await _context.SaveChangesAsync();

            var request = new CreateAstronautDuty
            {
                Name = "Test",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = startDate
            };

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }

        [Fact]
        public async Task Process_SameTitleAndRankAsCurrentOpenDuty_ThrowsBadHttpRequestException()
        {
            var person = new Person { Name = "Test" };
            _context.People.Add(person);
            _context.AstronautDuties.Add(new AstronautDuty
            {
                PersonId = 1,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1),
                DutyEndDate = null
            });
            await _context.SaveChangesAsync();

            var request = new CreateAstronautDuty
            {
                Name = "Test",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 6, 1)
            };

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }

        [Fact]
        public async Task Process_DifferentTitleAndRankAllowed_WithCurrentOpenDuty()
        {
            var person = new Person { Name = "Test" };
            _context.People.Add(person);
            _context.AstronautDuties.Add(new AstronautDuty
            {
                PersonId = 1,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1),
                DutyEndDate = null
            });
            await _context.SaveChangesAsync();

            var request = new CreateAstronautDuty
            {
                Name = "Test",
                Rank = "CPT",
                DutyTitle = "Pilot",
                DutyStartDate = new DateTime(2024, 6, 1)
            };

            await _preProcessor.Process(request, CancellationToken.None);
        }
    }
}
