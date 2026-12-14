using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace AgroManagerERP.Data
{
    /// <summary>
    /// Підключення до бази agro_manager_erp та типові операції ADO.NET.
    /// Рядок підключення читається з App.config (ключ "AgroDb").
    /// </summary>
    public static class DbConnectionHelper
    {
        public static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["AgroDb"].ConnectionString; }
        }

        // Нове (ще не відкрите) підключення
        public static MySqlConnection CreateConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        // Параметр SQL-запиту; null записується як NULL
        public static MySqlParameter Param(string name, object value)
        {
            return new MySqlParameter(name, value ?? DBNull.Value);
        }

        // SELECT -> DataTable
        public static DataTable Select(string sql, params MySqlParameter[] parameters)
        {
            DataTable result = new DataTable();
            using (MySqlConnection connection = CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
            {
                command.Parameters.AddRange(parameters);
                adapter.Fill(result);
            }
            return result;
        }

        // INSERT / UPDATE / DELETE -> кількість змінених рядків
        public static int Run(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        // INSERT -> ідентифікатор нового запису (AUTO_INCREMENT)
        public static int InsertAndGetId(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                command.ExecuteNonQuery();
                return Convert.ToInt32(command.LastInsertedId);
            }
        }

        // Одне значення (COUNT, SUM ...). Якщо результат NULL — повертає 0
        public static decimal ScalarDecimal(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = CreateConnection())
            using (MySqlCommand command = new MySqlCommand(sql, connection))
            {
                command.Parameters.AddRange(parameters);
                connection.Open();
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? 0m : Convert.ToDecimal(value);
            }
        }

        // Перевірка доступності сервера (для рядка стану головного вікна)
        public static bool IsServerAvailable()
        {
            try
            {
                using (MySqlConnection connection = CreateConnection())
                {
                    connection.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
