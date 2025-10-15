using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PayrollSystem.Infrastructure.Data;
using System.Drawing;

namespace PayrollSystem.Application.Services;

public interface IOvertimeCalculationService
{
    Task<(bool Success, byte[]? FileData, string Message)> CalculateAndExportOvertimeAsync(string payrollNo);
}

public class OvertimeCalculationService : IOvertimeCalculationService
{
    private readonly PayrollDbContext _context;
    private readonly ILogger<OvertimeCalculationService> _logger;

    public OvertimeCalculationService(
        PayrollDbContext context,
        ILogger<OvertimeCalculationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, byte[]? FileData, string Message)> CalculateAndExportOvertimeAsync(string payrollNo)
    {
        try
        {
            // Get ATT DEDUCTION and OVERTIME directly from PAYREG
            var payrollData = await _context.PayRegs
                .Where(p => p.PayrollNo == payrollNo)
                .Select(p => new
                {
                    p.EmployeeId,
                    p.LastName,
                    p.FirstName,
                    AttDeduction = p.AttDeduction ?? 0,
                    Overtime = p.Overtime ?? 0
                })
                .OrderBy(x => x.EmployeeId)
                .ToListAsync();

            if (!payrollData.Any())
            {
                return (false, null, $"No data found for Payroll # {payrollNo}");
            }

            // Create Excel export
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("OVERTIME_CALCULATION");

            // Headers
            var headers = new[] { "EMPLOYEE ID#", "LAST NAME", "FIRST NAME", "ATT DEDUCTION", "OVERTIME" };
            for (int i = 0; i < headers.Length; i++)
                sheet.Cells[1, i + 1].Value = headers[i];

            // Style header
            using (var range = sheet.Cells[1, 1, 1, headers.Length])
            {
                range.Style.Font.Bold = true;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));
                range.Style.Font.Color.SetColor(Color.White);
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            }

            // Data rows
            int row = 2;
            foreach (var item in payrollData)
            {
                sheet.Cells[row, 1].Value = item.EmployeeId;
                sheet.Cells[row, 2].Value = item.LastName;
                sheet.Cells[row, 3].Value = item.FirstName;
                sheet.Cells[row, 4].Value = item.AttDeduction;
                sheet.Cells[row, 5].Value = item.Overtime;

                // Format numeric columns
                sheet.Cells[row, 4, row, 5].Style.Numberformat.Format = "#,##0.00";
                row++;
            }

            sheet.Cells.AutoFitColumns();

            var fileData = package.GetAsByteArray();

            _logger.LogInformation(
                "Overtime calculation completed for {PayrollNo}: {Count} employees",
                payrollNo, payrollData.Count);

            return (true, fileData, $"Export successful: {payrollData.Count} employees calculated");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Overtime calculation failed for payroll {PayrollNo}", payrollNo);
            return (false, null, $"Calculation failed: {ex.Message}");
        }
    }
}
