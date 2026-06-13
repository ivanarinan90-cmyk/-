/* ============================================================
   База данных: BuhgalteriyaDB
   SQL Server Management Studio 21
   Проект: Бухгалтерия
   Таблицы: 10 (users + 9 учётных)
   ============================================================ */

-- Создание базы данных
IF DB_ID(N'BuhgalteriyaDB') IS NOT NULL
BEGIN
    ALTER DATABASE BuhgalteriyaDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BuhgalteriyaDB;
END;
GO

CREATE DATABASE BuhgalteriyaDB
    COLLATE Cyrillic_General_CI_AS;
GO

USE BuhgalteriyaDB;
GO

/* ============================================================
   1. users — авторизация и регистрация
   ============================================================ */
CREATE TABLE users
(
    id       INT           IDENTITY(1, 1) NOT NULL,
    login    NVARCHAR(50)  NOT NULL,
    password NVARCHAR(255) NOT NULL,
    role     NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_users_role CHECK (role IN (N'admin', N'user', N'accountant')),
    CONSTRAINT PK_users PRIMARY KEY (id),
    CONSTRAINT UQ_users_login UNIQUE (login)
);
GO

/* ============================================================
   2. departments — подразделения организации
   ============================================================ */
CREATE TABLE departments
(
    id          INT           IDENTITY(1, 1) NOT NULL,
    name        NVARCHAR(100) NOT NULL,
    description NVARCHAR(255) NULL,
    CONSTRAINT PK_departments PRIMARY KEY (id),
    CONSTRAINT UQ_departments_name UNIQUE (name)
);
GO

/* ============================================================
   3. employees — сотрудники
   ============================================================ */
CREATE TABLE employees
(
    id            INT           IDENTITY(1, 1) NOT NULL,
    full_name     NVARCHAR(150) NOT NULL,
    position      NVARCHAR(100) NOT NULL,
    department_id INT           NOT NULL,
    phone         NVARCHAR(20)  NULL,
    email         NVARCHAR(100) NULL,
    hire_date     DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    salary        DECIMAL(18, 2) NOT NULL DEFAULT 50000.00,
    CONSTRAINT PK_employees PRIMARY KEY (id),
    CONSTRAINT FK_employees_department
        FOREIGN KEY (department_id) REFERENCES departments (id)
);
GO

/* ============================================================
   4. counterparties — контрагенты (клиенты и поставщики)
   ============================================================ */
CREATE TABLE counterparties
(
    id         INT           IDENTITY(1, 1) NOT NULL,
    name       NVARCHAR(200) NOT NULL,
    inn        NVARCHAR(12)  NULL,
    type       NVARCHAR(20)  NOT NULL
        CONSTRAINT CK_counterparties_type CHECK (type IN (N'client', N'supplier', N'both')),
    address    NVARCHAR(255) NULL,
    phone      NVARCHAR(20)  NULL,
    email         NVARCHAR(100) NULL,
    debt_balance  DECIMAL(18, 2) NOT NULL DEFAULT 0.00,
    CONSTRAINT PK_counterparties PRIMARY KEY (id)
);
GO

/* ============================================================
   5. accounts — план счетов
   ============================================================ */
CREATE TABLE accounts
(
    id          INT           IDENTITY(1, 1) NOT NULL,
    code        NVARCHAR(10)  NOT NULL,
    name        NVARCHAR(150) NOT NULL,
    account_type NVARCHAR(20) NOT NULL
        CONSTRAINT CK_accounts_type CHECK (account_type IN (N'active', N'passive', N'active_passive')),
    is_active   BIT           NOT NULL DEFAULT 1,
    CONSTRAINT PK_accounts PRIMARY KEY (id),
    CONSTRAINT UQ_accounts_code UNIQUE (code)
);
GO

/* ============================================================
   6. documents — первичные документы
   ============================================================ */
CREATE TABLE documents
(
    id               INT            IDENTITY(1, 1) NOT NULL,
    doc_number       NVARCHAR(30)   NOT NULL,
    doc_date         DATE           NOT NULL,
    doc_type         NVARCHAR(30)   NOT NULL
        CONSTRAINT CK_documents_type CHECK (doc_type IN (N'invoice', N'payment', N'act', N'order')),
    counterparty_id  INT            NOT NULL,
    amount           DECIMAL(18, 2) NOT NULL,
    description      NVARCHAR(500)  NULL,
    created_by       INT            NOT NULL,
    created_at       DATETIME       NOT NULL DEFAULT GETDATE(),
    CONSTRAINT PK_documents PRIMARY KEY (id),
    CONSTRAINT FK_documents_counterparty
        FOREIGN KEY (counterparty_id) REFERENCES counterparties (id),
    CONSTRAINT FK_documents_user
        FOREIGN KEY (created_by) REFERENCES users (id)
);
GO

/* ============================================================
   7. transactions — бухгалтерские проводки
   ============================================================ */
CREATE TABLE transactions
(
    id              INT            IDENTITY(1, 1) NOT NULL,
    document_id     INT            NOT NULL,
    debit_account   INT            NOT NULL,
    credit_account  INT            NOT NULL,
    amount          DECIMAL(18, 2) NOT NULL,
    transaction_date DATE          NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    comment         NVARCHAR(255)  NULL,
    CONSTRAINT PK_transactions PRIMARY KEY (id),
    CONSTRAINT FK_transactions_document
        FOREIGN KEY (document_id) REFERENCES documents (id),
    CONSTRAINT FK_transactions_debit
        FOREIGN KEY (debit_account) REFERENCES accounts (id),
    CONSTRAINT FK_transactions_credit
        FOREIGN KEY (credit_account) REFERENCES accounts (id)
);
GO

/* ============================================================
   8. advance_reports — авансовые отчёты
   ============================================================ */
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
GO

/* ============================================================
   9. services — каталог услуг
   ============================================================ */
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
GO

/* ============================================================
   10. service_orders — заказы услуг пользователями
   ============================================================ */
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
GO

/* ============================================================
   Начальные данные
   ============================================================ */

-- Пользователи (admin + обычный user)
-- В реальном проекте пароли нужно хранить в хэшированном виде!
INSERT INTO users (login, password, role)
VALUES
    (N'admin',  N'admin123',  N'admin'),
    (N'user',   N'user123',   N'user'),
    (N'buhgalter', N'buh123', N'accountant');
GO

-- Подразделения
INSERT INTO departments (name, description)
VALUES
    (N'Бухгалтерия',     N'Финансовый учёт и отчётность'),
    (N'Отдел продаж',    N'Работа с клиентами'),
    (N'Склад',           N'Учёт товарно-материальных ценностей');
GO

-- Сотрудники
INSERT INTO employees (full_name, position, department_id, phone, email, salary)
VALUES
    (N'Иванова Мария Петровна',  N'Главный бухгалтер', 1, N'+7-900-111-22-33', N'ivanova@company.ru', 85000.00),
    (N'Петров Сергей Алексеевич', N'Менеджер по продажам', 2, N'+7-900-222-33-44', N'petrov@company.ru', 62000.00);
GO

-- Контрагенты
INSERT INTO counterparties (name, inn, type, address, phone, debt_balance)
VALUES
    (N'ООО «Ромашка»',       N'7701234567', N'client',   N'г. Москва, ул. Ленина, 1',  N'+7-495-111-11-11', 450000.00),
    (N'ИП Сидоров А.В.',     N'770987654321', N'supplier', N'г. Москва, ул. Мира, 15', N'+7-495-222-22-22', 120000.00),
    (N'АО «ТехноСнаб»',      N'7705551234', N'both',     N'г. Москва, пр. Мира, 100',  N'+7-495-333-33-33', 380000.00);
GO

-- План счетов (основные счета)
INSERT INTO accounts (code, name, account_type)
VALUES
    (N'50',  N'Касса',                    N'active'),
    (N'51',  N'Расчётные счета',          N'active'),
    (N'60',  N'Расчёты с поставщиками',   N'passive'),
    (N'62',  N'Расчёты с покупателями',   N'active'),
    (N'70',  N'Расчёты с персоналом',     N'passive'),
    (N'90',  N'Продажи',                  N'active_passive');
GO

-- Документ и проводка (пример)
INSERT INTO documents (doc_number, doc_date, doc_type, counterparty_id, amount, description, created_by)
VALUES
    (N'СЧ-001', '2026-06-01', N'invoice', 1, 150000.00, N'Продажа товаров ООО «Ромашка»', 1);
GO

INSERT INTO transactions (document_id, debit_account, credit_account, amount, transaction_date, comment)
VALUES
    (1, 4, 6, 150000.00, '2026-06-01', N'Начислена выручка по счёту СЧ-001');
GO

INSERT INTO documents (doc_number, doc_date, doc_type, counterparty_id, amount, description, created_by)
VALUES
    (N'ПП-002', '2026-04-15', N'payment', 2, 80000.00, N'Оплата поставщику', 1);
GO

INSERT INTO transactions (document_id, debit_account, credit_account, amount, transaction_date, comment)
VALUES
    (2, 3, 2, 80000.00, '2026-04-15', N'Оплата поставщику'),
    (1, 2, 4, 50000.00, '2026-05-20', N'Поступление от покупателя');
GO

INSERT INTO advance_reports (report_number, employee_id, amount, report_date, has_documents, description)
VALUES
    (N'АО-001', 1, 15000.00, '2026-05-10', 1, N'Командировочные расходы'),
    (N'АО-002', 2, 8500.00,  '2026-05-20', 0, N'Закупка канцтоваров без чеков'),
    (N'АО-003', 2, 22000.00, '2026-06-01', 0, N'Транспортные расходы');
GO

INSERT INTO services (name, description, price)
VALUES
    (N'Бухгалтерский аудит',     N'Проверка первичной документации', 25000.00),
    (N'Консультация бухгалтера', N'Разбор учётной ситуации',         5000.00),
    (N'Подготовка отчётности',   N'Формирование квартальной отчётности', 18000.00);
GO

/* ============================================================
   Проверка
   ============================================================ */
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

SELECT id, login, role FROM users;
GO
