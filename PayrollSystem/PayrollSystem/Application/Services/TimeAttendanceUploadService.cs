using EFCore.BulkExtensions;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using PayrollSystem.Application.DTOs;
using PayrollSystem.Domain.Entities;
using PayrollSystem.Infrastructure.Data;

namespace PayrollSystem.Application.Services;

public interface ITimeAttendanceUploadService
{
    Task<UploadResultDto> UploadFromExcelAsync(Stream excelStream, string payrollNo, string? password = null);
}

public class TimeAttendanceUploadService : ITimeAttendanceUploadService
{
    private readonly PayrollDbContext _context;
    private readonly ILogger<TimeAttendanceUploadService> _logger;

    public TimeAttendanceUploadService(
        PayrollDbContext context,
        ILogger<TimeAttendanceUploadService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<UploadResultDto> UploadFromExcelAsync(Stream excelStream, string payrollNo, string? password = null)
    {
        var errors = new List<string>();
        
        try
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            
            var timeAttendanceList = new List<TimeAttendance>();

            // Copy stream to memory stream to make it seekable
            using var memoryStream = new MemoryStream();
            await excelStream.CopyToAsync(memoryStream);
            memoryStream.Position = 0;

            using (var package = string.IsNullOrWhiteSpace(password) 
                ? new ExcelPackage(memoryStream) 
                : new ExcelPackage(memoryStream, password))
            {
                // Try to find TimeAttendance sheet, fallback to first sheet
                var worksheet = package.Workbook.Worksheets
                    .FirstOrDefault(ws => ws.Name.Equals("TimeAttendance", 
                        StringComparison.OrdinalIgnoreCase))
                    ?? package.Workbook.Worksheets.FirstOrDefault();

                if (worksheet is null)
                {
                    return new UploadResultDto(false, "No worksheet found in Excel file", 0, errors);
                }

                int rowCount = worksheet.Dimension?.Rows ?? 0;
                
                if (rowCount < 2)
                {
                    return new UploadResultDto(false, "Excel file contains no data rows", 0, errors);
                }

                _logger.LogInformation("Processing {RowCount} rows from Excel", rowCount - 1);

                // Start from row 2 (row 1 is header)
                for (int row = 2; row <= rowCount; row++)
                {
                    try
                    {
                        // Skip completely empty rows
                        if (IsRowEmpty(worksheet, row))
                            continue;

                        var attendance = ParseTimeAttendanceRow(worksheet, row, payrollNo);
                        timeAttendanceList.Add(attendance);
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Row {row}: {ex.Message}");
                        _logger.LogWarning(ex, "Error parsing row {Row}", row);
                    }
                }
            }

            if (!timeAttendanceList.Any())
            {
                return new UploadResultDto(false, "No valid data found in Excel file", 0, errors);
            }

            // Use BulkExtensions for efficient bulk insert (borisdj)
            await _context.BulkInsertAsync(timeAttendanceList, options =>
            {
                options.BatchSize = 1000;
                options.SetOutputIdentity = true;
            });

            _logger.LogInformation(
                "Successfully uploaded {Count} time attendance records for payroll {PayrollNo}",
                timeAttendanceList.Count,
                payrollNo);

            return new UploadResultDto(
                true,
                $"Upload successful. Processed {timeAttendanceList.Count} records.",
                timeAttendanceList.Count,
                errors.Any() ? errors : null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for payroll {PayrollNo}", payrollNo);
            return new UploadResultDto(false, $"Upload failed: {ex.Message}", 0, errors);
        }
    }

    private static bool IsRowEmpty(ExcelWorksheet worksheet, int row)
    {
        // Check first 3 columns for any content
        return string.IsNullOrWhiteSpace(worksheet.Cells[row, 1].Text) &&
               string.IsNullOrWhiteSpace(worksheet.Cells[row, 2].Text) &&
               string.IsNullOrWhiteSpace(worksheet.Cells[row, 3].Text);
    }

    private static TimeAttendance ParseTimeAttendanceRow(
        ExcelWorksheet worksheet, 
        int row, 
        string payrollNo)
    {
        // Column mapping based on your Excel structure
        return new TimeAttendance
        {
            PayrollNo = payrollNo,
            EmployeeId = GetCellValue(worksheet, row, 1),
            LastName = GetCellValue(worksheet, row, 2),
            FirstName = GetCellValue(worksheet, row, 3),
            RegDaysWrk = GetDecimalValue(worksheet, row, 4),
            TardyHrs = GetDecimalValue(worksheet, row, 5),
            UndertimeHrs = GetDecimalValue(worksheet, row, 6),
            AbsentDays = GetDecimalValue(worksheet, row, 7),
            LwopDays = GetDecimalValue(worksheet, row, 8),
            VLDays = GetDecimalValue(worksheet, row, 9),
            SLDays = GetDecimalValue(worksheet, row, 10),
            OtherLvDays = GetDecimalValue(worksheet, row, 11),
            NiteDiff10 = GetDecimalValue(worksheet, row, 12),
            RegularOT = GetDecimalValue(worksheet, row, 13),
            RegOTNP10 = GetDecimalValue(worksheet, row, 14),
            LegalHolOT = GetDecimalValue(worksheet, row, 15),
            LegalHolOTNP10 = GetDecimalValue(worksheet, row, 16),
            LegalHolOTOver8 = GetDecimalValue(worksheet, row, 17),
            LegalHolOTOver8NP10 = GetDecimalValue(worksheet, row, 18),
            LegalHolRD = GetDecimalValue(worksheet, row, 19),
            LegalHolRDNP10 = GetDecimalValue(worksheet, row, 20),
            LegalHolRDOver8 = GetDecimalValue(worksheet, row, 21),
            LegalHolRDOver8NP10 = GetDecimalValue(worksheet, row, 22),
            SpeclHolOT = GetDecimalValue(worksheet, row, 23),
            SpeclHolOTNP10 = GetDecimalValue(worksheet, row, 24),
            SpeclHolidayOTOver8 = GetDecimalValue(worksheet, row, 25),
            SpeclHolOTOver8NP10 = GetDecimalValue(worksheet, row, 26),
            SpecialHolidayRD = GetDecimalValue(worksheet, row, 27),
            SpecialHolRDNP10 = GetDecimalValue(worksheet, row, 28),
            SpeclHolidayOnRDOver8 = GetDecimalValue(worksheet, row, 29),
            SpeclHolRDOver8NP10 = GetDecimalValue(worksheet, row, 30),
            RestDayOT = GetDecimalValue(worksheet, row, 31),
            RestDayOTNP10 = GetDecimalValue(worksheet, row, 32),
            RestDayOTOver8 = GetDecimalValue(worksheet, row, 33),
            RestDayOTOver8NP10 = GetDecimalValue(worksheet, row, 34),
            DoubleHolidayOT = GetDecimalValue(worksheet, row, 35),
            DoubleHolidayOTNP10 = GetDecimalValue(worksheet, row, 36),
            DoubleHolidayOTOver8 = GetDecimalValue(worksheet, row, 37),
            DoubleHolidayOTOver8NP10 = GetDecimalValue(worksheet, row, 38),
            DoubleHolidayRD = GetDecimalValue(worksheet, row, 39),
            DoubleHolRDNP10 = GetDecimalValue(worksheet, row, 40),
            DoubleHolOnRDOver8 = GetDecimalValue(worksheet, row, 41),
            DoubleHolRDOver8NP10 = GetDecimalValue(worksheet, row, 42),
            Remarks = GetCellValue(worksheet, row, 43, string.Empty),
            CreatedDate = DateTime.UtcNow
        };
    }

    private static string GetCellValue(ExcelWorksheet ws, int row, int col, string defaultValue = "")
    {
        var value = ws.Cells[row, col].Text;
        return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
    }

    private static decimal? GetDecimalValue(ExcelWorksheet ws, int row, int col)
    {
        var cell = ws.Cells[row, col];
        
        if (string.IsNullOrWhiteSpace(cell.Text))
            return null;
            
        if (cell.Value is double dbl)
            return (decimal)dbl;
        
        if (decimal.TryParse(cell.Text, out var parsed))
            return parsed;
            
        return null;
    }
}