using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollSystem.Domain.Entities;

[Table("OTREG")]
public class OTReg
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
    
    [Column("OT CODE")]
    [MaxLength(50)]
    public string? OTCode { get; set; }
    
    [Column("DATE")]
    public DateTime? Date { get; set; }
    
    [Column("COST CENTER")]
    [MaxLength(100)]
    public string? CostCenter { get; set; }
    
    [Column("OT RATE", TypeName = "decimal(18,2)")]
    public decimal? OTRate { get; set; }
    
    [Column("OT HOURS", TypeName = "decimal(18,2)")]
    public decimal? OTHours { get; set; }
    
    [Column("OT MINUTES", TypeName = "decimal(18,2)")]
    public decimal? OTMinutes { get; set; }
    
    [Column("OT AMOUNT", TypeName = "decimal(18,2)")]
    public decimal? OTAmount { get; set; }
    
    [Column("OT NP HOURS", TypeName = "decimal(18,2)")]
    public decimal? OTNPHours { get; set; }
    
    [Column("OT NP MINUTES", TypeName = "decimal(18,2)")]
    public decimal? OTNPMinutes { get; set; }
    
    [Column("OT NP AMOUNT", TypeName = "decimal(18,2)")]
    public decimal? OTNPAmount { get; set; }
    
    [Column("OT NP2 HOURS", TypeName = "decimal(18,2)")]
    public decimal? OTNP2Hours { get; set; }
    
    [Column("OT NP2 MINUTES", TypeName = "decimal(18,2)")]
    public decimal? OTNP2Minutes { get; set; }
    
    [Column("OT NP2 AMOUNT", TypeName = "decimal(18,2)")]
    public decimal? OTNP2Amount { get; set; }
    
    [Column("OT AND NP AMOUNT", TypeName = "decimal(18,2)")]
    public decimal? OTAndNPAmount { get; set; }
    
    [Column("RECUR START")]
    public DateTime? RecurStart { get; set; }
    
    [Column("RECUR END")]
    public DateTime? RecurEnd { get; set; }
    
    [Column("FREQ")]
    [MaxLength(50)]
    public string? Freq { get; set; }
    
    [Column("REMARKS")]
    [MaxLength(500)]
    public string? Remarks { get; set; }
    
    [Column("SYSTEM OT HOURS", TypeName = "decimal(18,2)")]
    public decimal? SystemOTHours { get; set; }
    
    [Column("SYSTEM OT TIME")]
    [MaxLength(50)]
    public string? SystemOTTime { get; set; }
    
    [Column("SYSTEM NP HOURS", TypeName = "decimal(18,2)")]
    public decimal? SystemNPHours { get; set; }
    
    [Column("SYSTEM NP TIME")]
    [MaxLength(50)]
    public string? SystemNPTime { get; set; }
    
    [Column("FROM")]
    public DateTime? FromDate { get; set; }
    
    [Column("TO")]
    public DateTime? ToDate { get; set; }
    
    [Column("JE COST CENTER")]
    [MaxLength(100)]
    public string? JECostCenter { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}