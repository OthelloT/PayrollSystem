namespace PayrollSystem.Application.DTOs;

public record ExportResultDto(
    bool Success,
    byte[]? FileData,
    string Message,
    int PayRegCount = 0,
    int OTRegCount = 0
);
