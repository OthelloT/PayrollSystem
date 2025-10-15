using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using PayrollSystem.Application.DTOs;
using PayrollSystem.Infrastructure.Data;
using System.Drawing;

namespace PayrollSystem.Application.Services;

public interface IPayrollExportService
{
    Task<ExportResultDto> ExportPayrollDataAsync(string payrollNo);
}

public class PayrollExportService : IPayrollExportService
{
    private readonly PayrollDbContext _context;
    private readonly ILogger<PayrollExportService> _logger;

    public PayrollExportService(
        PayrollDbContext context,
        ILogger<PayrollExportService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ExportResultDto> ExportPayrollDataAsync(string payrollNo)
    {
        try
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            var payRegData = await _context.PayRegs
                .Where(p => p.PayrollNo == payrollNo)
                .OrderBy(p => p.EmployeeId)
                .AsNoTracking()
                .ToListAsync();

            var otRegData = await _context.OTRegs
                .Where(o => o.PayrollNo == payrollNo)
                .OrderBy(o => o.EmployeeId)
                .ThenBy(o => o.Date)
                .AsNoTracking()
                .ToListAsync();

            if (!payRegData.Any() && !otRegData.Any())
            {
                return new ExportResultDto(false, null, $"No data found for Payroll # {payrollNo}");
            }

            using var package = new ExcelPackage();
            
            CreatePayRegSheet(package, payRegData);
            CreateOTRSheet(package, otRegData);

            var fileData = package.GetAsByteArray();

            _logger.LogInformation(
                "Export completed for {PayrollNo}: {PayRegCount} PAYREG, {OTRegCount} OTR",
                payrollNo, payRegData.Count, otRegData.Count);

            return new ExportResultDto(true, fileData,
                $"Export successful: {payRegData.Count} PAYREG records, {otRegData.Count} OTR records",
                payRegData.Count, otRegData.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Export failed for payroll {PayrollNo}", payrollNo);
            return new ExportResultDto(false, null, $"Export failed: {ex.Message}");
        }
    }

    private static void CreatePayRegSheet(ExcelPackage package, List<Domain.Entities.PayReg> data)
    {
        var sheet = package.Workbook.Worksheets.Add("PAYREG");

        var headers = new[]
        {
            "PAYROLL #", "PAY DATE", "PAY CODE", "EMPLOYEE ID#", "LAST NAME", "FIRST NAME",
            "FILE STATUS", "TAX STATUS", "MONTHLY SALARY RATE", "BASIC SALARY", "DAILY RATE",
            "SALARY RATE TYPE", "ATT DEDUCTION", "OVERTIME", "OTHER TX INCOME", "ADJUSTMENTS",
            "GROSS INCOME", "EMPLOYEE SSS", "EMPLOYEE MCR", "EMPLOYEE PAG-IBIG", "TAXABLE INCOME",
            "WITHOLDING TAX", "NET SALARY AFTER TAX", "OTHER NTX INCOME", "LOAN PAYMENTS",
            "DEDUCTIONS", "NET SALARY", "EMPLOYER SSS", "EMPLOYER MCR", "EMPLOYER EC",
            "EMPLOYER PAG-IBIG", "PAYROLL COST", "PREVIOUS YTD GROSS", "PREVIOUS YTD WITHOLDING",
            "PREVIOUS YTD SSS", "PREVIOUS YTD MCR", "PREVIOUS YTD PAG-IBIG", "PREVIOUS YTD BON/13TH NT",
            "PREVIOUS YTD BON/13TH TX", "PAYMENT TYPE", "BANK ACCT#", "BANK NAME", "COMMENT FIELD",
            "ERROR FIELD", "DATE EMPLOYED", "DATE TERMINATED", "COST CENTER", "CURRENCY",
            "EXCHANGE RATE", "TAX TABLE", "PAYMENT FREQ", "MTD GROSS", "MTD BASIC",
            "MTD SSS EMPLOYEE", "MTD MCR EMPLOYEE", "MTD PAG-IBIG EMPLOYEE", "MTD SSS EMPLOYER",
            "MTD MCR EMPLOYER", "MTD EC EMPLOYER", "MTD PAG-IBIG EMPLOYER", "MTD WH TAX",
            "MONTHLY SALARY RATE", "MONTHLY ALLOW", "MTD NTX", "FROM", "TO"
        };

        for (int i = 0; i < headers.Length; i++)
            sheet.Cells[1, i + 1].Value = headers[i];

        using (var range = sheet.Cells[1, 1, 1, headers.Length])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }

        int row = 2;
        foreach (var item in data)
        {
            int col = 1;
            sheet.Cells[row, col++].Value = item.PayrollNo;
            sheet.Cells[row, col++].Value = item.PayDate?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.PayCode;
            sheet.Cells[row, col++].Value = item.EmployeeId;
            sheet.Cells[row, col++].Value = item.LastName;
            sheet.Cells[row, col++].Value = item.FirstName;
            sheet.Cells[row, col++].Value = item.FileStatus;
            sheet.Cells[row, col++].Value = item.TaxStatus;
            sheet.Cells[row, col++].Value = item.MonthlySalaryRate;
            sheet.Cells[row, col++].Value = item.BasicSalary;
            sheet.Cells[row, col++].Value = item.DailyRate;
            sheet.Cells[row, col++].Value = item.SalaryRateType;
            sheet.Cells[row, col++].Value = item.AttDeduction;
            sheet.Cells[row, col++].Value = item.Overtime;
            sheet.Cells[row, col++].Value = item.OtherTxIncome;
            sheet.Cells[row, col++].Value = item.Adjustments;
            sheet.Cells[row, col++].Value = item.GrossIncome;
            sheet.Cells[row, col++].Value = item.EmployeeSSS;
            sheet.Cells[row, col++].Value = item.EmployeeMCR;
            sheet.Cells[row, col++].Value = item.EmployeePagIbig;
            sheet.Cells[row, col++].Value = item.TaxableIncome;
            sheet.Cells[row, col++].Value = item.WithholdingTax;
            sheet.Cells[row, col++].Value = item.NetSalaryAfterTax;
            sheet.Cells[row, col++].Value = item.OtherNtxIncome;
            sheet.Cells[row, col++].Value = item.LoanPayments;
            sheet.Cells[row, col++].Value = item.Deductions;
            sheet.Cells[row, col++].Value = item.NetSalary;
            sheet.Cells[row, col++].Value = item.EmployerSSS;
            sheet.Cells[row, col++].Value = item.EmployerMCR;
            sheet.Cells[row, col++].Value = item.EmployerEC;
            sheet.Cells[row, col++].Value = item.EmployerPagIbig;
            sheet.Cells[row, col++].Value = item.PayrollCost;
            sheet.Cells[row, col++].Value = item.PreviousYtdGross;
            sheet.Cells[row, col++].Value = item.PreviousYtdWithholding;
            sheet.Cells[row, col++].Value = item.PreviousYtdSSS;
            sheet.Cells[row, col++].Value = item.PreviousYtdMCR;
            sheet.Cells[row, col++].Value = item.PreviousYtdPagIbig;
            sheet.Cells[row, col++].Value = item.PreviousYtdBon13thNT;
            sheet.Cells[row, col++].Value = item.PreviousYtdBon13thTX;
            sheet.Cells[row, col++].Value = item.PaymentType;
            sheet.Cells[row, col++].Value = item.BankAcctNo;
            sheet.Cells[row, col++].Value = item.BankName;
            sheet.Cells[row, col++].Value = item.CommentField;
            sheet.Cells[row, col++].Value = item.ErrorField;
            sheet.Cells[row, col++].Value = item.DateEmployed?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.DateTerminated?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.CostCenter;
            sheet.Cells[row, col++].Value = item.Currency;
            sheet.Cells[row, col++].Value = item.ExchangeRate;
            sheet.Cells[row, col++].Value = item.TaxTable;
            sheet.Cells[row, col++].Value = item.PaymentFreq;
            sheet.Cells[row, col++].Value = item.MtdGross;
            sheet.Cells[row, col++].Value = item.MtdBasic;
            sheet.Cells[row, col++].Value = item.MtdSSSEmployee;
            sheet.Cells[row, col++].Value = item.MtdMCREmployee;
            sheet.Cells[row, col++].Value = item.MtdPagIbigEmployee;
            sheet.Cells[row, col++].Value = item.MtdSSSEmployer;
            sheet.Cells[row, col++].Value = item.MtdMCREmployer;
            sheet.Cells[row, col++].Value = item.MtdECEmployer;
            sheet.Cells[row, col++].Value = item.MtdPagIbigEmployer;
            sheet.Cells[row, col++].Value = item.MtdWHTax;
            sheet.Cells[row, col++].Value = item.MonthlySalaryRate;
            sheet.Cells[row, col++].Value = item.MonthlyAllow;
            sheet.Cells[row, col++].Value = item.MtdNTX;
            sheet.Cells[row, col++].Value = item.FromDate?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.ToDate?.ToString("M/d/yyyy");
            row++;
        }

        sheet.Cells.AutoFitColumns();
    }

    private static void CreateOTRSheet(ExcelPackage package, List<Domain.Entities.OTReg> data)
    {
        var sheet = package.Workbook.Worksheets.Add("OTR");

        var headers = new[]
        {
            "PAYROLL #", "PAY DATE", "PAY CODE", "EMPLOYEE ID#", "LAST NAME", "FIRST NAME",
            "FILE STATUS", "OT CODE", "DATE", "COST CENTER", "OT RATE", "OT HOURS",
            "OT MINUTES", "OT AMOUNT", "OT NP HOURS", "OT NP MINUTES", "OT NP AMOUNT",
            "OT NP2 HOURS", "OT NP2 MINUTES", "OT NP2 AMOUNT", "OT AND NP AMOUNT",
            "RECUR START", "RECUR END", "FREQ", "REMARKS", "SYSTEM OT HOURS",
            "SYSTEM OT TIME", "SYSTEM NP HOURS", "SYSTEM NP TIME", "FROM", "TO", "JE COST CENTER"
        };

        for (int i = 0; i < headers.Length; i++)
            sheet.Cells[1, i + 1].Value = headers[i];

        using (var range = sheet.Cells[1, 1, 1, headers.Length])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(79, 129, 189));
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }

        int row = 2;
        foreach (var item in data)
        {
            int col = 1;
            sheet.Cells[row, col++].Value = item.PayrollNo;
            sheet.Cells[row, col++].Value = item.PayDate?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.PayCode;
            sheet.Cells[row, col++].Value = item.EmployeeId;
            sheet.Cells[row, col++].Value = item.LastName;
            sheet.Cells[row, col++].Value = item.FirstName;
            sheet.Cells[row, col++].Value = item.FileStatus;
            sheet.Cells[row, col++].Value = item.OTCode;
            sheet.Cells[row, col++].Value = item.Date?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.CostCenter;
            sheet.Cells[row, col++].Value = item.OTRate;
            sheet.Cells[row, col++].Value = item.OTHours;
            sheet.Cells[row, col++].Value = item.OTMinutes;
            sheet.Cells[row, col++].Value = item.OTAmount;
            sheet.Cells[row, col++].Value = item.OTNPHours;
            sheet.Cells[row, col++].Value = item.OTNPMinutes;
            sheet.Cells[row, col++].Value = item.OTNPAmount;
            sheet.Cells[row, col++].Value = item.OTNP2Hours;
            sheet.Cells[row, col++].Value = item.OTNP2Minutes;
            sheet.Cells[row, col++].Value = item.OTNP2Amount;
            sheet.Cells[row, col++].Value = item.OTAndNPAmount;
            sheet.Cells[row, col++].Value = item.RecurStart?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.RecurEnd?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.Freq;
            sheet.Cells[row, col++].Value = item.Remarks;
            sheet.Cells[row, col++].Value = item.SystemOTHours;
            sheet.Cells[row, col++].Value = item.SystemOTTime;
            sheet.Cells[row, col++].Value = item.SystemNPHours;
            sheet.Cells[row, col++].Value = item.SystemNPTime;
            sheet.Cells[row, col++].Value = item.FromDate?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.ToDate?.ToString("M/d/yyyy");
            sheet.Cells[row, col++].Value = item.JECostCenter;
            row++;
        }

        sheet.Cells.AutoFitColumns();
    }
}