namespace ProfileGenie.Shared.Contracts;

/// <summary>
/// API response wrapper for consistent API responses.
/// </summary>
/// <typeparam name="T">The type of data contained in the response.</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the request was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The response data.
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Error message if the request failed.
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// List of validation errors.
    /// </summary>
    public List<string>? ValidationErrors { get; set; }

    /// <summary>
    /// Creates a successful response.
    /// </summary>
    public static ApiResponse<T> SuccessResponse(T data) => new() { Success = true, Data = data };

    /// <summary>
    /// Creates an error response.
    /// </summary>
    public static ApiResponse<T> ErrorResponse(string error) => new() { Success = false, Error = error };
}
