using ProfileGenie.Shared.Contracts;
using ProfileGenie.Shared.DTOs;

namespace ProfileGenie.Web.Services;

/// <summary>
/// Service for communicating with the Profile Genie API.
/// </summary>
public class ProfileGenieApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<ProfileGenieApiService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProfileGenieApiService"/> class.
    /// </summary>
    public ProfileGenieApiService(IHttpClientFactory httpClientFactory, ILogger<ProfileGenieApiService> logger)
    {
        _httpClient = httpClientFactory.CreateClient("ApiClient");
        _logger = logger;
    }

    /// <summary>
    /// Gets all researcher profiles.
    /// </summary>
    public async Task<IEnumerable<ResearcherProfileDto>> GetResearcherProfilesAsync()
    {
        _logger.LogInformation("Fetching researcher profiles from API");
        // TODO: Implement actual API call
        return new List<ResearcherProfileDto>();
    }

    /// <summary>
    /// Gets a researcher profile by ID.
    /// </summary>
    public async Task<ResearcherProfileDto?> GetResearcherProfileAsync(Guid id)
    {
        _logger.LogInformation("Fetching researcher profile {Id} from API", id);
        // TODO: Implement actual API call
        return null;
    }

    /// <summary>
    /// Creates a new researcher profile.
    /// </summary>
    public async Task<ResearcherProfileDto?> CreateResearcherProfileAsync(ResearcherProfileDto profile)
    {
        _logger.LogInformation("Creating researcher profile via API");
        // TODO: Implement actual API call
        return profile;
    }

    /// <summary>
    /// Gets all study applications.
    /// </summary>
    public async Task<IEnumerable<StudyApplicationDto>> GetStudyApplicationsAsync()
    {
        _logger.LogInformation("Fetching study applications from API");
        // TODO: Implement actual API call
        return new List<StudyApplicationDto>();
    }

    /// <summary>
    /// Creates a new study application.
    /// </summary>
    public async Task<StudyApplicationDto?> CreateStudyApplicationAsync(StudyApplicationDto application)
    {
        _logger.LogInformation("Creating study application via API");
        // TODO: Implement actual API call
        return application;
    }
}
