using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using LeoLombard.WPF.Models;

namespace LeoLombard.WPF.Services
{
    /// <summary>
    /// Основной сервис для работы с БД LombardBD
    /// Все операции выполняются через SQL запросы
    /// </summary>
    public class DatabaseService
    {
        // Строка подключения из App.config
        private string _connectionString;

        public DatabaseService()
        {
            _connectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=LombardBD;Integrated Security=True";
        }

        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        // ========================================
        // АВТОРИЗАЦИЯ
        // ========================================

        /// <summary>
        /// Проверка логина и пароля пользователя
        /// </summary>
        public User AuthenticateUser(string email, string password)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT u.UserID, u.FullName, u.Email, u.Phone, u.RoleID, r.RoleName, u.CreatedDate, u.IsActive, u.Password
                        FROM Users u
                        INNER JOIN Roles r ON u.RoleID = r.RoleID
                        WHERE u.Email = @Email AND u.IsActive = 1
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", email ?? "");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Получаем пароль из БД
                                string storedPassword = reader["Password"].ToString();

                                // Сравниваем пароли обычным образом (для учебного проекта)
                                if (storedPassword == password)
                                {
                                    return new User
                                    {
                                        UserID = (int)reader["UserID"],
                                        FullName = reader["FullName"].ToString(),
                                        Email = reader["Email"].ToString(),
                                        Phone = reader["Phone"].ToString(),
                                        RoleID = (int)reader["RoleID"],
                                        RoleName = reader["RoleName"].ToString(),
                                        CreatedDate = (DateTime)reader["CreatedDate"],
                                        IsActive = (bool)reader["IsActive"]
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при авторизации: {ex.Message}");
            }

            return null;
        }

        // ========================================
        // РАБОТА С КЛИЕНТАМИ
        // ========================================

        /// <summary>
        /// Получить всех клиентов
        /// </summary>
        public List<Customer> GetAllCustomers()
        {
            List<Customer> customers = new List<Customer>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Customers ORDER BY CustomerID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                customers.Add(new Customer
                                {
                                    CustomerID = (int)reader["CustomerID"],
                                    FullName = reader["FullName"].ToString(),
                                    Phone = reader["Phone"].ToString(),
                                    Email = reader["Email"].ToString(),
                                    RegistrationDate = (DateTime)reader["RegistrationDate"],
                                    Status = reader["Status"].ToString(),
                                    Notes = reader["Notes"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении клиентов: {ex.Message}");
            }

            return customers;
        }

        /// <summary>
        /// Добавить нового клиента
        /// </summary>
        public int AddCustomer(Customer customer)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Customers (FullName, Phone, Email, Status, Notes)
                        VALUES (@FullName, @Phone, @Email, @Status, @Notes);
                        SELECT SCOPE_IDENTITY();
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FullName", customer.FullName ?? "");
                        cmd.Parameters.AddWithValue("@Phone", customer.Phone ?? "");
                        cmd.Parameters.AddWithValue("@Email", customer.Email ?? "");
                        cmd.Parameters.AddWithValue("@Status", customer.Status ?? "Active");
                        cmd.Parameters.AddWithValue("@Notes", customer.Notes ?? "");

                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                        return newId;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении клиента: {ex.Message}");
            }
        }

        /// <summary>
        /// Обновить данные клиента
        /// </summary>
        public bool UpdateCustomer(Customer customer)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Customers 
                        SET FullName = @FullName, Phone = @Phone, Email = @Email, Status = @Status, Notes = @Notes
                        WHERE CustomerID = @CustomerID
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customer.CustomerID);
                        cmd.Parameters.AddWithValue("@FullName", customer.FullName ?? "");
                        cmd.Parameters.AddWithValue("@Phone", customer.Phone ?? "");
                        cmd.Parameters.AddWithValue("@Email", customer.Email ?? "");
                        cmd.Parameters.AddWithValue("@Status", customer.Status ?? "Active");
                        cmd.Parameters.AddWithValue("@Notes", customer.Notes ?? "");

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении клиента: {ex.Message}");
            }
        }

        /// <summary>
        /// Удалить клиента
        /// </summary>
        public bool DeleteCustomer(int customerID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении клиента: {ex.Message}");
            }
        }

        // ========================================
        // РАБОТА С ЗАЛОГОВЫМИ ПРЕДМЕТАМИ
        // ========================================

        /// <summary>
        /// Получить все залоговые предметы
        /// </summary>
        public List<PawnItem> GetAllPawnItems()
        {
            List<PawnItem> items = new List<PawnItem>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT pi.*, c.FullName AS CustomerName, 
                               ic.CategoryName, s.StatusName
                        FROM PawnItems pi
                        LEFT JOIN Customers c ON pi.CustomerID = c.CustomerID
                        LEFT JOIN ItemCategories ic ON pi.CategoryID = ic.CategoryID
                        LEFT JOIN ItemStatuses s ON pi.StatusID = s.StatusID
                        ORDER BY pi.ItemID DESC
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new PawnItem
                                {
                                    ItemID = (int)reader["ItemID"],
                                    CustomerID = (int)reader["CustomerID"],
                                    CategoryID = (int)reader["CategoryID"],
                                    StatusID = (int)reader["StatusID"],
                                    Description = reader["Description"].ToString(),
                                    EstimatedValue = (decimal)reader["EstimatedValue"],
                                    Condition = reader["Condition"].ToString(),
                                    Photo = reader["Photo"].ToString(),
                                    ReceivedDate = (DateTime)reader["ReceivedDate"],
                                    Notes = reader["Notes"].ToString(),
                                    CustomerName = reader["CustomerName"].ToString(),
                                    CategoryName = reader["CategoryName"].ToString(),
                                    StatusName = reader["StatusName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении предметов: {ex.Message}");
            }

            return items;
        }

        /// <summary>
        /// Получить все кредиты
        /// </summary>
        public int AddPawnItem(PawnItem item)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO PawnItems (CustomerID, CategoryID, StatusID, Description, EstimatedValue, Condition, Notes, ReceivedDate, Photo)
                        VALUES (@CustomerID, @CategoryID, @StatusID, @Description, @EstimatedValue, @Condition, @Notes, @ReceivedDate, @Photo);
                        SELECT SCOPE_IDENTITY();
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", item.CustomerID);
                        cmd.Parameters.AddWithValue("@CategoryID", item.CategoryID);
                        cmd.Parameters.AddWithValue("@StatusID", item.StatusID);
                        cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                        cmd.Parameters.AddWithValue("@EstimatedValue", item.EstimatedValue);
                        cmd.Parameters.AddWithValue("@Condition", item.Condition ?? "");
                        cmd.Parameters.AddWithValue("@Notes", item.Notes ?? "");
                        cmd.Parameters.AddWithValue("@ReceivedDate", item.ReceivedDate);
                        // Добавили фото (если null, то DBNull.Value)
                        cmd.Parameters.AddWithValue("@Photo", item.Photo ?? (object)DBNull.Value);

                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении предмета: {ex.Message}");
            }
        }

        // В методе UpdatePawnItem
        public bool UpdatePawnItem(PawnItem item)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE PawnItems 
                        SET CustomerID = @CustomerID, 
                            CategoryID = @CategoryID, 
                            StatusID = @StatusID, 
                            Description = @Description, 
                            EstimatedValue = @EstimatedValue, 
                            Condition = @Condition, 
                            Notes = @Notes,
                            Photo = @Photo
                        WHERE ItemID = @ItemID
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                        cmd.Parameters.AddWithValue("@CustomerID", item.CustomerID);
                        cmd.Parameters.AddWithValue("@CategoryID", item.CategoryID);
                        cmd.Parameters.AddWithValue("@StatusID", item.StatusID);
                        cmd.Parameters.AddWithValue("@Description", item.Description ?? "");
                        cmd.Parameters.AddWithValue("@EstimatedValue", item.EstimatedValue);
                        cmd.Parameters.AddWithValue("@Condition", item.Condition ?? "");
                        cmd.Parameters.AddWithValue("@Notes", item.Notes ?? "");
                        // Добавили фото
                        cmd.Parameters.AddWithValue("@Photo", item.Photo ?? (object)DBNull.Value);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении предмета: {ex.Message}");
            }
        }

        /// <summary>
        /// Удалить предмет
        /// </summary>
        public bool DeletePawnItem(int itemID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // F4: Сначала проверяем, есть ли связанные записи
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Loans WHERE ItemID = @ID", conn);
                    checkCmd.Parameters.AddWithValue("@ID", itemID);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        throw new Exception("Невозможно удалить предмет, так как он привязан к одному или нескольким кредитам/заказам.");
                    }

                    string query = "DELETE FROM PawnItems WHERE ItemID = @ItemID";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ItemID", itemID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Пробрасываем ошибку наверх, чтобы показать MessageBox
                throw ex;
            }
        }

        public List<Loan> GetAllLoans()
        {
            List<Loan> loans = new List<Loan>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT l.*, c.FullName AS CustomerName, pi.Description AS ItemDescription,
                               DATEDIFF(DAY, GETDATE(), l.DueDate) AS DaysRemaining
                        FROM Loans l
                        LEFT JOIN Customers c ON l.CustomerID = c.CustomerID
                        LEFT JOIN PawnItems pi ON l.ItemID = pi.ItemID
                        ORDER BY l.LoanID DESC
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                loans.Add(new Loan
                                {
                                    LoanID = (int)reader["LoanID"],
                                    ItemID = (int)reader["ItemID"],
                                    CustomerID = (int)reader["CustomerID"],
                                    Amount = (decimal)reader["Amount"],
                                    InterestRate = (decimal)reader["InterestRate"],
                                    Term_Days = (int)reader["Term_Days"],
                                    IssuedDate = (DateTime)reader["IssuedDate"],
                                    DueDate = (DateTime)reader["DueDate"],
                                    Status = reader["Status"].ToString(),
                                    TotalAmount = (decimal)reader["TotalAmount"],
                                    CustomerName = reader["CustomerName"].ToString(),
                                    ItemDescription = reader["ItemDescription"].ToString(),
                                    DaysRemaining = (int)reader["DaysRemaining"]
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении кредитов: {ex.Message}");
            }

            return loans;
        }

        // ========================================
        // СПРАВОЧНИКИ (Категории, Статусы и т.д.)
        // ========================================

        /// <summary>
        /// Получить все категории товаров
        /// </summary>
        public List<ItemCategory> GetAllCategories()
        {
            List<ItemCategory> categories = new List<ItemCategory>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM ItemCategories ORDER BY CategoryName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                categories.Add(new ItemCategory
                                {
                                    CategoryID = (int)reader["CategoryID"],
                                    CategoryName = reader["CategoryName"].ToString(),
                                    Description = reader["Description"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении категорий: {ex.Message}");
            }

            return categories;
        }

        /// <summary>
        /// Получить все статусы предметов
        /// </summary>
        public List<ItemStatus> GetAllItemStatuses()
        {
            List<ItemStatus> statuses = new List<ItemStatus>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM ItemStatuses ORDER BY StatusName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                statuses.Add(new ItemStatus
                                {
                                    StatusID = (int)reader["StatusID"],
                                    StatusName = reader["StatusName"].ToString(),
                                    Description = reader["Description"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при получении статусов: {ex.Message}");
            }

            return statuses;
        }

        // ========================================
        // ЛОГИРОВАНИЕ ОПЕРАЦИЙ
        // ========================================

        /// <summary>
        /// Логировать операцию пользователя
        /// </summary>
        public void LogOperation(int userID, string operationType, string tableName, int? recordID, string description)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO OperationLog (UserID, OperationType, TableName, RecordID, Description)
                        VALUES (@UserID, @OperationType, @TableName, @RecordID, @Description)
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@OperationType", operationType ?? "");
                        cmd.Parameters.AddWithValue("@TableName", tableName ?? "");
                        cmd.Parameters.AddWithValue("@RecordID", recordID ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Description", description ?? "");

                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                // Логирование не должно падать приложение
                System.Diagnostics.Debug.WriteLine($"Ошибка логирования: {ex.Message}");
            }
        }

        // ========================================
        // РАБОТА С КРЕДИТАМИ
        // ========================================

        /// <summary>
        /// Добавить новый кредит
        /// </summary>
        public int AddLoan(Loan loan)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Транзакция нужна, чтобы одновременно создать Кредит и обновить Статус предмета
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Создаем запись о кредите
                            string queryLoan = @"
                                INSERT INTO Loans (CustomerID, ItemID, Amount, InterestRate, Term_Days, DueDate, Status, TotalAmount, IssuedDate)
                                VALUES (@CustomerID, @ItemID, @Amount, @InterestRate, @Term_Days, @DueDate, 'Active', @TotalAmount, @IssuedDate);
                                SELECT SCOPE_IDENTITY();
                            ";

                            int newLoanID;

                            using (SqlCommand cmd = new SqlCommand(queryLoan, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@CustomerID", loan.CustomerID);
                                cmd.Parameters.AddWithValue("@ItemID", loan.ItemID);
                                cmd.Parameters.AddWithValue("@Amount", loan.Amount);
                                cmd.Parameters.AddWithValue("@InterestRate", loan.InterestRate);
                                cmd.Parameters.AddWithValue("@Term_Days", loan.Term_Days);
                                cmd.Parameters.AddWithValue("@DueDate", loan.DueDate);
                                cmd.Parameters.AddWithValue("@TotalAmount", loan.TotalAmount);
                                cmd.Parameters.AddWithValue("@IssuedDate", loan.IssuedDate);

                                newLoanID = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Обновляем статус предмета на "В залоге" (ID=1)
                            // Предполагаем, что статус 1 = "В залоге"
                            string queryItem = "UPDATE PawnItems SET StatusID = 1 WHERE ItemID = @ItemID";
                            using (SqlCommand cmdItem = new SqlCommand(queryItem, conn, transaction))
                            {
                                cmdItem.Parameters.AddWithValue("@ItemID", loan.ItemID);
                                cmdItem.ExecuteNonQuery();
                            }

                            transaction.Commit(); // Подтверждаем обе операции
                            return newLoanID;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback(); // Если ошибка - отменяем всё
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при выдаче кредита: {ex.Message}");
            }
        }

        /// <summary>
        /// Получить предметы конкретного клиента (для выдачи кредита)
        /// </summary>
        public List<PawnItem> GetItemsByCustomer(int customerID)
        {
            List<PawnItem> items = new List<PawnItem>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    // Выбираем предметы этого клиента, которые НЕ в залоге (StatusID != 1) 
                    // или можно упростить: все предметы клиента
                    string query = @"
                        SELECT pi.*, c.FullName AS CustomerName, ic.CategoryName, s.StatusName
                        FROM PawnItems pi
                        LEFT JOIN Customers c ON pi.CustomerID = c.CustomerID
                        LEFT JOIN ItemCategories ic ON pi.CategoryID = ic.CategoryID
                        LEFT JOIN ItemStatuses s ON pi.StatusID = s.StatusID
                        WHERE pi.CustomerID = @CustomerID AND pi.StatusID != 1
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", customerID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add(new PawnItem
                                {
                                    ItemID = (int)reader["ItemID"],
                                    Description = reader["Description"].ToString(),
                                    EstimatedValue = (decimal)reader["EstimatedValue"],
                                    CategoryName = reader["CategoryName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Не кричим ошибкой, просто вернем пустой список или залогируем
                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
            return items;
        }

        /// <summary>
        /// Закрыть кредит (погашение)
        /// </summary>
        public void CloseLoan(int loanID, int itemID)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Обновляем статус кредита на 'Closed'
                            string queryLoan = "UPDATE Loans SET Status = 'Closed' WHERE LoanID = @LoanID";
                            using (SqlCommand cmd = new SqlCommand(queryLoan, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@LoanID", loanID);
                                cmd.ExecuteNonQuery();
                            }

                            // 2. Обновляем статус предмета на 'Выкуплен' (предполагаем ID = 2)
                            // Если у тебя ID статуса "Выкуплен" другой - поменяй цифру 2
                            string queryItem = "UPDATE PawnItems SET StatusID = 2 WHERE ItemID = @ItemID";
                            using (SqlCommand cmd = new SqlCommand(queryItem, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ItemID", itemID);
                                cmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при закрытии кредита: {ex.Message}");
            }
        }


        /// <summary>
        /// Регистрация нового пользователя (F1)
        /// </summary>
        public void RegisterUser(string fullName, string email, string phone, string password)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Проверка на дубликат Email
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @Email", conn);
                checkCmd.Parameters.AddWithValue("@Email", email);
                if ((int)checkCmd.ExecuteScalar() > 0)
                {
                    throw new Exception("Пользователь с таким Email уже существует!");
                }

                // Вставка (Роль User - найди ID роли 'User' в своей БД. Предположим это 4)
                // Если ты не добавлял роль User скриптом выше, используй 2 (Manager) или добавь роль.
                // Лучше использовать подзапрос для получения ID роли по имени
                string query = @"
                    INSERT INTO Users (FullName, Email, Phone, Password, RoleID, IsActive, CreatedDate) 
                    VALUES (@Name, @Email, @Phone, @Pass, (SELECT RoleID FROM Roles WHERE RoleName = 'User'), 1, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", fullName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone ?? "");
                    cmd.Parameters.AddWithValue("@Pass", password);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- ОБНОВЛЕННЫЙ Метод покупки ---
        public bool Checkout(int userId, List<PawnItem> items)
        {
            try
            {
                using (var connection = GetConnection())
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Создаем сам ЗАКАЗ
                            string insertOrderQuery = @"
                                INSERT INTO Orders (UserID, OrderDate, TotalAmount) 
                                OUTPUT INSERTED.OrderID
                                VALUES (@UserID, GETDATE(), @TotalAmount)";

                            int newOrderId;
                            using (var cmd = new SqlCommand(insertOrderQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@UserID", userId);
                                cmd.Parameters.AddWithValue("@TotalAmount", items.Sum(i => i.EstimatedValue));
                                newOrderId = (int)cmd.ExecuteScalar();
                            }

                            // 2. Обрабатываем каждый товар
                            foreach (var item in items)
                            {
                                // А) Добавляем запись в OrderItems (история)
                                string linkQuery = "INSERT INTO OrderItems (OrderID, ItemID, Price) VALUES (@OrderID, @ItemID, @Price)";
                                using (var cmd = new SqlCommand(linkQuery, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@OrderID", newOrderId);
                                    cmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                                    cmd.Parameters.AddWithValue("@Price", item.EstimatedValue);
                                    cmd.ExecuteNonQuery();
                                }

                                // Б) Меняем статус товара на "Продан" (StatusID = 8)
                                string updateQuery = "UPDATE PawnItems SET StatusID = 8 WHERE ItemID = @ItemID";
                                using (var cmd = new SqlCommand(updateQuery, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@ItemID", item.ItemID);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            return true;
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        // --- НОВЫЙ Метод получения истории заказов ---
        public List<Order> GetUserOrders(int userId)
        {
            var orders = new List<Order>();

            using (var conn = GetConnection())
            {
                conn.Open();

                // 1. Сначала грузим сами заказы
                string ordersQuery = "SELECT * FROM Orders WHERE UserID = @UserID ORDER BY OrderDate DESC";

                using (var cmd = new SqlCommand(ordersQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            orders.Add(new Order
                            {
                                OrderID = (int)reader["OrderID"],
                                UserID = (int)reader["UserID"],
                                OrderDate = (DateTime)reader["OrderDate"],
                                TotalAmount = (decimal)reader["TotalAmount"]
                            });
                        }
                    }
                }

                // 2. Теперь для каждого заказа подгружаем товары (можно сделать одним сложным JOIN, но так понятнее)
                foreach (var order in orders)
                {
                    string itemsQuery = @"
                        SELECT pi.ItemID, pi.Description, pi.Photo, oi.Price 
                        FROM OrderItems oi
                        JOIN PawnItems pi ON oi.ItemID = pi.ItemID
                        WHERE oi.OrderID = @OrderID";

                    using (var cmd = new SqlCommand(itemsQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@OrderID", order.OrderID);
                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                order.Items.Add(new PawnItem
                                {
                                    ItemID = (int)reader["ItemID"],
                                    Description = reader["Description"].ToString(),
                                    Photo = reader["Photo"] as string,
                                    EstimatedValue = (decimal)reader["Price"] // Цена на момент покупки
                                });
                            }
                        }
                    }
                }
            }
            return orders;
        }

        public bool UpdateUser(User user)
        {
            try
            {
                using (var conn = GetConnection()) // Используй свой приватный метод GetConnection
                {
                    conn.Open();
                    string query = "UPDATE Users SET Email = @Email, Phone = @Phone WHERE UserID = @ID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Email", user.Email);
                        cmd.Parameters.AddWithValue("@Phone", user.Phone ?? "");
                        cmd.Parameters.AddWithValue("@ID", user.UserID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }


        public System.Collections.Generic.List<User> GetAllUsers()
        {
            var list = new System.Collections.Generic.List<User>();
            using (var conn = GetConnection())
            {
                conn.Open();
                var cmd = new System.Data.SqlClient.SqlCommand("SELECT u.*, r.RoleName FROM Users u JOIN Roles r ON u.RoleID=r.RoleID", conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new User
                        {
                            UserID = (int)r["UserID"],
                            FullName = r["FullName"].ToString(),
                            Email = r["Email"].ToString(),
                            Phone = r["Phone"].ToString(),
                            RoleID = (int)r["RoleID"],
                            RoleName = r["RoleName"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<Role> GetAllRoles()
        {
            var roles = new List<Role>();
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT * FROM Roles", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            RoleID = (int)reader["RoleID"],
                            RoleName = reader["RoleName"].ToString()
                        });
                    }
                }
            }
            return roles;
        }


        // Метод для выполнения произвольных SQL команд (нужен для быстрого удаления)
        public void ExecuteSql(string query)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                using (var cmd = new System.Data.SqlClient.SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Метод для удаления пользователя
        public void DeleteUser(int id)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                // Сначала удаляем логи, если есть FK
                new System.Data.SqlClient.SqlCommand($"DELETE FROM OperationLog WHERE UserID={id}", conn).ExecuteNonQuery();
                // Удаляем юзера
                new System.Data.SqlClient.SqlCommand($"DELETE FROM Users WHERE UserID={id}", conn).ExecuteNonQuery();
            }
        }

        // Метод специально для Каталога (Только товары со статусом 4 - ForSale)
        public List<PawnItem> GetCatalogItems()
        {
            var items = new List<PawnItem>();
            using (var conn = GetConnection())
            {
                conn.Open();
                // ВАЖНО: WHERE p.StatusID = 4
                string query = @"
            SELECT p.*, ic.CategoryName, is_t.StatusName
            FROM PawnItems p
            LEFT JOIN ItemCategories ic ON p.CategoryID = ic.CategoryID
            LEFT JOIN ItemStatuses is_t ON p.StatusID = is_t.StatusID
            WHERE p.StatusID = 4";

                using (var cmd = new SqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new PawnItem
                        {
                            ItemID = (int)reader["ItemID"],
                            Description = reader["Description"].ToString(),
                            EstimatedValue = (decimal)reader["EstimatedValue"],
                            Condition = reader["Condition"].ToString(),
                            Photo = reader["Photo"] as string,
                            StatusID = (int)reader["StatusID"],
                            CategoryName = reader["CategoryName"].ToString(),
                            StatusName = reader["StatusName"].ToString()
                            // Остальные поля...
                        });
                    }
                }
            }
            return items;
        }


    }
}