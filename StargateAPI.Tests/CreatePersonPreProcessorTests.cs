using Microsoft.AspNetCore.Http;
using StargateAPI.Business.Commands;
using StargateAPI.Business.Data;

namespace StargateAPI.Tests
{
    public class CreatePersonPreProcessorTests
    {
        private readonly StargateContext _context;
        private readonly CreatePersonPreProcessor _preProcessor;

        public CreatePersonPreProcessorTests()
        {
            _context = TestDbContextFactory.Create();
            _preProcessor = new CreatePersonPreProcessor(_context);
        }

        [Fact]
        public async Task Process_NewName_DoesNotThrow()
        {
            var request = new CreatePerson { Name = "New Person" };
            await _preProcessor.Process(request, CancellationToken.None);
        }

        [Fact]
        public async Task Process_ExistingName_ThrowsBadHttpRequestException()
        {
            _context.People.Add(new Person { Name = "Existing" });
            await _context.SaveChangesAsync();

            var request = new CreatePerson { Name = "Existing" };
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }

        [Fact]
        public async Task Process_EmptyName_ThrowsBadHttpRequestException()
        {
            var request = new CreatePerson { Name = "" };
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }

        [Fact]
        public async Task Process_WhitespaceName_ThrowsBadHttpRequestException()
        {
            var request = new CreatePerson { Name = "   " };
            await Assert.ThrowsAsync<BadHttpRequestException>(
                () => _preProcessor.Process(request, CancellationToken.None));
        }
    }
}
