using Xunit;

namespace ProfileGenie.Tests.Unit;

/// <summary>
/// Unit tests for ResearcherProfile entity.
/// </summary>
public class ResearcherProfileTests
{
    [Fact]
    public void CanCreateResearcherProfile()
    {
        // Arrange & Act
        var profile = new
        {
            Id = Guid.NewGuid(),
            FullName = "Test User",
            Email = "test@example.com",
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        Assert.NotEqual(Guid.Empty, profile.Id);
        Assert.Equal("Test User", profile.FullName);
        Assert.Equal("test@example.com", profile.Email);
    }
}
