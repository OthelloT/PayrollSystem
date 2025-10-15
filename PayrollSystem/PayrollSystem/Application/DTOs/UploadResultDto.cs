namespace PayrollSystem.Application.DTOs;

public record UploadResultDto(
    bool Success,
    string Message,
    int RecordsProcessed,
    List<string>? Errors = null
);
