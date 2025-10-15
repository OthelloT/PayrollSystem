using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PayrollSystem.Domain.Entities;

[Table("TimeAttendance")]
public class TimeAttendance
{
    [Key]
    public int Id { get; set; }
    
    [Column("PAYROLL #")]
    [MaxLength(50)]
    public required string PayrollNo { get; set; }
    
    [Column("EMP ID#")]
    [MaxLength(50)]
    public string? EmployeeId { get; set; }
    
    [Column("LAST NAME")]
    [MaxLength(100)]
    public string? LastName { get; set; }
    
    [Column("FIRST NAME")]
    [MaxLength(100)]
    public string? FirstName { get; set; }
    
    [Column("REG DAYS WRK", TypeName = "decimal(18,2)")]
    public decimal? RegDaysWrk { get; set; }
    
    [Column("TARDY HRS", TypeName = "decimal(18,2)")]
    public decimal? TardyHrs { get; set; }
    
    [Column("UNDERTIME HRS", TypeName = "decimal(18,2)")]
    public decimal? UndertimeHrs { get; set; }
    
    [Column("ABSENT DAYS", TypeName = "decimal(18,2)")]
    public decimal? AbsentDays { get; set; }
    
    [Column("LWOP DAYS", TypeName = "decimal(18,2)")]
    public decimal? LwopDays { get; set; }
    
    [Column("VL DAYS", TypeName = "decimal(18,2)")]
    public decimal? VLDays { get; set; }
    
    [Column("SL DAYS", TypeName = "decimal(18,2)")]
    public decimal? SLDays { get; set; }
    
    [Column("OTHER LV DAYS", TypeName = "decimal(18,2)")]
    public decimal? OtherLvDays { get; set; }
    
    [Column("NITE-DIFF 10%", TypeName = "decimal(18,2)")]
    public decimal? NiteDiff10 { get; set; }
    
    [Column("REGULAR-OT", TypeName = "decimal(18,2)")]
    public decimal? RegularOT { get; set; }
    
    [Column("REG-OT (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? RegOTNP10 { get; set; }
    
    [Column("LEGAL HOL OT", TypeName = "decimal(18,2)")]
    public decimal? LegalHolOT { get; set; }
    
    [Column("LEGAL HOL OT (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? LegalHolOTNP10 { get; set; }
    
    [Column("LEGAL HOL OT > 8HRS", TypeName = "decimal(18,2)")]
    public decimal? LegalHolOTOver8 { get; set; }
    
    [Column("LEGAL HOL OT >8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? LegalHolOTOver8NP10 { get; set; }
    
    [Column("LEGAL HOL RD", TypeName = "decimal(18,2)")]
    public decimal? LegalHolRD { get; set; }
    
    [Column("LEGAL HOL RD (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? LegalHolRDNP10 { get; set; }
    
    [Column("LEGAL HOL RD >8HRS", TypeName = "decimal(18,2)")]
    public decimal? LegalHolRDOver8 { get; set; }
    
    [Column("LEGAL HOL RD >8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? LegalHolRDOver8NP10 { get; set; }
    
    [Column("SPECL HOL OT", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolOT { get; set; }
    
    [Column("SPECL HOL OT (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolOTNP10 { get; set; }
    
    [Column("SPECL HOLIDAY OT >8", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolidayOTOver8 { get; set; }
    
    [Column("SPECL HOL OT >8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolOTOver8NP10 { get; set; }
    
    [Column("SPECIAL HOLIDAY RD", TypeName = "decimal(18,2)")]
    public decimal? SpecialHolidayRD { get; set; }
    
    [Column("SPECIAL HOL RD (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? SpecialHolRDNP10 { get; set; }
    
    [Column("SPECL HOLIDAY ON RD > 8HRS", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolidayOnRDOver8 { get; set; }
    
    [Column("SPECL HOL RD > 8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? SpeclHolRDOver8NP10 { get; set; }
    
    [Column("REST DAY OT", TypeName = "decimal(18,2)")]
    public decimal? RestDayOT { get; set; }
    
    [Column("REST DAY OT (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? RestDayOTNP10 { get; set; }
    
    [Column("REST DAY OT > 8HRS", TypeName = "decimal(18,2)")]
    public decimal? RestDayOTOver8 { get; set; }
    
    [Column("REST DAY OT > 8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? RestDayOTOver8NP10 { get; set; }
    
    [Column("DOUBLE HOLIDAY OT", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolidayOT { get; set; }
    
    [Column("DOUBLE HOLIDAY OT (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolidayOTNP10 { get; set; }
    
    [Column("DOUBLE HOLIDAY OT > 8HRS", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolidayOTOver8 { get; set; }
    
    [Column("DOUBLE HOLIDAY OT > 8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolidayOTOver8NP10 { get; set; }
    
    [Column("DOUBLE HOLIDAY RD", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolidayRD { get; set; }
    
    [Column("DOUBLE HOL RD (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolRDNP10 { get; set; }
    
    [Column("DOUBLE HOL ON RD > 8HRS", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolOnRDOver8 { get; set; }
    
    [Column("DOUBLE HOL RD > 8 (NP HRS 10%)", TypeName = "decimal(18,2)")]
    public decimal? DoubleHolRDOver8NP10 { get; set; }
    
    [Column("Remarks")]
    [MaxLength(500)]
    public string? Remarks { get; set; }
    
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}