using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests
{
    public class CreateAstronautDutyHandlerTests
    {
        private readonly StargateContext _context;
        private readonly CreateAstronautDutyHandler _handler;

        public CreateAstronautDutyHandlerTests()
        {
            _context = TestDbContextFactory.Create();
            _handler = new CreateAstronautDutyHandler(_context);
        }

        private async Task<Person> SeedPerson(string name = "Test Person")
        {
            var person = new Person { Name = name };
            _context.People.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }

        [Fact]
        public async Task Handle_NewDutyForExistingPerson_CreatesAstronautDetail()
        {
            var person = await SeedPerson();

            var request = new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 15)
            };

            var result = await _handler.Handle(request, CancellationToken.None);

            Assert.NotNull(result);
            Assert.True(result.Success);
            var detail = await _context.AstronautDetails.FirstAsync();
            Assert.Equal("1LT", detail.CurrentRank);
            Assert.Equal("Commander", detail.CurrentDutyTitle);
            Assert.Equal(new DateTime(2024, 1, 15), detail.CareerStartDate);
            Assert.Null(detail.CareerEndDate);
        }

        [Fact]
        public async Task Handle_NewDutyForNonexistentPerson_ThrowsBadHttpRequestException()
        {
            var request = new CreateAstronautDuty
            {
                Name = "Nobody",
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = DateTime.Now
            };

            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _handler.Handle(request, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_SecondDuty_SetsPreviousDutyEndDate()
        {
            var person = await SeedPerson();
            var startDate1 = new DateTime(2024, 1, 1);
            var startDate2 = new DateTime(2024, 6, 15);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = startDate1
            }, CancellationToken.None);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "CPT",
                DutyTitle = "Pilot",
                DutyStartDate = startDate2
            }, CancellationToken.None);

            var duties = await _context.AstronautDuties.OrderBy(d => d.DutyStartDate).ToListAsync();
            Assert.Equal(2, duties.Count);
            Assert.Equal(startDate2.AddDays(-1), duties[0].DutyEndDate);
            Assert.Null(duties[1].DutyEndDate);
        }

        [Fact]
        public async Task Handle_SecondDuty_UpdatesAstronautDetail()
        {
            var person = await SeedPerson();

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1)
            }, CancellationToken.None);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "CPT",
                DutyTitle = "Pilot",
                DutyStartDate = new DateTime(2024, 6, 1)
            }, CancellationToken.None);

            var detail = await _context.AstronautDetails.FirstAsync();
            Assert.Equal("CPT", detail.CurrentRank);
            Assert.Equal("Pilot", detail.CurrentDutyTitle);
            Assert.Null(detail.CareerEndDate);
        }

        [Fact]
        public async Task Handle_RetiredDuty_SetsCareerEndDateToOneDayBeforeDutyStartDate()
        {
            var person = await SeedPerson();
            var dutyStartDate = new DateTime(2024, 6, 1);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1)
            }, CancellationToken.None);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "RETIRED",
                DutyStartDate = dutyStartDate
            }, CancellationToken.None);

            var detail = await _context.AstronautDetails.FirstAsync();
            Assert.Equal(dutyStartDate.AddDays(-1).Date, detail.CareerEndDate!.Value.Date);
        }

        [Fact]
        public async Task Handle_RetiredDutyOnFirstAssignment_SetsCareerEndDate()
        {
            var person = await SeedPerson();
            var dutyStartDate = new DateTime(2024, 6, 1);

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "RETIRED",
                DutyStartDate = dutyStartDate
            }, CancellationToken.None);

            var detail = await _context.AstronautDetails.FirstAsync();
            Assert.Equal(dutyStartDate.AddDays(-1).Date, detail.CareerEndDate!.Value.Date);
        }

        [Fact]
        public async Task Handle_NewDuty_DutyEndDateIsNull()
        {
            var person = await SeedPerson();

            await _handler.Handle(new CreateAstronautDuty
            {
                Name = person.Name,
                Rank = "1LT",
                DutyTitle = "Commander",
                DutyStartDate = new DateTime(2024, 1, 1)
            }, CancellationToken.None);

            var duty = await _context.AstronautDuties.FirstAsync();
            Assert.Null(duty.DutyEndDate);
        }
    }
}
