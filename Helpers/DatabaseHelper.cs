using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Бухгалтерия.Helpers
{
    public static class DatabaseHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["BuhgalteriyaDB"]?.ConnectionString
            ?? "Server=HAZE\\SQLEXPRESS;Database=BuhgalteriyaDB;Trusted_Connection=True;";

        public static bool TryLogin(string login, string password, out int userId, out string role)
        {
            userId = 0;
            role = null;

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(
                "SELECT id, role FROM users WHERE login = @login AND password = @password", connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = password;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    userId = reader.GetInt32(0);
                    role = reader.GetString(1);
                    return true;
                }
            }
        }

        public static bool IsLoginExists(string login)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(
                "SELECT COUNT(1) FROM users WHERE login = @login", connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                connection.Open();
                return (int)command.ExecuteScalar() > 0;
            }
        }

        public static bool RegisterUser(string login, string password)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(
                "INSERT INTO users (login, password, role) VALUES (@login, @password, N'user')", connection))
            {
                command.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                command.Parameters.Add("@password", SqlDbType.NVarChar, 255).Value = password;

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        public static void EnsureSchema()
        {
            const string sql = @"
IF COL_LENGTH('employees', 'salary') IS NULL
    ALTER TABLE employees ADD salary DECIMAL(18, 2) NOT NULL DEFAULT 50000.00;

IF COL_LENGTH('counterparties', 'debt_balance') IS NULL
    ALTER TABLE counterparties ADD debt_balance DECIMAL(18, 2) NOT NULL DEFAULT 0.00;

IF OBJECT_ID(N'advance_reports', N'U') IS NULL
BEGIN
    CREATE TABLE advance_reports
    (
        id            INT            IDENTITY(1, 1) NOT NULL,
        report_number NVARCHAR(30)   NOT NULL,
        employee_id   INT            NOT NULL,
        amount        DECIMAL(18, 2) NOT NULL,
        report_date   DATE           NOT NULL DEFAULT CAST(GETDATE() AS DATE),
        has_documents BIT            NOT NULL DEFAULT 0,
        description   NVARCHAR(500)  NULL,
        CONSTRAINT PK_advance_reports PRIMARY KEY (id),
        CONSTRAINT FK_advance_reports_employee
            FOREIGN KEY (employee_id) REFERENCES employees (id)
    );
END;

IF OBJECT_ID(N'services', N'U') IS NULL
BEGIN
    CREATE TABLE services
    (
        id          INT            IDENTITY(1, 1) NOT NULL,
        name        NVARCHAR(150)  NOT NULL,
        description NVARCHAR(500)  NULL,
        price       DECIMAL(18, 2) NOT NULL,
        is_active   BIT            NOT NULL DEFAULT 1,
        CONSTRAINT PK_services PRIMARY KEY (id),
        CONSTRAINT UQ_services_name UNIQUE (name)
    );
END;

IF OBJECT_ID(N'service_orders', N'U') IS NULL
BEGIN
    CREATE TABLE service_orders
    (
        id         INT           IDENTITY(1, 1) NOT NULL,
        user_id    INT           NOT NULL,
        service_id INT           NOT NULL,
        order_date DATETIME      NOT NULL DEFAULT GETDATE(),
        status     NVARCHAR(20)  NOT NULL DEFAULT N'new',
        comment    NVARCHAR(500) NULL,
        CONSTRAINT PK_service_orders PRIMARY KEY (id),
        CONSTRAINT FK_service_orders_user
            FOREIGN KEY (user_id) REFERENCES users (id),
        CONSTRAINT FK_service_orders_service
            FOREIGN KEY (service_id) REFERENCES services (id)
    );
END;

IF NOT EXISTS (SELECT 1 FROM services)
BEGIN
    INSERT INTO services (name, description, price)
    VALUES
        (N'Бухгалтерский аудит', N'Проверка первичной документации', 25000.00),
        (N'Консультация бухгалтера', N'Разбор учётной ситуации', 5000.00),
        (N'Подготовка отчётности', N'Формирование квартальной отчётности', 18000.00);
END;";

            ExecuteNonQuery(sql);
        }

        public static SalaryReportSummary GetSalaryReport(int year, int month)
        {
            const string sql = @"
SELECT
    e.full_name,
    e.position,
    e.salary
FROM employees e
ORDER BY e.full_name;";

            var summary = new SalaryReportSummary
            {
                Year = year,
                Month = month,
                Rows = new List<SalaryReportRow>()
            };

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        decimal salary = reader.GetDecimal(2);
                        decimal bonus = Math.Round(salary * 0.10m, 2, MidpointRounding.AwayFromZero);
                        decimal accrued = Math.Round(salary + bonus, 2, MidpointRounding.AwayFromZero);
                        decimal tax = Math.Round(accrued * 0.13m, 2, MidpointRounding.AwayFromZero);
                        decimal netPay = Math.Round(accrued - tax, 2, MidpointRounding.AwayFromZero);

                        summary.Rows.Add(new SalaryReportRow
                        {
                            FullName = reader.GetString(0),
                            Position = reader.GetString(1),
                            Salary = salary,
                            Bonus = bonus,
                            Accrued = accrued,
                            Tax = tax,
                            NetPay = netPay
                        });
                    }
                }
            }

            return summary;
        }

        public static DataTable ToSalaryDataTable(SalaryReportSummary report)
        {
            var table = new DataTable();
            table.Columns.Add("ФИО", typeof(string));
            table.Columns.Add("Должность", typeof(string));
            table.Columns.Add("Оклад", typeof(decimal));
            table.Columns.Add("Премия 10%", typeof(decimal));
            table.Columns.Add("Начислено", typeof(decimal));
            table.Columns.Add("НДФЛ 13%", typeof(decimal));
            table.Columns.Add("К выплате", typeof(decimal));

            if (report?.Rows == null)
                return table;

            foreach (var row in report.Rows)
            {
                table.Rows.Add(
                    row.FullName,
                    row.Position,
                    row.Salary,
                    row.Bonus,
                    row.Accrued,
                    row.Tax,
                    row.NetPay);
            }

            return table;
        }

        public static DataTable GetCounterpartiesWithDebt(decimal minDebt = 300000m)
        {
            const string sql = @"
SELECT
    c.id,
    c.name AS [Контрагент],
    c.inn AS [ИНН],
    c.type AS [Тип],
    c.debt_balance AS [Задолженность, руб.]
FROM counterparties c
WHERE c.debt_balance > @minDebt
ORDER BY c.debt_balance DESC;";

            return ExecuteQuery(sql, cmd =>
                cmd.Parameters.Add("@minDebt", SqlDbType.Decimal).Value = minDebt);
        }

        public static DataTable GetAccountTurnovers(int year, int quarter)
        {
            const string sql = @"
SELECT
    a.code AS [Код счёта],
    a.name AS [Наименование],
    ISNULL(SUM(CASE WHEN t.debit_account = a.id THEN t.amount END), 0) AS [Дебетовый оборот],
    ISNULL(SUM(CASE WHEN t.credit_account = a.id THEN t.amount END), 0) AS [Кредитовый оборот]
FROM accounts a
LEFT JOIN transactions t
    ON (t.debit_account = a.id OR t.credit_account = a.id)
    AND YEAR(t.transaction_date) = @year
    AND DATEPART(QUARTER, t.transaction_date) = @quarter
GROUP BY a.id, a.code, a.name
ORDER BY a.code;";

            return ExecuteQuery(sql, cmd =>
            {
                cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;
                cmd.Parameters.Add("@quarter", SqlDbType.Int).Value = quarter;
            });
        }

        public static DataTable GetAdvanceReportsWithoutDocuments()
        {
            const string sql = @"
SELECT
    ar.id,
    ar.report_number AS [Номер отчёта],
    e.full_name AS [Сотрудник],
    ar.amount AS [Сумма],
    ar.report_date AS [Дата],
    ar.description AS [Описание]
FROM advance_reports ar
INNER JOIN employees e ON e.id = ar.employee_id
WHERE ar.has_documents = 0
ORDER BY ar.report_date DESC;";

            return ExecuteQuery(sql);
        }

        public static DataTable GetEmployeesList()
        {
            const string sql = @"
SELECT id, full_name AS [ФИО]
FROM employees
ORDER BY full_name;";

            return ExecuteQuery(sql);
        }

        public static CounterpartyInfo GetCounterpartyById(int id)
        {
            const string sql = @"
SELECT id, name, inn, type, address, phone, debt_balance
FROM counterparties
WHERE id = @id;";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new CounterpartyInfo
                    {
                        Id = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        Inn = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        Type = reader.GetString(3),
                        Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        Phone = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        DebtBalance = reader.GetDecimal(6)
                    };
                }
            }
        }

        public static bool InsertCounterparty(CounterpartyInfo item)
        {
            const string sql = @"
INSERT INTO counterparties (name, inn, type, address, phone, debt_balance)
VALUES (@name, @inn, @type, @address, @phone, @debt);";

            return ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = item.Name;
                cmd.Parameters.Add("@inn", SqlDbType.NVarChar, 12).Value = ToDbValue(item.Inn);
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = item.Type;
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 255).Value = ToDbValue(item.Address);
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = ToDbValue(item.Phone);
                cmd.Parameters.Add("@debt", SqlDbType.Decimal).Value = item.DebtBalance;
            }) > 0;
        }

        public static bool UpdateCounterparty(CounterpartyInfo item)
        {
            const string sql = @"
UPDATE counterparties
SET name = @name, inn = @inn, type = @type, address = @address, phone = @phone, debt_balance = @debt
WHERE id = @id;";

            return ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = item.Id;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = item.Name;
                cmd.Parameters.Add("@inn", SqlDbType.NVarChar, 12).Value = ToDbValue(item.Inn);
                cmd.Parameters.Add("@type", SqlDbType.NVarChar, 20).Value = item.Type;
                cmd.Parameters.Add("@address", SqlDbType.NVarChar, 255).Value = ToDbValue(item.Address);
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 20).Value = ToDbValue(item.Phone);
                cmd.Parameters.Add("@debt", SqlDbType.Decimal).Value = item.DebtBalance;
            }) > 0;
        }

        public static bool DeleteCounterparty(int id)
        {
            const string sql = "DELETE FROM counterparties WHERE id = @id;";
            return ExecuteNonQuery(sql, cmd =>
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id) > 0;
        }

        public static AdvanceReportInfo GetAdvanceReportById(int id)
        {
            const string sql = @"
SELECT id, report_number, employee_id, amount, report_date, has_documents, description
FROM advance_reports
WHERE id = @id;";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new AdvanceReportInfo
                    {
                        Id = reader.GetInt32(0),
                        ReportNumber = reader.GetString(1),
                        EmployeeId = reader.GetInt32(2),
                        Amount = reader.GetDecimal(3),
                        ReportDate = reader.GetDateTime(4),
                        HasDocuments = reader.GetBoolean(5),
                        Description = reader.IsDBNull(6) ? string.Empty : reader.GetString(6)
                    };
                }
            }
        }

        public static bool InsertAdvanceReport(AdvanceReportInfo item)
        {
            const string sql = @"
INSERT INTO advance_reports (report_number, employee_id, amount, report_date, has_documents, description)
VALUES (@number, @employeeId, @amount, @date, @hasDocs, @description);";

            return ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.Add("@number", SqlDbType.NVarChar, 30).Value = item.ReportNumber;
                cmd.Parameters.Add("@employeeId", SqlDbType.Int).Value = item.EmployeeId;
                cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = item.Amount;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = item.ReportDate.Date;
                cmd.Parameters.Add("@hasDocs", SqlDbType.Bit).Value = item.HasDocuments;
                cmd.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value = ToDbValue(item.Description);
            }) > 0;
        }

        public static bool UpdateAdvanceReport(AdvanceReportInfo item)
        {
            const string sql = @"
UPDATE advance_reports
SET report_number = @number, employee_id = @employeeId, amount = @amount,
    report_date = @date, has_documents = @hasDocs, description = @description
WHERE id = @id;";

            return ExecuteNonQuery(sql, cmd =>
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = item.Id;
                cmd.Parameters.Add("@number", SqlDbType.NVarChar, 30).Value = item.ReportNumber;
                cmd.Parameters.Add("@employeeId", SqlDbType.Int).Value = item.EmployeeId;
                cmd.Parameters.Add("@amount", SqlDbType.Decimal).Value = item.Amount;
                cmd.Parameters.Add("@date", SqlDbType.Date).Value = item.ReportDate.Date;
                cmd.Parameters.Add("@hasDocs", SqlDbType.Bit).Value = item.HasDocuments;
                cmd.Parameters.Add("@description", SqlDbType.NVarChar, 500).Value = ToDbValue(item.Description);
            }) > 0;
        }

        public static bool DeleteAdvanceReport(int id)
        {
            const string sql = "DELETE FROM advance_reports WHERE id = @id;";
            return ExecuteNonQuery(sql, cmd =>
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id) > 0;
        }

        public static DataTable GetActiveServices()
        {
            const string sql = @"
SELECT id, name AS [Услуга], price AS [Цена], description AS [Описание]
FROM services
WHERE is_active = 1
ORDER BY name;";

            return ExecuteQuery(sql);
        }

        public static DataTable GetUserServiceOrders(int userId)
        {
            const string sql = @"
SELECT
    so.id AS [№ заказа],
    s.name AS [Услуга],
    s.price AS [Цена],
    so.order_date AS [Дата заказа],
    so.status AS [Статус],
    so.comment AS [Комментарий]
FROM service_orders so
INNER JOIN services s ON s.id = so.service_id
WHERE so.user_id = @userId
ORDER BY so.order_date DESC;";

            return ExecuteQuery(sql, cmd =>
                cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId);
        }

        public static ServiceOrderInfo CreateServiceOrder(int userId, int serviceId, string comment)
        {
            const string sql = @"
INSERT INTO service_orders (user_id, service_id, comment)
VALUES (@userId, @serviceId, @comment);
SELECT SCOPE_IDENTITY(), s.name, s.price
FROM services s
WHERE s.id = @serviceId;";

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@userId", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@serviceId", SqlDbType.Int).Value = serviceId;
                command.Parameters.Add("@comment", SqlDbType.NVarChar, 500).Value =
                    string.IsNullOrWhiteSpace(comment) ? (object)DBNull.Value : comment.Trim();

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new ServiceOrderInfo
                    {
                        OrderId = Convert.ToInt32(reader.GetDecimal(0)),
                        ServiceName = reader.GetString(1),
                        ServicePrice = reader.GetDecimal(2)
                    };
                }
            }
        }

        private static DataTable ExecuteQuery(string sql, Action<SqlCommand> configure = null)
        {
            var table = new DataTable();
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                configure?.Invoke(command);
                connection.Open();
                using (var adapter = new SqlDataAdapter(command))
                    adapter.Fill(table);
            }

            return table;
        }

        private static object ToDbValue(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim();
        }

        private static int ExecuteNonQuery(string sql, Action<SqlCommand> configure = null)
        {
            using (var connection = new SqlConnection(ConnectionString))
            using (var command = new SqlCommand(sql, connection))
            {
                configure?.Invoke(command);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
