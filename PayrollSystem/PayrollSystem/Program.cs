using Microsoft.EntityFrameworkCore;
using PayrollSystem.Application.Services;
using PayrollSystem.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<PayrollDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITimeAttendanceUploadService, TimeAttendanceUploadService>();
builder.Services.AddScoped<IPayrollExportService, PayrollExportService>();
builder.Services.AddScoped<IOvertimeCalculationService, OvertimeCalculationService>();

var app = builder.Build();

app.MapGet("/", () => "Payroll System API is running!");

app.MapPost("/api/timeattendance/upload", async (
    IFormFile file,
    string payrollNo,
    string? password,
    ITimeAttendanceUploadService uploadService) =>
{
    if (file is null || file.Length == 0)
        return Results.BadRequest(new { Message = "No file uploaded" });

    if (string.IsNullOrWhiteSpace(payrollNo))
        return Results.BadRequest(new { Message = "Payroll # is required" });

    using var stream = file.OpenReadStream();
    var result = await uploadService.UploadFromExcelAsync(stream, payrollNo, password);

    return result.Success 
        ? Results.Ok(result)
        : Results.BadRequest(result);
});

app.MapGet("/api/payroll/export/{payrollNo}", async (
    string payrollNo,
    IPayrollExportService exportService) =>
{
    if (string.IsNullOrWhiteSpace(payrollNo))
        return Results.BadRequest(new { Message = "Payroll # is required" });

    var result = await exportService.ExportPayrollDataAsync(payrollNo);

    if (result.Success && result.FileData is not null)
    {
        return Results.File(
            result.FileData,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Payroll_{payrollNo}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx");
    }

    return Results.BadRequest(new { result.Message });
});

app.MapGet("/api/payroll/overtime/calculate/{payrollNo}", async (
    string payrollNo,
    IOvertimeCalculationService calculationService) =>
{
    if (string.IsNullOrWhiteSpace(payrollNo))
        return Results.BadRequest(new { Message = "Payroll # is required" });

    var result = await calculationService.CalculateAndExportOvertimeAsync(payrollNo);

    if (result.Success && result.FileData is not null)
    {
        return Results.File(
            result.FileData,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Overtime_Calculation_{payrollNo}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx");
    }

    return Results.BadRequest(new { result.Message });
});

app.Run();