using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace Бухгалтерия.Helpers
{
    public class ServiceOrderInfo
    {
        public int OrderId { get; set; }
        public string ServiceName { get; set; }
        public decimal ServicePrice { get; set; }
    }

    public class CounterpartyInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Inn { get; set; }
        public string Type { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public decimal DebtBalance { get; set; }
    }

    public class AdvanceReportInfo
    {
        public int Id { get; set; }
        public string ReportNumber { get; set; }
        public int EmployeeId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ReportDate { get; set; }
        public bool HasDocuments { get; set; }
        public string Description { get; set; }
    }

    public class SalaryReportRow
    {
        public string FullName { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Accrued { get; set; }
        public decimal Tax { get; set; }
        public decimal NetPay { get; set; }
    }

    public class SalaryReportSummary
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public IList<SalaryReportRow> Rows { get; set; }

        public decimal TotalAccrued => Rows?.Sum(r => r.Accrued) ?? 0m;
        public decimal TotalTax => Rows?.Sum(r => r.Tax) ?? 0m;
        public decimal TotalNetPay => Rows?.Sum(r => r.NetPay) ?? 0m;
    }
}
