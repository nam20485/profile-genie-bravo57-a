namespace ProfileGenie.Data.Entities;

/// <summary>
/// Represents an automation job for processing study applications.
/// </summary>
public class AutomationJob
{
    /// <summary>
    /// Unique identifier for the automation job.
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Identifier of the study application associated with this job.
    /// </summary>
    public Guid StudyApplicationId { get; set; }

    /// <summary>
    /// Navigation property for the associated study application.
    /// </summary>
    public StudyApplication StudyApplication { get; set; } = null!;

    /// <summary>
    /// Type of automation job.
    /// </summary>
    public string JobType { get; set; } = string.Empty;

    /// <summary>
    /// Current status of the automation job.
    /// </summary>
    public JobStatus Status { get; set; }

    /// <summary>
    /// Progress percentage (0-100).
    /// </summary>
    public int ProgressPercentage { get; set; }

    /// <summary>
    /// Error message if the job failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Date the job was started.
    /// </summary>
    public DateTime? StartedAt { get; set; }

    /// <summary>
    /// Date the job was completed.
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Date the job was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Date the job was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}

/// <summary>
/// Enum representing the status of an automation job.
/// </summary>
public enum JobStatus
{
    Queued,
    Running,
    Completed,
    Failed,
    Cancelled
}
