using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Data.SqlClient;

namespace NetworkDB
{
    public class NetworkServer
    {
        private TcpListener listener;
        private bool isRunning = false;
        private string connectionString;

        public delegate void CommandReceivedHandler(string command, string clientIP, string time);
        public event CommandReceivedHandler OnCommandReceived;

        public NetworkServer(string connStr)
        {
            connectionString = connStr;
        }

        public void Start(int port)
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            isRunning = true;

            Thread serverThread = new Thread(ListenLoop);
            serverThread.IsBackground = true;
            serverThread.Start();
        }

        private void ListenLoop()
        {
            while (isRunning)
            {
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    Thread t = new Thread(() => HandleClient(client));
                    t.Start();
                }
                catch { }
            }
        }

        private void HandleClient(TcpClient client)
        {
            try
            {
                string clientIP = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();
                string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                NetworkStream stream = client.GetStream();

                byte[] buffer = new byte[4096];
                int bytes = stream.Read(buffer, 0, buffer.Length);

                string cmd = Encoding.UTF8.GetString(buffer, 0, bytes).Trim();

                OnCommandReceived?.Invoke(cmd, clientIP, time);

                string response = ProcessCommand(cmd);

                byte[] respBytes = Encoding.UTF8.GetBytes(response);
                stream.Write(respBytes, 0, respBytes.Length);

                client.Close();
            }
            catch
            {
                client.Close();
            }
        }

        private string ProcessCommand(string cmd)
        {
            string[] parts = cmd.Split(' ');
            string command = parts[0].ToUpper();

            switch (command)
            {
                case "PING":
                    return "Oink";

                case "ECHO":
                    return cmd.Substring(5);

                case "GET_PC_LIST":
                    return GetComputersList();

                case "GET_USERS":
                    return GetUsers();

                case "GET_METRICS":
                    if (parts.Length < 2 || !int.TryParse(parts[1], out int id))
                        return "ERROR: ID required. Example: GET_METRICS 3";
                    return GetMetrics(id);

                default:
                    return "Unknown command. Type HELP in client.";
            }
        }

        private string GetUsers()
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("SELECT UserName, Role FROM Users", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                        sb.AppendLine($"{reader["UserName"]} - {reader["Role"]}");
                }
            }
            catch (Exception ex)
            {
                return "DB ERROR: " + ex.Message;
            }

            if (sb.Length == 0)
                return "No users in database.";

            return sb.ToString();
        }

        private string GetMetrics(int pcId)
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "SELECT MetricType, Value, RecordedAt FROM Metrics WHERE ComputerID = @ID",
                        conn);
                    cmd.Parameters.AddWithValue("@ID", pcId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                        sb.AppendLine(
                            $"{reader["MetricType"]}: {reader["Value"]} ({reader["RecordedAt"]})"
                        );
                }
            }
            catch (Exception ex)
            {
                return "DB ERROR: " + ex.Message;
            }

            if (sb.Length == 0)
                return $"No metrics for PC ID={pcId}.";

            return sb.ToString();
        }


        private string GetComputersList()
        {
            StringBuilder sb = new StringBuilder();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("SELECT Hostname, IP FROM Computers", conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                        sb.AppendLine($"{reader["Hostname"]} - {reader["IP"]}");

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                return "DB ERROR: " + ex.Message;
            }

            if (sb.Length == 0)
                return "No computers in database.";

            return sb.ToString();
        }
    }
}
