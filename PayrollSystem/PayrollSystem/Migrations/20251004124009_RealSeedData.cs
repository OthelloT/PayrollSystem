using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PayrollSystem.Migrations
{
    /// <inheritdoc />
    public partial class RealSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OTREG",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<string>(name: "PAYROLL #", type: "character varying(50)", maxLength: 50, nullable: false),
                    PAYDATE = table.Column<DateTime>(name: "PAY DATE", type: "timestamp with time zone", nullable: true),
                    PAYCODE = table.Column<string>(name: "PAY CODE", type: "character varying(20)", maxLength: 20, nullable: true),
                    EMPLOYEEID = table.Column<string>(name: "EMPLOYEE ID#", type: "character varying(50)", maxLength: 50, nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    FILESTATUS = table.Column<string>(name: "FILE STATUS", type: "character varying(50)", maxLength: 50, nullable: true),
                    OTCODE = table.Column<string>(name: "OT CODE", type: "character varying(50)", maxLength: 50, nullable: true),
                    DATE = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    COSTCENTER = table.Column<string>(name: "COST CENTER", type: "character varying(100)", maxLength: 100, nullable: true),
                    OTRATE = table.Column<decimal>(name: "OT RATE", type: "numeric(18,2)", nullable: true),
                    OTHOURS = table.Column<decimal>(name: "OT HOURS", type: "numeric(18,2)", nullable: true),
                    OTMINUTES = table.Column<decimal>(name: "OT MINUTES", type: "numeric(18,2)", nullable: true),
                    OTAMOUNT = table.Column<decimal>(name: "OT AMOUNT", type: "numeric(18,2)", nullable: true),
                    OTNPHOURS = table.Column<decimal>(name: "OT NP HOURS", type: "numeric(18,2)", nullable: true),
                    OTNPMINUTES = table.Column<decimal>(name: "OT NP MINUTES", type: "numeric(18,2)", nullable: true),
                    OTNPAMOUNT = table.Column<decimal>(name: "OT NP AMOUNT", type: "numeric(18,2)", nullable: true),
                    OTNP2HOURS = table.Column<decimal>(name: "OT NP2 HOURS", type: "numeric(18,2)", nullable: true),
                    OTNP2MINUTES = table.Column<decimal>(name: "OT NP2 MINUTES", type: "numeric(18,2)", nullable: true),
                    OTNP2AMOUNT = table.Column<decimal>(name: "OT NP2 AMOUNT", type: "numeric(18,2)", nullable: true),
                    OTANDNPAMOUNT = table.Column<decimal>(name: "OT AND NP AMOUNT", type: "numeric(18,2)", nullable: true),
                    RECURSTART = table.Column<DateTime>(name: "RECUR START", type: "timestamp with time zone", nullable: true),
                    RECUREND = table.Column<DateTime>(name: "RECUR END", type: "timestamp with time zone", nullable: true),
                    FREQ = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    REMARKS = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    SYSTEMOTHOURS = table.Column<decimal>(name: "SYSTEM OT HOURS", type: "numeric(18,2)", nullable: true),
                    SYSTEMOTTIME = table.Column<string>(name: "SYSTEM OT TIME", type: "character varying(50)", maxLength: 50, nullable: true),
                    SYSTEMNPHOURS = table.Column<decimal>(name: "SYSTEM NP HOURS", type: "numeric(18,2)", nullable: true),
                    SYSTEMNPTIME = table.Column<string>(name: "SYSTEM NP TIME", type: "character varying(50)", maxLength: 50, nullable: true),
                    FROM = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    JECOSTCENTER = table.Column<string>(name: "JE COST CENTER", type: "character varying(100)", maxLength: 100, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OTREG", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PAYREG",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<string>(name: "PAYROLL #", type: "character varying(50)", maxLength: 50, nullable: false),
                    PAYDATE = table.Column<DateTime>(name: "PAY DATE", type: "timestamp with time zone", nullable: true),
                    PAYCODE = table.Column<string>(name: "PAY CODE", type: "character varying(20)", maxLength: 20, nullable: true),
                    EMPLOYEEID = table.Column<string>(name: "EMPLOYEE ID#", type: "character varying(50)", maxLength: 50, nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    FILESTATUS = table.Column<string>(name: "FILE STATUS", type: "character varying(50)", maxLength: 50, nullable: true),
                    TAXSTATUS = table.Column<string>(name: "TAX STATUS", type: "character varying(50)", maxLength: 50, nullable: true),
                    MONTHLYSALARYRATE = table.Column<decimal>(name: "MONTHLY SALARY RATE", type: "numeric(18,2)", nullable: true),
                    BASICSALARY = table.Column<decimal>(name: "BASIC SALARY", type: "numeric(18,2)", nullable: true),
                    DAILYRATE = table.Column<decimal>(name: "DAILY RATE", type: "numeric(18,2)", nullable: true),
                    SALARYRATETYPE = table.Column<string>(name: "SALARY RATE TYPE", type: "character varying(50)", maxLength: 50, nullable: true),
                    ATTDEDUCTION = table.Column<decimal>(name: "ATT DEDUCTION", type: "numeric(18,2)", nullable: true),
                    OVERTIME = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    OTHERTXINCOME = table.Column<decimal>(name: "OTHER TX INCOME", type: "numeric(18,2)", nullable: true),
                    ADJUSTMENTS = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    GROSSINCOME = table.Column<decimal>(name: "GROSS INCOME", type: "numeric(18,2)", nullable: true),
                    EMPLOYEESSS = table.Column<decimal>(name: "EMPLOYEE SSS", type: "numeric(18,2)", nullable: true),
                    EMPLOYEEMCR = table.Column<decimal>(name: "EMPLOYEE MCR", type: "numeric(18,2)", nullable: true),
                    EMPLOYEEPAGIBIG = table.Column<decimal>(name: "EMPLOYEE PAG-IBIG", type: "numeric(18,2)", nullable: true),
                    TAXABLEINCOME = table.Column<decimal>(name: "TAXABLE INCOME", type: "numeric(18,2)", nullable: true),
                    WITHOLDINGTAX = table.Column<decimal>(name: "WITHOLDING TAX", type: "numeric(18,2)", nullable: true),
                    NETSALARYAFTERTAX = table.Column<decimal>(name: "NET SALARY AFTER TAX", type: "numeric(18,2)", nullable: true),
                    OTHERNTXINCOME = table.Column<decimal>(name: "OTHER NTX INCOME", type: "numeric(18,2)", nullable: true),
                    LOANPAYMENTS = table.Column<decimal>(name: "LOAN PAYMENTS", type: "numeric(18,2)", nullable: true),
                    DEDUCTIONS = table.Column<decimal>(type: "numeric(18,2)", nullable: true),
                    NETSALARY = table.Column<decimal>(name: "NET SALARY", type: "numeric(18,2)", nullable: true),
                    EMPLOYERSSS = table.Column<decimal>(name: "EMPLOYER SSS", type: "numeric(18,2)", nullable: true),
                    EMPLOYERMCR = table.Column<decimal>(name: "EMPLOYER MCR", type: "numeric(18,2)", nullable: true),
                    EMPLOYEREC = table.Column<decimal>(name: "EMPLOYER EC", type: "numeric(18,2)", nullable: true),
                    EMPLOYERPAGIBIG = table.Column<decimal>(name: "EMPLOYER PAG-IBIG", type: "numeric(18,2)", nullable: true),
                    PAYROLLCOST = table.Column<decimal>(name: "PAYROLL COST", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDGROSS = table.Column<decimal>(name: "PREVIOUS YTD GROSS", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDWITHOLDING = table.Column<decimal>(name: "PREVIOUS YTD WITHOLDING", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDSSS = table.Column<decimal>(name: "PREVIOUS YTD SSS", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDMCR = table.Column<decimal>(name: "PREVIOUS YTD MCR", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDPAGIBIG = table.Column<decimal>(name: "PREVIOUS YTD PAG-IBIG", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDBON13THNT = table.Column<decimal>(name: "PREVIOUS YTD BON/13TH NT", type: "numeric(18,2)", nullable: true),
                    PREVIOUSYTDBON13THTX = table.Column<decimal>(name: "PREVIOUS YTD BON/13TH TX", type: "numeric(18,2)", nullable: true),
                    PAYMENTTYPE = table.Column<string>(name: "PAYMENT TYPE", type: "character varying(50)", maxLength: 50, nullable: true),
                    BANKACCT = table.Column<string>(name: "BANK ACCT#", type: "character varying(100)", maxLength: 100, nullable: true),
                    BANKNAME = table.Column<string>(name: "BANK NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    COMMENTFIELD = table.Column<string>(name: "COMMENT FIELD", type: "character varying(500)", maxLength: 500, nullable: true),
                    ERRORFIELD = table.Column<string>(name: "ERROR FIELD", type: "character varying(500)", maxLength: 500, nullable: true),
                    DATEEMPLOYED = table.Column<DateTime>(name: "DATE EMPLOYED", type: "timestamp with time zone", nullable: true),
                    DATETERMINATED = table.Column<DateTime>(name: "DATE TERMINATED", type: "timestamp with time zone", nullable: true),
                    COSTCENTER = table.Column<string>(name: "COST CENTER", type: "character varying(100)", maxLength: 100, nullable: true),
                    CURRENCY = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    EXCHANGERATE = table.Column<decimal>(name: "EXCHANGE RATE", type: "numeric(18,6)", nullable: true),
                    TAXTABLE = table.Column<string>(name: "TAX TABLE", type: "character varying(50)", maxLength: 50, nullable: true),
                    PAYMENTFREQ = table.Column<string>(name: "PAYMENT FREQ", type: "character varying(50)", maxLength: 50, nullable: true),
                    MTDGROSS = table.Column<decimal>(name: "MTD GROSS", type: "numeric(18,2)", nullable: true),
                    MTDBASIC = table.Column<decimal>(name: "MTD BASIC", type: "numeric(18,2)", nullable: true),
                    MTDSSSEMPLOYEE = table.Column<decimal>(name: "MTD SSS EMPLOYEE", type: "numeric(18,2)", nullable: true),
                    MTDMCREMPLOYEE = table.Column<decimal>(name: "MTD MCR EMPLOYEE", type: "numeric(18,2)", nullable: true),
                    MTDPAGIBIGEMPLOYEE = table.Column<decimal>(name: "MTD PAG-IBIG EMPLOYEE", type: "numeric(18,2)", nullable: true),
                    MTDSSSEMPLOYER = table.Column<decimal>(name: "MTD SSS EMPLOYER", type: "numeric(18,2)", nullable: true),
                    MTDMCREMPLOYER = table.Column<decimal>(name: "MTD MCR EMPLOYER", type: "numeric(18,2)", nullable: true),
                    MTDECEMPLOYER = table.Column<decimal>(name: "MTD EC EMPLOYER", type: "numeric(18,2)", nullable: true),
                    MTDPAGIBIGEMPLOYER = table.Column<decimal>(name: "MTD PAG-IBIG EMPLOYER", type: "numeric(18,2)", nullable: true),
                    MTDWHTAX = table.Column<decimal>(name: "MTD WH TAX", type: "numeric(18,2)", nullable: true),
                    MONTHLYALLOW = table.Column<decimal>(name: "MONTHLY ALLOW", type: "numeric(18,2)", nullable: true),
                    MTDNTX = table.Column<decimal>(name: "MTD NTX", type: "numeric(18,2)", nullable: true),
                    FROM = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    TO = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PAYREG", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TimeAttendance",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PAYROLL = table.Column<string>(name: "PAYROLL #", type: "character varying(50)", maxLength: 50, nullable: false),
                    EMPID = table.Column<string>(name: "EMP ID#", type: "character varying(50)", maxLength: 50, nullable: true),
                    LASTNAME = table.Column<string>(name: "LAST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    FIRSTNAME = table.Column<string>(name: "FIRST NAME", type: "character varying(100)", maxLength: 100, nullable: true),
                    REGDAYSWRK = table.Column<decimal>(name: "REG DAYS WRK", type: "numeric(18,2)", nullable: true),
                    TARDYHRS = table.Column<decimal>(name: "TARDY HRS", type: "numeric(18,2)", nullable: true),
                    UNDERTIMEHRS = table.Column<decimal>(name: "UNDERTIME HRS", type: "numeric(18,2)", nullable: true),
                    ABSENTDAYS = table.Column<decimal>(name: "ABSENT DAYS", type: "numeric(18,2)", nullable: true),
                    LWOPDAYS = table.Column<decimal>(name: "LWOP DAYS", type: "numeric(18,2)", nullable: true),
                    VLDAYS = table.Column<decimal>(name: "VL DAYS", type: "numeric(18,2)", nullable: true),
                    SLDAYS = table.Column<decimal>(name: "SL DAYS", type: "numeric(18,2)", nullable: true),
                    OTHERLVDAYS = table.Column<decimal>(name: "OTHER LV DAYS", type: "numeric(18,2)", nullable: true),
                    NITEDIFF10 = table.Column<decimal>(name: "NITE-DIFF 10%", type: "numeric(18,2)", nullable: true),
                    REGULAROT = table.Column<decimal>(name: "REGULAR-OT", type: "numeric(18,2)", nullable: true),
                    REGOTNPHRS10 = table.Column<decimal>(name: "REG-OT (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    LEGALHOLOT = table.Column<decimal>(name: "LEGAL HOL OT", type: "numeric(18,2)", nullable: true),
                    LEGALHOLOTNPHRS10 = table.Column<decimal>(name: "LEGAL HOL OT (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    LEGALHOLOT8HRS = table.Column<decimal>(name: "LEGAL HOL OT > 8HRS", type: "numeric(18,2)", nullable: true),
                    LEGALHOLOT8NPHRS10 = table.Column<decimal>(name: "LEGAL HOL OT >8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    LEGALHOLRD = table.Column<decimal>(name: "LEGAL HOL RD", type: "numeric(18,2)", nullable: true),
                    LEGALHOLRDNPHRS10 = table.Column<decimal>(name: "LEGAL HOL RD (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    LEGALHOLRD8HRS = table.Column<decimal>(name: "LEGAL HOL RD >8HRS", type: "numeric(18,2)", nullable: true),
                    LEGALHOLRD8NPHRS10 = table.Column<decimal>(name: "LEGAL HOL RD >8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    SPECLHOLOT = table.Column<decimal>(name: "SPECL HOL OT", type: "numeric(18,2)", nullable: true),
                    SPECLHOLOTNPHRS10 = table.Column<decimal>(name: "SPECL HOL OT (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    SPECLHOLIDAYOT8 = table.Column<decimal>(name: "SPECL HOLIDAY OT >8", type: "numeric(18,2)", nullable: true),
                    SPECLHOLOT8NPHRS10 = table.Column<decimal>(name: "SPECL HOL OT >8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    SPECIALHOLIDAYRD = table.Column<decimal>(name: "SPECIAL HOLIDAY RD", type: "numeric(18,2)", nullable: true),
                    SPECIALHOLRDNPHRS10 = table.Column<decimal>(name: "SPECIAL HOL RD (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    SPECLHOLIDAYONRD8HRS = table.Column<decimal>(name: "SPECL HOLIDAY ON RD > 8HRS", type: "numeric(18,2)", nullable: true),
                    SPECLHOLRD8NPHRS10 = table.Column<decimal>(name: "SPECL HOL RD > 8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    RESTDAYOT = table.Column<decimal>(name: "REST DAY OT", type: "numeric(18,2)", nullable: true),
                    RESTDAYOTNPHRS10 = table.Column<decimal>(name: "REST DAY OT (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    RESTDAYOT8HRS = table.Column<decimal>(name: "REST DAY OT > 8HRS", type: "numeric(18,2)", nullable: true),
                    RESTDAYOT8NPHRS10 = table.Column<decimal>(name: "REST DAY OT > 8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLIDAYOT = table.Column<decimal>(name: "DOUBLE HOLIDAY OT", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLIDAYOTNPHRS10 = table.Column<decimal>(name: "DOUBLE HOLIDAY OT (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLIDAYOT8HRS = table.Column<decimal>(name: "DOUBLE HOLIDAY OT > 8HRS", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLIDAYOT8NPHRS10 = table.Column<decimal>(name: "DOUBLE HOLIDAY OT > 8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLIDAYRD = table.Column<decimal>(name: "DOUBLE HOLIDAY RD", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLRDNPHRS10 = table.Column<decimal>(name: "DOUBLE HOL RD (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLONRD8HRS = table.Column<decimal>(name: "DOUBLE HOL ON RD > 8HRS", type: "numeric(18,2)", nullable: true),
                    DOUBLEHOLRD8NPHRS10 = table.Column<decimal>(name: "DOUBLE HOL RD > 8 (NP HRS 10%)", type: "numeric(18,2)", nullable: true),
                    Remarks = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimeAttendance", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "OTREG",
                columns: new[] { "Id", "COST CENTER", "CreatedDate", "DATE", "EMPLOYEE ID#", "FILE STATUS", "FIRST NAME", "FREQ", "FROM", "JE COST CENTER", "LAST NAME", "OT AMOUNT", "OT AND NP AMOUNT", "OT CODE", "OT HOURS", "OT MINUTES", "OT NP2 AMOUNT", "OT NP2 HOURS", "OT NP2 MINUTES", "OT NP AMOUNT", "OT NP HOURS", "OT NP MINUTES", "OT RATE", "PAY CODE", "PAY DATE", "PAYROLL #", "RECUR END", "RECUR START", "REMARKS", "SYSTEM NP HOURS", "SYSTEM NP TIME", "SYSTEM OT HOURS", "SYSTEM OT TIME", "TO" },
                values: new object[,]
                {
                    { 1, "5035", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2020, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), "67008", "EMPLOYEE", "ANNELIE", null, new DateTime(2020, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), "5035", "GARCIA", 3426.70m, 3426.70m, "NITE-DIFF", 80.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.15m, "BROADSPIRE-SEMI", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), "61", null, null, "UPLOADED FROM EXCEL", 0.00m, "00000:00000", 80.00m, "00080:00000", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "5035", new DateTime(2025, 1, 6, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2020, 3, 24, 0, 0, 0, 0, DateTimeKind.Utc), "67008", "EMPLOYEE", "ANNELIE", null, new DateTime(2020, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), "5035", "GARCIA", 1427.79m, 1427.79m, "REG-OT", 4.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 0.00m, 1.25m, "BROADSPIRE-SEMI", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), "61", null, null, "UPLOADED FROM EXCEL", 0.00m, "00000:00000", 4.00m, "00004:00000", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "PAYREG",
                columns: new[] { "Id", "ADJUSTMENTS", "ATT DEDUCTION", "BANK ACCT#", "BANK NAME", "BASIC SALARY", "COMMENT FIELD", "COST CENTER", "CreatedDate", "CURRENCY", "DAILY RATE", "DATE EMPLOYED", "DATE TERMINATED", "DEDUCTIONS", "EMPLOYEE ID#", "EMPLOYEE MCR", "EMPLOYEE PAG-IBIG", "EMPLOYEE SSS", "EMPLOYER EC", "EMPLOYER MCR", "EMPLOYER PAG-IBIG", "EMPLOYER SSS", "ERROR FIELD", "EXCHANGE RATE", "FILE STATUS", "FIRST NAME", "FROM", "GROSS INCOME", "LAST NAME", "LOAN PAYMENTS", "MONTHLY ALLOW", "MONTHLY SALARY RATE", "MTD BASIC", "MTD EC EMPLOYER", "MTD GROSS", "MTD MCR EMPLOYEE", "MTD MCR EMPLOYER", "MTD NTX", "MTD PAG-IBIG EMPLOYEE", "MTD PAG-IBIG EMPLOYER", "MTD SSS EMPLOYEE", "MTD SSS EMPLOYER", "MTD WH TAX", "NET SALARY", "NET SALARY AFTER TAX", "OTHER NTX INCOME", "OTHER TX INCOME", "OVERTIME", "PAY CODE", "PAY DATE", "PAYMENT FREQ", "PAYMENT TYPE", "PAYROLL COST", "PAYROLL #", "PREVIOUS YTD BON/13TH NT", "PREVIOUS YTD BON/13TH TX", "PREVIOUS YTD GROSS", "PREVIOUS YTD MCR", "PREVIOUS YTD PAG-IBIG", "PREVIOUS YTD SSS", "PREVIOUS YTD WITHOLDING", "SALARY RATE TYPE", "TAX STATUS", "TAX TABLE", "TAXABLE INCOME", "TO", "WITHOLDING TAX" },
                values: new object[,]
                {
                    { 1, 0.00m, 0.00m, "0000032170722", "SBC", 49687.17m, null, "5035", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "PESO", 2284.47m, new DateTime(2018, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 25040.62m, "67008", 372.66m, 0.00m, 0.00m, 0.00m, 0.00m, 32659.91m, 372.66m, null, 1.00m, "EMPLOYEE", "ANNELIE", new DateTime(2020, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), 30287.25m, "GARCIA", 0.00m, 0.00m, 49687.17m, 24843.59m, 30.00m, 36299.79m, 372.65m, 372.65m, 2000.00m, 100.00m, 100.00m, 800.00m, 1600.00m, 5924.91m, 0.00m, 2000.00m, 2312.07m, 375.00m, 5068.66m, "BROADSPIRE-SEMI", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), "SEMI-MONTHLY", "BANK", 154464.30m, "61", 0.00m, 0.00m, 24143.02m, 300.00m, 12421.79m, 1863.27m, 2400.00m, "PER MONTH", "S", "SEMI-MONTHLY", 4561.90m, new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), 25725.35m },
                    { 2, 0.00m, -56.52m, "0000032170977", "SBC", 65565.26m, null, "5037", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Utc), "PESO", 3014.49m, new DateTime(2018, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 32431.97m, "67012", 408.26m, 0.00m, 0.00m, 0.00m, 0.00m, 39743.29m, 408.26m, null, 1.00m, "EMPLOYEE", "JANE REA", new DateTime(2020, 3, 16, 0, 0, 0, 0, DateTimeKind.Utc), 37335.03m, "PARCO", 0.00m, 0.00m, 65565.26m, 32782.63m, 30.00m, 40700.90m, 491.74m, 491.74m, 2000.00m, 100.00m, 100.00m, 800.00m, 1600.00m, 7209.52m, 0.00m, 2000.00m, 0.00m, 1000.00m, 3608.92m, "BROADSPIRE-SEMI", new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), "SEMI-MONTHLY", "BANK", 189458.51m, "61", 0.00m, 0.00m, 33921.40m, 300.00m, 16391.32m, 2291.74m, 2400.00m, "PER MONTH", "S", "SEMI-MONTHLY", 6494.80m, new DateTime(2020, 3, 31, 0, 0, 0, 0, DateTimeKind.Utc), 30840.23m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OTReg_PayrollNo",
                table: "OTREG",
                column: "PAYROLL #");

            migrationBuilder.CreateIndex(
                name: "IX_PayReg_PayrollNo",
                table: "PAYREG",
                column: "PAYROLL #");

            migrationBuilder.CreateIndex(
                name: "IX_TimeAttendance_PayrollNo",
                table: "TimeAttendance",
                column: "PAYROLL #");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OTREG");

            migrationBuilder.DropTable(
                name: "PAYREG");

            migrationBuilder.DropTable(
                name: "TimeAttendance");
        }
    }
}
