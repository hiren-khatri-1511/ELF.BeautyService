using ELF.Beauty.Application.Requests;
using ELF.Beauty.Application.Services;
using ELF.Beauty.Data.Models;
using ELF.Beauty.Infrastructure.Repositories;
using Microsoft.Extensions.Logging;
using Moq;

namespace ELF.Beauty.Tests.Services
{
    [TestFixture]
    public class BreweryServiceTests
    {
        private Mock<IBreweryClient> _breweryClientMock;
        private ILogger<BreweryService> _logger;
        private BreweryService _service;

        [SetUp]
        public void SetUp()
        {
            _breweryClientMock = new Mock<IBreweryClient>();
            _logger = new LoggerFactory().CreateLogger<BreweryService>();
            _service = new BreweryService(_breweryClientMock.Object, _logger);
        }

        [TestCase(1, 50, 50, "Brewery 0001")]
        [TestCase(2, 50, 50, "Brewery 0051")]
        [TestCase(10, 100, 100, "Brewery 0901")]
        [TestCase(20, 50, 50, "Brewery 0951")]
        [TestCase(21, 50, 0, null)] // Page out of range (1000 items, 50 per page = 20 full pages)
        [TestCase(0, 0, 50, "Brewery 0001")] // Default behavior: PageIndex = 1, PageSize = 50
        public async Task GetBreweriesAsync_ReturnsCorrectPage(int pageIndex, int pageSize, int expectedCount, string? expectedFirstName)
        {
            var request = new GetBreweriesRequest
            {
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(GetBreweries);


            var result = await _service.GetBreweriesAsync(request);

            Assert.That(result.TotalResults, Is.EqualTo(1000));
            Assert.That(result.Breweries.Count(), Is.EqualTo(expectedCount));

            if (expectedCount > 0)
            {
                Assert.That(result.Breweries.First().Name, Is.EqualTo(expectedFirstName));
            }
        }

        [Test]
        public void GetBreweriesAsync_ThrowsArgumentNullException_WhenRequestIsNull()
        {
            Assert.ThrowsAsync<ArgumentNullException>(() => _service.GetBreweriesAsync(null));
        }

        [Test]
        public async Task GetBreweriesAsync_ReturnsEmptyResponse_WhenClientReturnsNull()
        {
            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync((IEnumerable<Brewery>)null);

            var request = new GetBreweriesRequest();

            var result = await _service.GetBreweriesAsync(request);

            Assert.NotNull(result);
            Assert.Null(result.Breweries);
        }

        [Test]
        public async Task GetBreweriesAsync_ReturnsEmptyResponse_WhenClientReturnsEmptyList()
        {
            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(new List<Brewery>());

            var request = new GetBreweriesRequest();

            var result = await _service.GetBreweriesAsync(request);

            Assert.NotNull(result);
            Assert.Null(result.Breweries);
            Assert.That(result.TotalResults, Is.EqualTo(0));
        }

        [Test]
        public async Task GetBreweriesAsync_MapsAndReturnsValidResults()
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Alpha", City = "Austin", Phone = "12345" },
                new Brewery { Name = "Beta", City = "Boston", Phone = null }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                PageIndex = 1,
                PageSize = 10,
                SortBy = "name"
            };

            var result = await _service.GetBreweriesAsync(request);

            Assert.NotNull(result);
            Assert.That(result.TotalResults, Is.EqualTo(2));
            Assert.That(result.Breweries.Count(), Is.EqualTo(2));

            var breweryList = result.Breweries.ToList();
            Assert.That(breweryList[0].Name, Is.EqualTo("Alpha"));
            Assert.That(breweryList[1].Name, Is.EqualTo("Beta"));
            Assert.That(breweryList[1].Phone, Is.EqualTo("N/A"));
        }

        [Test]
        public async Task GetBreweriesAsync_FiltersBySearchTerm()
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Alpha Brewery", City = "Austin", Phone = "111" },
                new Brewery { Name = "Beta", City = "Boston", Phone = "222" },
                new Brewery { Name = "Gamma", City = "Chicago", Phone = "333" }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                Search = "Boston",
                PageIndex = 1,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);

            Assert.That(result.Breweries.Count(), Is.EqualTo(1));
            Assert.That(result.Breweries.First().Name, Is.EqualTo("Beta"));
        }

        [Test]
        public async Task GetBreweriesAsync_AppliesPaginationCorrectly()
        {
            var breweries = Enumerable.Range(1, 100).Select(i =>
                new Brewery { Name = $"Brewery {i}", City = "City", Phone = $"000{i}" }).ToList();

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                PageIndex = 2,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);

            Assert.That(result.TotalResults, Is.EqualTo(100));
            Assert.That(result.Breweries.Count(), Is.EqualTo(10));
            Assert.That(result.Breweries.First().Name, Is.EqualTo("Brewery 11"));
        }

        [TestCase("name")]
        [TestCase("city")]
        [TestCase(null)]
        [TestCase("")]
        [TestCase("invalid")]
        public async Task GetBreweriesAsync_AppliesSortingCorrectly(string? sortBy)
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Zeta", City = "Dallas", Phone = "111" },
                new Brewery { Name = "Alpha", City = "Austin", Phone = "222" }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                SortBy = sortBy,
                PageIndex = 1,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);

            Assert.That(result.TotalResults, Is.EqualTo(2));

            var list = result.Breweries.ToList();

            if (sortBy == "name")
                Assert.That(list[0].Name, Is.EqualTo("Alpha"));
            else if (sortBy == "city")
                Assert.That(list[0].Name, Is.EqualTo("Alpha"));
        }

        [Test]
        public async Task GetBreweriesAsync_SortsCorrectly_WhenSearchIsEmpty()
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Zeta" },
                new Brewery { Name = "Alpha" }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                Search = "",
                SortBy = "name",
                SortDirection = "asc",
                PageIndex = 1,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);

            Assert.That(result.Breweries.First().Name, Is.EqualTo("Alpha"));
        }

        [TestCase("name", "asc", "Alpha", "Zeta")]
        [TestCase("name", "desc", "Zeta", "Alpha")]
        [TestCase("city", "asc", "Austin", "Dallas")]
        [TestCase("city", "desc", "Dallas", "Austin")]
        public async Task GetBreweriesAsync_SortsByDirectionCorrectly(string sortBy, string sortDirection, string expectedFirst, string expectedLast)
        {
            // Arrange
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Zeta", City = "Dallas", Phone = "111" },
                new Brewery { Name = "Alpha", City = "Austin", Phone = "222" }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>()))
                              .ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                SortBy = sortBy,
                SortDirection = sortDirection,
                PageIndex = 1,
                PageSize = 10
            };

            // Act
            var result = await _service.GetBreweriesAsync(request);
            var list = result.Breweries.ToList();

            // Assert
            if (sortBy == "city")
            {
                Assert.That(list.First().City, Is.EqualTo(expectedFirst));
                Assert.That(list.Last().City, Is.EqualTo(expectedLast));
            }
            else if (sortBy == "name")
            {
                Assert.That(list.First().Name, Is.EqualTo(expectedFirst));
                Assert.That(list.Last().Name, Is.EqualTo(expectedLast));
            }
        }

        [TestCase("asc")]
        [TestCase("desc")]
        public async Task GetBreweriesAsync_SortsByDistanceCorrectly(string sortDirection)
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Far", Latitude = 50.0, Longitude = 10.0 },
                new Brewery { Name = "Near", Latitude = 52.0, Longitude = 10.0 }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                SortBy = "distance",
                SortDirection = sortDirection,
                Latitude = 52.0,
                Longitude = 10.0,
                PageIndex = 1,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);
            var list = result.Breweries.ToList();

            if (sortDirection == "asc")
                Assert.That(list.First().Name, Is.EqualTo("Near"));
            else
                Assert.That(list.First().Name, Is.EqualTo("Far"));
        }

        [Test]
        public async Task GetBreweriesAsync_IgnoresInvalidSortDirection()
        {
            var breweries = new List<Brewery>
            {
                new Brewery { Name = "Zeta" },
                new Brewery { Name = "Alpha" }
            };

            _breweryClientMock.Setup(c => c.GetOpenBreweriesAsync(It.IsAny<int>())).ReturnsAsync(breweries);

            var request = new GetBreweriesRequest
            {
                SortBy = "name",
                SortDirection = "invalid", // should default to ascending
                PageIndex = 1,
                PageSize = 10
            };

            var result = await _service.GetBreweriesAsync(request);
            var list = result.Breweries.ToList();

            Assert.That(list.First().Name, Is.EqualTo("Alpha")); // ascending fallback
        }

        private List<Brewery> GetBreweries() => Enumerable.Range(1, 1000).Select(i => new Brewery
        {
            Name = $"Brewery {i:D4}",
            City = $"City {i % 10}",
            Phone = $"000-000-{i:D4}"
        }).ToList();
    }
}
