using Microsoft.EntityFrameworkCore;
using PayrollSystem.Domain.Entities;

namespace PayrollSystem.Infrastructure.Data;

public class PayrollDbContext : DbContext
{
    public PayrollDbContext(DbContextOptions<PayrollDbContext> options) 
        : base(options)
    {
    }

    public DbSet<PayReg> PayRegs => Set<PayReg>();
    public DbSet<OTReg> OTRegs => Set<OTReg>();
    public DbSet<TimeAttendance> TimeAttendances => Set<TimeAttendance>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PayReg>()
            .HasIndex(p => p.PayrollNo)
            .HasDatabaseName("IX_PayReg_PayrollNo");

        modelBuilder.Entity<OTReg>()
            .HasIndex(o => o.PayrollNo)
            .HasDatabaseName("IX_OTReg_PayrollNo");

        modelBuilder.Entity<TimeAttendance>()
            .HasIndex(t => t.PayrollNo)
            .HasDatabaseName("IX_TimeAttendance_PayrollNo");

        SeedPayRegData(modelBuilder);
        SeedOTRegData(modelBuilder);
    }

    private static void SeedPayRegData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PayReg>().HasData(
            new PayReg
            {
                Id = 1,
                PayrollNo = "61",
                PayDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                PayCode = "BROADSPIRE-SEMI",
                EmployeeId = "67008",
                LastName = "GARCIA",
                FirstName = "ANNELIE",
                FileStatus = "EMPLOYEE",
                TaxStatus = "S",
                MonthlySalaryRate = 49687.17m,
                BasicSalary = 49687.17m,
                DailyRate = 2284.47m,
                SalaryRateType = "PER MONTH",
                AttDeduction = 0.00m,
                Overtime = 5068.66m,
                OtherTxIncome = 375.00m,
                Adjustments = 0.00m,
                GrossIncome = 30287.25m,
                EmployeeSSS = 0.00m,
                EmployeeMCR = 372.66m,
                EmployeePagIbig = 0.00m,
                TaxableIncome = 4561.90m,
                WithholdingTax = 25725.35m,
                NetSalaryAfterTax = 2000.00m,
                OtherNtxIncome = 2312.07m,
                LoanPayments = 0.00m,
                Deductions = 25040.62m,
                NetSalary = 0.00m,
                EmployerSSS = 372.66m,
                EmployerMCR = 0.00m,
                EmployerEC = 0.00m,
                EmployerPagIbig = 32659.91m,
                PayrollCost = 154464.30m,
                PreviousYtdGross = 24143.02m,
                PreviousYtdWithholding = 2400.00m,
                PreviousYtdSSS = 1863.27m,
                PreviousYtdMCR = 300.00m,
                PreviousYtdPagIbig = 12421.79m,
                PreviousYtdBon13thNT = 0.00m,
                PreviousYtdBon13thTX = 0.00m,
                PaymentType = "BANK",
                BankAcctNo = "0000032170722",
                BankName = "SBC",
                DateEmployed = DateTime.SpecifyKind(new DateTime(2018, 11, 1), DateTimeKind.Utc),
                CostCenter = "5035",
                Currency = "PESO",
                ExchangeRate = 1.00m,
                TaxTable = "SEMI-MONTHLY",
                PaymentFreq = "SEMI-MONTHLY",
                MtdGross = 36299.79m,
                MtdBasic = 24843.59m,
                MtdSSSEmployee = 800.00m,
                MtdMCREmployee = 372.65m,
                MtdPagIbigEmployee = 100.00m,
                MtdSSSEmployer = 1600.00m,
                MtdMCREmployer = 372.65m,
                MtdECEmployer = 30.00m,
                MtdPagIbigEmployer = 100.00m,
                MtdWHTax = 5924.91m,
                MonthlyAllow = 0.00m,
                MtdNTX = 2000.00m,
                FromDate = DateTime.SpecifyKind(new DateTime(2020, 3, 16), DateTimeKind.Utc),
                ToDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                CreatedDate = DateTime.SpecifyKind(new DateTime(2025, 1, 16), DateTimeKind.Utc)
            },
            new PayReg
            {
                Id = 2,
                PayrollNo = "61",
                PayDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                PayCode = "BROADSPIRE-SEMI",
                EmployeeId = "67012",
                LastName = "PARCO",
                FirstName = "JANE REA",
                FileStatus = "EMPLOYEE",
                TaxStatus = "S",
                MonthlySalaryRate = 65565.26m,
                BasicSalary = 65565.26m,
                DailyRate = 3014.49m,
                SalaryRateType = "PER MONTH",
                AttDeduction = -56.52m,
                Overtime = 3608.92m,
                OtherTxIncome = 1000.00m,
                Adjustments = 0.00m,
                GrossIncome = 37335.03m,
                EmployeeSSS = 0.00m,
                EmployeeMCR = 408.26m,
                EmployeePagIbig = 0.00m,
                TaxableIncome = 6494.80m,
                WithholdingTax = 30840.23m,
                NetSalaryAfterTax = 2000.00m,
                OtherNtxIncome = 0.00m,
                LoanPayments = 0.00m,
                Deductions = 32431.97m,
                NetSalary = 0.00m,
                EmployerSSS = 408.26m,
                EmployerMCR = 0.00m,
                EmployerEC = 0.00m,
                EmployerPagIbig = 39743.29m,
                PayrollCost = 189458.51m,
                PreviousYtdGross = 33921.40m,
                PreviousYtdWithholding = 2400.00m,
                PreviousYtdSSS = 2291.74m,
                PreviousYtdMCR = 300.00m,
                PreviousYtdPagIbig = 16391.32m,
                PreviousYtdBon13thNT = 0.00m,
                PreviousYtdBon13thTX = 0.00m,
                PaymentType = "BANK",
                BankAcctNo = "0000032170977",
                BankName = "SBC",
                DateEmployed = DateTime.SpecifyKind(new DateTime(2018, 11, 1), DateTimeKind.Utc),
                CostCenter = "5037",
                Currency = "PESO",
                ExchangeRate = 1.00m,
                TaxTable = "SEMI-MONTHLY",
                PaymentFreq = "SEMI-MONTHLY",
                MtdGross = 40700.90m,
                MtdBasic = 32782.63m,
                MtdSSSEmployee = 800.00m,
                MtdMCREmployee = 491.74m,
                MtdPagIbigEmployee = 100.00m,
                MtdSSSEmployer = 1600.00m,
                MtdMCREmployer = 491.74m,
                MtdECEmployer = 30.00m,
                MtdPagIbigEmployer = 100.00m,
                MtdWHTax = 7209.52m,
                MonthlyAllow = 0.00m,
                MtdNTX = 2000.00m,
                FromDate = DateTime.SpecifyKind(new DateTime(2020, 3, 16), DateTimeKind.Utc),
                ToDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                CreatedDate = DateTime.SpecifyKind(new DateTime(2025, 1, 16), DateTimeKind.Utc)
            }
        );
    }

    private static void SeedOTRegData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OTReg>().HasData(
            new OTReg
            {
                Id = 1,
                PayrollNo = "61",
                PayDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                PayCode = "BROADSPIRE-SEMI",
                EmployeeId = "67008",
                LastName = "GARCIA",
                FirstName = "ANNELIE",
                FileStatus = "EMPLOYEE",
                OTCode = "NITE-DIFF",
                Date = DateTime.SpecifyKind(new DateTime(2020, 3, 24), DateTimeKind.Utc),
                CostCenter = "5035",
                OTRate = 0.15m,
                OTHours = 80.00m,
                OTMinutes = 0.00m,
                OTAmount = 3426.70m,
                OTNPHours = 0.00m,
                OTNPMinutes = 0.00m,
                OTNPAmount = 0.00m,
                OTNP2Hours = 0.00m,
                OTNP2Minutes = 0.00m,
                OTNP2Amount = 0.00m,
                OTAndNPAmount = 3426.70m,
                Remarks = "UPLOADED FROM EXCEL",
                SystemOTHours = 80.00m,
                SystemOTTime = "00080:00000",
                SystemNPHours = 0.00m,
                SystemNPTime = "00000:00000",
                FromDate = DateTime.SpecifyKind(new DateTime(2020, 3, 16), DateTimeKind.Utc),
                ToDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                JECostCenter = "5035",
                CreatedDate = DateTime.SpecifyKind(new DateTime(2025, 1, 6), DateTimeKind.Utc)
            },
            new OTReg
            {
                Id = 2,
                PayrollNo = "61",
                PayDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                PayCode = "BROADSPIRE-SEMI",
                EmployeeId = "67008",
                LastName = "GARCIA",
                FirstName = "ANNELIE",
                FileStatus = "EMPLOYEE",
                OTCode = "REG-OT",
                Date = DateTime.SpecifyKind(new DateTime(2020, 3, 24), DateTimeKind.Utc),
                CostCenter = "5035",
                OTRate = 1.25m,
                OTHours = 4.00m,
                OTMinutes = 0.00m,
                OTAmount = 1427.79m,
                OTNPHours = 0.00m,
                OTNPMinutes = 0.00m,
                OTNPAmount = 0.00m,
                OTNP2Hours = 0.00m,
                OTNP2Minutes = 0.00m,
                OTNP2Amount = 0.00m,
                OTAndNPAmount = 1427.79m,
                Remarks = "UPLOADED FROM EXCEL",
                SystemOTHours = 4.00m,
                SystemOTTime = "00004:00000",
                SystemNPHours = 0.00m,
                SystemNPTime = "00000:00000",
                FromDate = DateTime.SpecifyKind(new DateTime(2020, 3, 16), DateTimeKind.Utc),
                ToDate = DateTime.SpecifyKind(new DateTime(2020, 3, 31), DateTimeKind.Utc),
                JECostCenter = "5035",
                CreatedDate = DateTime.SpecifyKind(new DateTime(2025, 1, 6), DateTimeKind.Utc)
            }
        );
    }
}