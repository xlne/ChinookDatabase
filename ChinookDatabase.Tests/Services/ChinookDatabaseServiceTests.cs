using ChinookDatabase.Models;
using ChinookDatabase.Services;
using FakeItEasy;
using FluentAssertions;
using Xunit;

namespace ChinookDatabase.Tests.Services;

public class ChinookDatabaseServiceTests
{
    [Fact]
    public void GetTop1000Tracks_Should_Return_Track()
    {
        // Arrange
        var fakeService = A.Fake<IChinookDatabaseService>();
        A.CallTo(() => fakeService.GetTop1000Tracks()).Returns(A.Fake<IEnumerable<Track>>());

        // Act
        var result = fakeService.GetTop1000Tracks();

        // Assert
        result.Should().BeOfType<Task<IEnumerable<Track>>>();
        A.CallTo(() => fakeService.GetTop1000Tracks()).MustHaveHappenedOnceExactly();
        
    }
}
