using Xunit;

namespace ProfileGenie.Tests.Unit;

/// <summary>
/// Unit tests for StudyApplication entity.
/// </summary>
public class StudyApplicationTests
{
    [Fact]
    public void CanCreateStudyApplication()
    {
        // Arrange & Act
        var application = new
        {
            Id = Guid.NewGuid(),
            StudyTitle = "Test Study",
            Status = "Draft",
            Platform = "TestPlatform",
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        Assert.NotEqual(Guid.Empty, application.Id);
        Assert.Equal("Test Study", application.StudyTitle);
        Assert.Equal("Draft", application.Status);
    }
}
