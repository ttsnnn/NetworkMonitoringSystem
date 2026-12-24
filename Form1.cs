using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.VisualBasic;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace NetworkDB
{
    public partial class Form1 : Form
    {
        private SqlConnection connection;
        private NetworkServer server;
        private string selectedIP = "127.0.0.1";
        private bool isClientMode = false;
        private int serverPort = 9000;

        public Form1()
        {
            InitializeComponent();

            string connStr = System.Configuration.ConfigurationManager
                             .ConnectionStrings["NetworkDB"].ConnectionString;

            connection = new SqlConnection(connStr);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            AskIpAndMode();

            if (isClientMode)
            {
                MessageBox.Show(
                    "Клієнтський режим: підключення до локальної БД не потрібне.\n" +
                    "Ця копія програми буде тільки надсилати команди на сервер.",
                    "CLIENT режим"
                );
                return;
            }

            try
            {
                connection.Open();
                MessageBox.Show("Підключення до БД працює!");
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
                return; 
            }

            StartServer();
        }

        private void AskIpAndMode()
        {
            string ip = Interaction.InputBox(
                "IP підключення",
                "127.0.0.1"
            );

            if (string.IsNullOrWhiteSpace(ip))
                ip = "127.0.0.1";

            selectedIP = ip.Trim();

            string mode = Interaction.InputBox(
                "Введіть режим:\nSERVER — запускається сервер\nCLIENT — підключається інший учасник",
                "Режим роботи",
                "SERVER"
            );

            if (string.IsNullOrWhiteSpace(mode))
                mode = "SERVER";

            mode = mode.Trim().ToUpper();

            if (mode == "SERVER")
            {
                isClientMode = false;
            }
            else
            {
                isClientMode = true;
            }
        }

        private void StartServer()
        {
            server = new NetworkServer(
                System.Configuration.ConfigurationManager
                .ConnectionStrings["NetworkDB"].ConnectionString
            );

            server.OnCommandReceived += Server_OnCommandReceived;
            server.Start(serverPort);

            MessageBox.Show($"Сервер запущено на {selectedIP}:{serverPort} !");
        }

        private void Server_OnCommandReceived(string command, string clientIP, string time)
        {
            LogEvent(
                action: "REMOTE_CMD",
                details: command,
                targetTable: null,
                targetId: null,
                user: "remote",
                clientIP: clientIP
            );
        }

        private void LogEvent(
    string action,
    string details,
    string targetTable = null,
    int? targetId = null,
    string user = "local",
    string clientIP = null)
        {
            string query = @"
        INSERT INTO EventsLog 
        (UserName, ClientIP, Action, TargetTable, TargetID, Details, EventTime)
        VALUES 
        (@UserName, @ClientIP, @Action, @TargetTable, @TargetID, @Details, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@UserName", user);
                cmd.Parameters.AddWithValue("@ClientIP", (object)clientIP ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Action", action);
                cmd.Parameters.AddWithValue("@TargetTable", (object)targetTable ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@TargetID", (object)targetId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Details", details);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();
                }
                catch
                {
                    if (connection.State == ConnectionState.Open) connection.Close();
                }
            }
        }

        private void LoadTable(string tableName)
        {
            string query = $"SELECT * FROM {tableName} WITH (TABLOCKX)";
            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();

            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("SELECT", $"Таблиця {tableName} успішно завантажена.", tableName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження: " + ex.Message);
                LogEvent("ERROR", $"Помилка завантаження таблиці {tableName}: {ex.Message}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (DenyIfClient()) return;
            string table = comboTables.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Виберіть таблицю!");
                return;
            }

            LoadTable(table);
        }

        private void AddUser()
        {
            if (DenyIfClient()) return;
            string un = Interaction.InputBox("Введіть UserName:", "Додавання користувача");
            string role = Interaction.InputBox("Введіть роль (наприклад: User, Admin):", "Додавання користувача");

            if (string.IsNullOrWhiteSpace(un) || string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Дані введені некоректно.");
                return;
            }

            string query = "INSERT INTO Users WITH (TABLOCKX) (UserName, Role, LastLogin)\r\n " +
                           "VALUES (@UN, @Role, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@UN", un);
                cmd.Parameters.AddWithValue("@Role", role);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Користувача додано!");
                    LogEvent("INSERT", $"Додано користувача {un}", "Users");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка додавання: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка додавання користувача: " + ex.Message);
                }
            }
        }

        private void AddComputer()
        {
            if (DenyIfClient()) return;
            string host = Interaction.InputBox("Hostname:", "Додавання ПК");
            string ip = Interaction.InputBox("IP адреса:", "Додавання ПК");
            string mac = Interaction.InputBox("MAC адреса:", "Додавання ПК");
            string location = Interaction.InputBox("Локація:", "Додавання ПК");
            string owner = Interaction.InputBox("UserName власника:", "Додавання ПК");
            string desc = Interaction.InputBox("Опис (необов'язково):", "Додавання ПК");

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(ip) ||
                string.IsNullOrWhiteSpace(mac) ||
                string.IsNullOrWhiteSpace(location) ||
                string.IsNullOrWhiteSpace(owner))
            {
                MessageBox.Show("Дані введено некоректно.");
                return;
            }

            string query = "INSERT INTO Computers WITH (TABLOCKX) (Hostname, IP, MAC, Location, Owner, Description)\r\n " +
                           "VALUES (@H, @IP, @MAC, @LOC, @OWN, @DESC)";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@H", host);
                cmd.Parameters.AddWithValue("@IP", ip);
                cmd.Parameters.AddWithValue("@MAC", mac);
                cmd.Parameters.AddWithValue("@LOC", location);
                cmd.Parameters.AddWithValue("@OWN", owner);
                cmd.Parameters.AddWithValue("@DESC", string.IsNullOrWhiteSpace(desc) ? (object)DBNull.Value : desc);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Комп'ютер додано!");
                    LogEvent("INSERT", $"Додано комп'ютер {host}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка додавання: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка додавання комп'ютера: " + ex.Message);
                }
            }
        }

        private void AddMetric()
        {
            if (DenyIfClient()) return;
            string compIdStr = Interaction.InputBox("ID комп'ютера:", "Додавання метрики");

            if (!int.TryParse(compIdStr, out int compId))
            {
                MessageBox.Show("Некоректний ID комп'ютера!");
                return;
            }

            string type = Interaction.InputBox("Тип метрики (CPU/RAM/NET):", "Додавання метрики");
            string valueStr = Interaction.InputBox("Значення метрики:", "Додавання метрики");

            if (!int.TryParse(valueStr, out int val) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Некоректні дані.");
                return;
            }

            string query = "INSERT INTO Metrics (ComputerID, MetricType, Value, RecordedAt) " +
                           "VALUES (@C, @T, @V, GETDATE())";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@C", compId);
                cmd.Parameters.AddWithValue("@T", type);
                cmd.Parameters.AddWithValue("@V", val);

                try
                {
                    connection.Open();
                    cmd.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Метрику додано!");
                    LogEvent("INSERT", $"Метрика {type} для ПК {compId}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка додавання: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка додавання метрики: " + ex.Message);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (DenyIfClient()) return;
            string table = comboTables.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Виберіть таблицю!");
                return;
            }

            switch (table)
            {
                case "Users":
                    AddUser();
                    break;

                case "Computers":
                    AddComputer();
                    break;

                case "Metrics":
                    AddMetric();
                    break;

                default:
                    MessageBox.Show("У цю таблицю додавання не передбачено.");
                    return;
            }

            LoadTable(table);
        }

        private void UpdateUser()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("Введіть UserID користувача, якого редагувати:", "Редагування користувача");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            string newUserName = Interaction.InputBox("Новий UserName:", "Редагування користувача");
            string newRole = Interaction.InputBox("Нова роль:", "Редагування користувача");

            if (string.IsNullOrWhiteSpace(newUserName) || string.IsNullOrWhiteSpace(newRole))
            {
                MessageBox.Show("Некоректні дані!");
                return;
            }

            string query = "UPDATE Users WITH (TABLOCKX) \r\nSET UserName=@UN, Role=@R \r\nWHERE UserID=@ID\r\n";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@UN", newUserName);
                cmd.Parameters.AddWithValue("@R", newRole);
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("Користувача з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("Дані оновлено!");
                    LogEvent("UPDATE", $"Оновлено користувача ID={id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка оновлення користувача: " + ex.Message);
                }
            }
        }

        private void UpdateComputer()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("ID комп'ютера:", "Редагування ПК");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            string host = Interaction.InputBox("Новий Hostname:", "Редагування ПК");
            string ip = Interaction.InputBox("Нова IP адреса:", "Редагування ПК");
            string mac = Interaction.InputBox("Нова MAC адреса:", "Редагування ПК");
            string loc = Interaction.InputBox("Нова локація:", "Редагування ПК");
            string owner = Interaction.InputBox("Новий власник (UserName):", "Редагування ПК");
            string desc = Interaction.InputBox("Новий опис:", "Редагування ПК");

            if (string.IsNullOrWhiteSpace(host) ||
                string.IsNullOrWhiteSpace(ip) ||
                string.IsNullOrWhiteSpace(mac) ||
                string.IsNullOrWhiteSpace(loc) ||
                string.IsNullOrWhiteSpace(owner))
            {
                MessageBox.Show("Некоректні дані!");
                return;
            }

            string query = "UPDATE Computers SET Hostname=@H, IP=@IP, MAC=@MAC, Location=@LOC, " +
                           "Owner=@OWN, Description=@DESC WHERE ComputerID=@ID";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@H", host);
                cmd.Parameters.AddWithValue("@IP", ip);
                cmd.Parameters.AddWithValue("@MAC", mac);
                cmd.Parameters.AddWithValue("@LOC", loc);
                cmd.Parameters.AddWithValue("@OWN", owner);
                cmd.Parameters.AddWithValue("@DESC", desc);
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("ПК з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("Комп'ютер оновлено!");
                    LogEvent("UPDATE", $"Оновлено ПК ID={id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка редагування ПК: " + ex.Message);
                }
            }
        }

        private void UpdateMetric()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("ID метрики:", "Редагування метрики");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            string type = Interaction.InputBox("Новий тип метрики:", "Редагування метрики");
            string valueStr = Interaction.InputBox("Нове значення:", "Редагування метрики");

            if (!int.TryParse(valueStr, out int val) || string.IsNullOrWhiteSpace(type))
            {
                MessageBox.Show("Некоректні дані!");
                return;
            }

            string query = "UPDATE Metrics SET MetricType=@T, Value=@V WHERE MetricID=@ID";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@T", type);
                cmd.Parameters.AddWithValue("@V", val);
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("Метрику з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("Метрику оновлено!");
                    LogEvent("UPDATE", $"Оновлено метрику ID={id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка редагування метрики: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (DenyIfClient()) return;
            string table = comboTables.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Виберіть таблицю!");
                return;
            }

            switch (table)
            {
                case "Users":
                    UpdateUser();
                    break;

                case "Computers":
                    UpdateComputer();
                    break;

                case "Metrics":
                    UpdateMetric();
                    break;

                default:
                    MessageBox.Show("Оновлення для цієї таблиці не передбачене.");
                    return;
            }

            LoadTable(table);
        }

        private void DeleteUser()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("Введіть ID користувача:", "Видалення користувача");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            var confirm = MessageBox.Show("Ви впевнені, що хочете видалити цього користувача?",
                                          "Підтвердження", MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
            {
                MessageBox.Show("Видалення скасовано.");
                return;
            }

            string query = "DELETE FROM Users WITH (TABLOCKX) WHERE UserID=@ID\r\n";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("Користувача з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("Користувача успішно видалено!");
                    LogEvent("DELETE", $"Видалено користувача ID={id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка видалення: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка видалення користувача: " + ex.Message);
                }
            }
        }

        private void DeleteComputer()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("Введіть ID комп'ютера:", "Видалення ПК");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            var confirm = MessageBox.Show(
                "Ви впевнені, що хочете видалити цей ПК?\nУсі пов'язані метрики також будуть видалені!",
                "Підтвердження",
                MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
            {
                MessageBox.Show("Видалення скасовано.");
                return;
            }

            string query = "DELETE FROM Computers WHERE ComputerID=@ID";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("ПК з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("ПК успішно видалено! (метрики також видалені)");
                    LogEvent("DELETE", $"Видалено ПК разом із метриками", "Computers", id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка видалення: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка видалення ПК: " + ex.Message);
                }
            }
        }

        private void DeleteMetric()
        {
            if (DenyIfClient()) return;
            string idStr = Interaction.InputBox("Введіть ID метрики:", "Видалення метрики");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            var confirm = MessageBox.Show("Ви впевнені, що хочете видалити цю метрику?",
                                          "Підтвердження", MessageBoxButtons.YesNo);

            if (confirm != DialogResult.Yes)
            {
                MessageBox.Show("Видалення скасовано.");
                return;
            }

            string query = "DELETE FROM Metrics WHERE MetricID=@ID";

            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@ID", id);

                try
                {
                    connection.Open();
                    int rows = cmd.ExecuteNonQuery();
                    connection.Close();

                    if (rows == 0)
                    {
                        MessageBox.Show("Метрику з таким ID не знайдено.");
                        return;
                    }

                    MessageBox.Show("Метрику успішно видалено!");
                    LogEvent("DELETE", $"Видалено метрику ID={id}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка видалення: " + ex.Message);
                    if (connection.State == ConnectionState.Open) connection.Close();
                    LogEvent("ERROR", "Помилка видалення метрики: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (DenyIfClient()) return;
            string table = comboTables.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Виберіть таблицю!");
                return;
            }

            switch (table)
            {
                case "Users":
                    DeleteUser();
                    break;

                case "Computers":
                    DeleteComputer();
                    break;

                case "Metrics":
                    DeleteMetric();
                    break;

                default:
                    MessageBox.Show("Видалення для цієї таблиці не передбачене.");
                    return;
            }

            LoadTable(table);
        }

        private void FilterTable(string tableName, string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                LoadTable(tableName);
                return;
            }

            string query = "";

            switch (tableName)
            {
                case "Users":
                    query = $"SELECT * FROM Users WITH (TABLOCKX) WHERE UserName LIKE @F\r\n OR Role LIKE @F";
                    break;

                case "Computers":
                    query = @"SELECT * FROM Computers 
                      WHERE Hostname LIKE @F OR IP LIKE @F 
                      OR MAC LIKE @F OR Location LIKE @F OR Owner LIKE @F";
                    break;

                case "Metrics":
                    query = @"SELECT * FROM Metrics 
                      WHERE MetricType LIKE @F OR CAST(Value AS NVARCHAR) LIKE @F";
                    break;

                case "EventsLog":
                    query = @"SELECT * FROM EventsLog 
              WHERE UserName LIKE @F 
                 OR Action LIKE @F
                 OR TargetTable LIKE @F
                 OR Details LIKE @F
                 OR CONVERT(varchar, EventTime, 120) LIKE @F";
                    break;

                default:
                    MessageBox.Show("Фільтрація не підтримується.");
                    return;
            }

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@F", "%" + filter + "%");

            DataTable dt = new DataTable();
            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("FILTER", $"Застосовано фільтр '{filter}' для таблиці {tableName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка фільтрації: " + ex.Message);
                LogEvent("ERROR", "Помилка фільтрації: " + ex.Message);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            string table = comboTables.SelectedItem?.ToString();
            string filter = txtFilter.Text.Trim();

            if (string.IsNullOrEmpty(table))
            {
                MessageBox.Show("Виберіть таблицю!");
                return;
            }

            FilterTable(table, filter);
        }

        private void SortLogs(bool newestFirst)
        {
            string order = newestFirst ? "DESC" : "ASC";

            string query = $"SELECT * FROM EventsLog ORDER BY EventTime {order}";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            DataTable dt = new DataTable();

            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("SORT", $"Логи відсортовано: {(newestFirst ? "нові → старі" : "старі → нові")}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка сортування: " + ex.Message);
                LogEvent("ERROR", "Помилка сортування логів: " + ex.Message);
            }
        }

        private void btnSortNew_Click(object sender, EventArgs e)
        {
            if (comboTables.SelectedItem?.ToString() != "EventsLog")
            {
                MessageBox.Show("Сортування за датою доступне лише для EventsLog.");
                return;
            }

            SortLogs(true);
        }

        private void btnSortOld_Click(object sender, EventArgs e)
        {
            if (comboTables.SelectedItem?.ToString() != "EventsLog")
            {
                MessageBox.Show("Сортування за датою доступне лише для EventsLog.");
                return;
            }

            SortLogs(false);
        }

        private void btnShowUserPCs_Click(object sender, EventArgs e)
        {
            string user = Interaction.InputBox("Введіть UserName:", "ПК користувача");

            if (string.IsNullOrWhiteSpace(user))
            {
                MessageBox.Show("Некоректне ім'я користувача!");
                return;
            }

            string query = @"
        SELECT Computers.ComputerID, Computers.Hostname, Computers.IP, Computers.Location
        FROM Computers
        INNER JOIN Users ON Computers.Owner = Users.UserName
        WHERE Users.UserName = @U";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@U", user);

            DataTable dt = new DataTable();

            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("JOIN", $"Отримано ПК користувача {user}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка JOIN-запиту: " + ex.Message);
                LogEvent("ERROR", "Помилка JOIN 1: " + ex.Message);
            }
        }

        private void btnShowPCOwner_Click(object sender, EventArgs e)
        {
            string idStr = Interaction.InputBox("ID ПК:", "Власник ПК");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            string query = @"
        SELECT Computers.ComputerID, Computers.Hostname, Users.UserName
        FROM Computers WITH (TABLOCKX)
        INNER JOIN Users WITH (TABLOCKX) ON Computers.Owner = Users.UserName
        WHERE Computers.ComputerID = @ID";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@ID", id);

            DataTable dt = new DataTable();

            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("JOIN", $"Отримано власника ПК ID={id}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка JOIN-запиту: " + ex.Message);
                LogEvent("ERROR", "Помилка JOIN 2: " + ex.Message);
            }
        }

        private void btnShowPCMetrics_Click(object sender, EventArgs e)
        {
            string idStr = Interaction.InputBox("ID ПК:", "Метрики ПК");

            if (!int.TryParse(idStr, out int id))
            {
                MessageBox.Show("Некоректний ID!");
                return;
            }

            string query = @"
        SELECT Metrics.MetricID, Metrics.MetricType, Metrics.Value, Metrics.RecordedAt,
               Computers.Hostname
        FROM Metrics
        INNER JOIN Computers ON Metrics.ComputerID = Computers.ComputerID
        WHERE Metrics.ComputerID = @ID";

            SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@ID", id);

            DataTable dt = new DataTable();

            try
            {
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;

                LogEvent("JOIN", $"Отримано метрики ПК ID={id}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка JOIN-запиту: " + ex.Message);
                LogEvent("ERROR", "Помилка JOIN 3: " + ex.Message);
            }
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = "export.csv";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                sb.Append(dataGridView1.Columns[i].HeaderText);
                if (i < dataGridView1.Columns.Count - 1) sb.Append(";");
            }
            sb.AppendLine();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    sb.Append(row.Cells[i].Value?.ToString());
                    if (i < dataGridView1.Columns.Count - 1) sb.Append(";");
                }
                sb.AppendLine();
            }

            System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

            MessageBox.Show("CSV файл успішно збережено!");
            LogEvent("EXPORT", $"Експорт у CSV: {sfd.FileName}");
        }

        private void btnExportTXT_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту!");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Text files (*.txt)|*.txt";
            sfd.FileName = "export.txt";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            StringBuilder sb = new StringBuilder();

            int[] colWidths = new int[dataGridView1.Columns.Count];

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
            {
                colWidths[i] = dataGridView1.Columns[i].HeaderText.Length;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string val = row.Cells[i].Value?.ToString() ?? "";
                        if (val.Length > colWidths[i]) colWidths[i] = val.Length;
                    }
                }
            }

            for (int i = 0; i < dataGridView1.Columns.Count; i++)
                sb.Append(dataGridView1.Columns[i].HeaderText.PadRight(colWidths[i] + 2));

            sb.AppendLine();

            sb.AppendLine(new string('-', colWidths.Sum() + 2 * colWidths.Length));

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                for (int i = 0; i < dataGridView1.Columns.Count; i++)
                {
                    string val = row.Cells[i].Value?.ToString() ?? "";
                    sb.Append(val.PadRight(colWidths[i] + 2));
                }
                sb.AppendLine();
            }

            System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

            MessageBox.Show("TXT файл успішно збережено!");
            LogEvent("EXPORT", $"Експорт у TXT: {sfd.FileName}");
        }

        private void btnSendCommand_Click(object sender, EventArgs e)
        {
            if (!isClientMode)
            {
                MessageBox.Show("Ця кнопка доступна тільки в режимі CLIENT!");
                return;
            }

            string cmd = Interaction.InputBox("Введіть команду:", "Відправка команди", "PING");

            if (string.IsNullOrWhiteSpace(cmd))
            {
                MessageBox.Show("Команда порожня.");
                return;
            }

            try
            {
                TcpClient client = new TcpClient(selectedIP, serverPort);

                byte[] msg = Encoding.UTF8.GetBytes(cmd);
                client.GetStream().Write(msg, 0, msg.Length);

                byte[] buffer = new byte[4096];
                int bytesRead = client.GetStream().Read(buffer, 0, buffer.Length);

                string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                MessageBox.Show("Відповідь сервера:\n\n" + response);
                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка підключення: " + ex.Message);
            }
        }

        private void ShowDynamicsReport()
        {
            string choice = Interaction.InputBox(
                "Оберіть період:\n1 — День\n2 — Тиждень\n3 — Місяць",
                "Звіт про динаміку",
                "1"
            );

            string query = "";

            switch (choice)
            {
                case "1":
                    query = @"
                SELECT 
                    ComputerID,
                    MetricType,
                    AVG(Value) AS AvgValue,
                    MIN(Value) AS MinValue,
                    MAX(Value) AS MaxValue
                FROM Metrics WITH (TABLOCKX)
                WHERE CAST(RecordedAt AS DATE) = CAST(GETDATE() AS DATE)
                GROUP BY ComputerID, MetricType
                ORDER BY ComputerID, MetricType";
                    break;

                case "2":
                    query = @"
                SELECT 
                    ComputerID,
                    MetricType,
                    AVG(Value) AS AvgValue,
                    MIN(Value) AS MinValue,
                    MAX(Value) AS MaxValue
                FROM Metrics WITH (TABLOCKX)
                WHERE RecordedAt >= DATEADD(day, -7, GETDATE())
                GROUP BY ComputerID, MetricType
                ORDER BY ComputerID, MetricType";
                    break;

                case "3":
                    query = @"
                SELECT 
                    ComputerID,
                    MetricType,
                    AVG(Value) AS AvgValue,
                    MIN(Value) AS MinValue,
                    MAX(Value) AS MaxValue
                FROM Metrics WITH (TABLOCKX)
                WHERE RecordedAt >= DATEADD(month, -1, GETDATE())
                GROUP BY ComputerID, MetricType
                ORDER BY ComputerID, MetricType";
                    break;

                default:
                    MessageBox.Show("Некоректний вибір!");
                    return;
            }

            try
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridView1.DataSource = dt;

                LogEvent("REPORT", $"Звіт динаміки за режимом {choice}", "Metrics");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка звіту: " + ex.Message);
                LogEvent("ERROR", "Помилка звіту: " + ex.Message);
            }
        }

        private bool DenyIfClient()
        {
            if (isClientMode)
            {
                MessageBox.Show(
                    "У вас недостатній рівень доступу для виконання цього запиту.\n" +
                    "Ця дія дозволена лише на стороні сервера.",
                    "Обмеження доступу",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return true; 
            }

            return false; 
        }

        private void btnReportDynamics_Click(object sender, EventArgs e)
        {
            ShowDynamicsReport();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
