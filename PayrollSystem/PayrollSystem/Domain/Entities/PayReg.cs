using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollSystem.Domain.Entities;

[Table("PAYREG")]
public class PayReg
{
    [Key]
    public int Id { get; set; }
    
    [Column("PAYROLL #")]
    [MaxLength(50)]
    public required string PayrollNo { get; set; }
    
    [Column("PAY DATE")]
    public DateTime? PayDate { get; set; }
    
    [Column("PAY CODE")]
    [MaxLength(20)]
    public string? PayCode { get; set; }
    
    [Column("EMPLOYEE ID#")]
    [MaxLength(50)]
    public string? EmployeeId { get; set; }
    
    [Column("LAST NAME")]
    [MaxLength(100)]
    public string? LastName { get; set; }
    
    [Column("FIRST NAME")]
    [MaxLength(100)]
    public string? FirstName { get; set; }
    
    [Column("FILE STATUS")]
    [MaxLength(50)]
    public string? FileStatus { get; set; }
    
    [Column("TAX STATUS")]
    [MaxLength(50)]
    public string? TaxStatus { get; set; }
    
    [Column("MONTHLY SALARY RATE", TypeName = "decimal(18,2)")]
    public decimal? MonthlySalaryRate { get; set; }
    
    [Column("BASIC SALARY", TypeName = "decimal(18,2)")]
    public decimal? BasicSalary { get; set; }
    
    [Column("DAILY RATE", TypeName = "decimal(18,2)")]
    public decimal? DailyRate { get; set; }
    
    [Column("SALARY RATE TYPE")]
    [MaxLength(50)]
    public string? SalaryRateType { get; set; }
    
    [Column("ATT DEDUCTION", TypeName = "decimal(18,2)")]
    public decimal? AttDeduction { get; set; }
    
    [Column("OVERTIME", TypeName = "decimal(18,2)")]
    public decimal? Overtime { get; set; }
    
    [Column("OTHER TX INCOME", TypeName = "decimal(18,2)")]
    public decimal? OtherTxIncome { get; set; }
    
    [Column("ADJUSTMENTS", TypeName = "decimal(18,2)")]
    public decimal? Adjustments { get; set; }
    
    [Column("GROSS INCOME", TypeName = "decimal(18,2)")]
    public decimal? GrossIncome { get; set; }
    
    [Column("EMPLOYEE SSS", TypeName = "decimal(18,2)")]
    public decimal? EmployeeSSS { get; set; }
    
    [Column("EMPLOYEE MCR", TypeName = "decimal(18,2)")]
    public decimal? EmployeeMCR { get; set; }
    
    [Column("EMPLOYEE PAG-IBIG", TypeName = "decimal(18,2)")]
    public decimal? EmployeePagIbig { get; set; }
    
    [Column("TAXABLE INCOME", TypeName = "decimal(18,2)")]
    public decimal? TaxableIncome { get; set; }
    
    [Column("WITHOLDING TAX", TypeName = "decimal(18,2)")]
    public decimal? WithholdingTax { get; set; }
    
    [Column("NET SALARY AFTER TAX", TypeName = "decimal(18,2)")]
    public decimal? NetSalaryAfterTax { get; set; }
    
    [Column("OTHER NTX INCOME", TypeName = "decimal(18,2)")]
    public decimal? OtherNtxIncome { get; set; }
    
    [Column("LOAN PAYMENTS", TypeName = "decimal(18,2)")]
    public decimal? LoanPayments { get; set; }
    
    [Column("DEDUCTIONS", TypeName = "decimal(18,2)")]
    public decimal? Deductions { get; set; }
    
    [Column("NET SALARY", TypeName = "decimal(18,2)")]
    public decimal? NetSalary { get; set; }
    
    [Column("EMPLOYER SSS", TypeName = "decimal(18,2)")]
    public decimal? EmployerSSS { get; set; }
    
    [Column("EMPLOYER MCR", TypeName = "decimal(18,2)")]
    public decimal? EmployerMCR { get; set; }
    
    [Column("EMPLOYER EC", TypeName = "decimal(18,2)")]
    public decimal? EmployerEC { get; set; }
    
    [Column("EMPLOYER PAG-IBIG", TypeName = "decimal(18,2)")]
    public decimal? EmployerPagIbig { get; set; }
    
    [Column("PAYROLL COST", TypeName = "decimal(18,2)")]
    public decimal? PayrollCost { get; set; }
    
    [Column("PREVIOUS YTD GROSS", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdGross { get; set; }
    
    [Column("PREVIOUS YTD WITHOLDING", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdWithholding { get; set; }
    
    [Column("PREVIOUS YTD SSS", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdSSS { get; set; }
    
    [Column("PREVIOUS YTD MCR", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdMCR { get; set; }
    
    [Column("PREVIOUS YTD PAG-IBIG", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdPagIbig { get; set; }
    
    [Column("PREVIOUS YTD BON/13TH NT", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdBon13thNT { get; set; }
    
    [Column("PREVIOUS YTD BON/13TH TX", TypeName = "decimal(18,2)")]
    public decimal? PreviousYtdBon13thTX { get; set; }
    
    [Column("PAYMENT TYPE")]
    [MaxLength(50)]
    public string? PaymentType { get; set; }
    
    [Column("BANK ACCT#")]
    [MaxLength(100)]
    public string? BankAcctNo { get; set; }
    
    [Column("BANK NAME")]
    [MaxLength(100)]
    public string? BankName { get; set; }
    
    [Column("COMMENT FIELD")]
    [MaxLength(500)]
    public string? CommentField { get; set; }
    
    [Column("ERROR FIELD")]
    [MaxLength(500)]
    public string? ErrorField { get; set; }
    
    [Column("DATE EMPLOYED")]
    public DateTime? DateEmployed { get; set; }
    
    [Column("DATE TERMINATED")]
    public DateTime? DateTerminated { get; set; }
    
    [Column("COST CENTER")]
    [MaxLength(100)]
    public string? CostCenter { get; set; }
    
    [Column("CURRENCY")]
    [MaxLength(10)]
    public string? Currency { get; set; }
    
    [Column("EXCHANGE RATE", TypeName = "decimal(18,6)")]
    public decimal? ExchangeRate { get; set; }
    
    [Column("TAX TABLE")]
    [MaxLength(50)]
    public string? TaxTable { get; set; }
    
    [Column("PAYMENT FREQ")]
    [MaxLength(50)]
    public string? PaymentFreq { get; set; }
    
    [Column("MTD GROSS", TypeName = "decimal(18,2)")]
    public decimal? MtdGross { get; set; }
    
    [Column("MTD BASIC", TypeName = "decimal(18,2)")]
    public decimal? MtdBasic { get; set; }
    
    [Column("MTD SSS EMPLOYEE", TypeName = "decimal(18,2)")]
    public decimal? MtdSSSEmployee { get; set; }
    
    [Column("MTD MCR EMPLOYEE", TypeName = "decimal(18,2)")]
    public decimal? MtdMCREmployee { get; set; }
    
    [Column("MTD PAG-IBIG EMPLOYEE", TypeName = "decimal(18,2)")]
    public decimal? MtdPagIbigEmployee { get; set; }
    
    [Column("MTD SSS EMPLOYER", TypeName = "decimal(18,2)")]
    public decimal? MtdSSSEmployer { get; set; }
    
    [Column("MTD MCR EMPLOYER", TypeName = "decimal(18,2)")]
    public decimal? MtdMCREmployer { get; set; }
    
    [Column("MTD EC EMPLOYER", TypeName = "decimal(18,2)")]
    public decimal? MtdECEmployer { get; set; }
    
    [Column("MTD PAG-IBIG EMPLOYER", TypeName = "decimal(18,2)")]
    public decimal? MtdPagIbigEmployer { get; set; }
    
    [Column("MTD WH TAX", TypeName = "decimal(18,2)")]
    public decimal? MtdWHTax { get; set; }
    
    [Column("MONTHLY ALLOW", TypeName = "decimal(18,2)")]
    public decimal? MonthlyAllow { get; set; }
    
    [Column("MTD NTX", TypeName = "decimal(18,2)")]
    public decimal? MtdNTX { get; set; }
    
    [Column("FROM")]
    public DateTime? FromDate { get; set; }
    
    [Column("TO")]
    public DateTime? ToDate { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}