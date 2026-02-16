namespace ProfileGenie.Data.Entities;

/// <summary>
/// Represents a researcher profile in the system.
/// </summary>
public class ResearcherProfile
{
    /// <summary>
    /// Unique identifier for the researcher profile.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Full name of the researcher.
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Email address of the researcher.
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Institution or organization affiliation.
    /// </summary>
    public string? Institution { get; set; }

    /// <summary>
    /// Department within the institution.
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// Research area or field of study.
    /// </summary>
    public string? ResearchArea { get; set; }

    /// <summary>
    /// Date the profile was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the profile was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property for associated study applications.
    /// </summary>
    public ICollection<StudyApplication> StudyApplications { get; set; } = new List<StudyApplication>();
}
