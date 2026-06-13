/* ============================================================
   Дополнение схемы BuhgalteriyaDB (вариант 9)
   Запускать в SSMS на сервере HAZE\SQLEXPRESS
   ============================================================ */

USE BuhgalteriyaDB;
GO

-- Оклад сотрудников (задание 1)
IF COL_LENGTH('employees', 'salary') IS NULL
    ALTER TABLE employees ADD salary DECIMAL(18, 2) NOT NULL DEFAULT 50000.00;
GO

-- Задолженность контрагентов (задание 2)
IF COL_LENGTH('counterparties', 'debt_balance') IS NULL
    ALTER TABLE counterparties ADD debt_balance DECIMAL(18, 2) NOT NULL DEFAULT 0.00;
GO

-- Авансовые отчёты (задание 4)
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
GO

-- Каталог услуг (для обычного пользователя)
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
GO

-- Заказы услуг пользователями
IF OBJECT_ID(N'service_orders', N'U') IS NULL
BEGIN
    CREATE TABLE service_orders
    (
        id         INT           IDENTITY(1, 1) NOT NULL,
        user_id    INT           NOT NULL,
        service_id INT           NOT NULL,
        order_date DATETIME      NOT NULL DEFAULT GETDATE(),
        status     NVARCHAR(20)  NOT NULL DEFAULT N'new'
            CONSTRAINT CK_service_orders_status CHECK (status IN (N'new', N'processing', N'done', N'cancelled')),
        comment    NVARCHAR(500) NULL,
        CONSTRAINT PK_service_orders PRIMARY KEY (id),
        CONSTRAINT FK_service_orders_user
            FOREIGN KEY (user_id) REFERENCES users (id),
        CONSTRAINT FK_service_orders_service
            FOREIGN KEY (service_id) REFERENCES services (id)
    );
END;
GO

-- Тестовые данные
UPDATE employees SET salary = 85000.00 WHERE id = 1;
UPDATE employees SET salary = 62000.00 WHERE id = 2;

UPDATE counterparties SET debt_balance = 450000.00 WHERE id = 1;
UPDATE counterparties SET debt_balance = 120000.00 WHERE id = 2;
UPDATE counterparties SET debt_balance = 380000.00 WHERE id = 3;

IF NOT EXISTS (SELECT 1 FROM advance_reports)
BEGIN
    INSERT INTO advance_reports (report_number, employee_id, amount, report_date, has_documents, description)
    VALUES
        (N'АО-001', 1, 15000.00, '2026-05-10', 1, N'Командировочные расходы'),
        (N'АО-002', 2, 8500.00,  '2026-05-20', 0, N'Закупка канцтоваров без чеков'),
        (N'АО-003', 2, 22000.00, '2026-06-01', 0, N'Транспортные расходы');
END;

IF NOT EXISTS (SELECT 1 FROM services)
BEGIN
    INSERT INTO services (name, description, price)
    VALUES
        (N'Бухгалтерский аудит',     N'Проверка первичной документации', 25000.00),
        (N'Консультация бухгалтера', N'Разбор учётной ситуации',         5000.00),
        (N'Подготовка отчётности',   N'Формирование квартальной отчётности', 18000.00);
END;

-- Дополнительные проводки для оборотов за 2 квартал 2026
IF NOT EXISTS (SELECT 1 FROM transactions WHERE id = 2)
BEGIN
    INSERT INTO documents (doc_number, doc_date, doc_type, counterparty_id, amount, description, created_by)
    VALUES (N'ПП-002', '2026-04-15', N'payment', 2, 80000.00, N'Оплата поставщику', 1);

    INSERT INTO transactions (document_id, debit_account, credit_account, amount, transaction_date, comment)
    VALUES
        (2, 3, 2, 80000.00, '2026-04-15', N'Оплата поставщику'),
        (1, 2, 4, 50000.00, '2026-05-20', N'Поступление от покупателя');
END;
GO
