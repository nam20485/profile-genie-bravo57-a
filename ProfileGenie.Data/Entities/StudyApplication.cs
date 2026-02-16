namespace ProfileGenie.Data.Entities;

/// <summary>
/// Represents a study application in the system.
/// </summary>
public class StudyApplication
{
    /// <summary>
    /// Unique identifier for the study application.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the researcher profile associated with this application.
    /// </summary>
    public Guid ResearcherProfileId { get; set; }

    /// <summary>
    /// Navigation property for the associated researcher profile.
    /// </summary>
    public ResearcherProfile ResearcherProfile { get; set; } = null!;

    /// <summary>
    /// Title of the study.
    /// </summary>
    public string StudyTitle { get; set; } = string.Empty;

    /// <summary>
    /// Brief description of the study.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Current status of the application.
    /// </summary>
    public ApplicationStatus Status { get; set; }

    /// <summary>
    /// Platform where the study is being submitted.
    /// </summary>
    public string Platform { get; set; } = string.Empty;

    /// <summary>
    /// Date the application was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>
    /// Date the application was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the application was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Navigation property for associated automation jobs.
    /// </summary>
    public ICollection<AutomationJob> AutomationJobs { get; set; } = new List<AutomationJob>();
}

/// <summary>
/// Enum representing the status of a study application.
/// </summary>
public enum ApplicationStatus
{
    Draft,
    Pending,
    Submitted,
    InReview,
    Approved,
    Rejected,
    Completed
}
