using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace AgroManagerERP.Data
{
    /// <summary>
    /// Операції складу, які змінюють залишки. Кожна операція виконується
    /// в одній SQL-транзакції: запис руху + оновлення залишку.
    /// </summary>
    public static class WarehouseOperations
    {
        public const string Income = "Надходження";
        public const string WriteOff = "Списання";

        // Допоміжний метод: команда в межах транзакції
        internal static MySqlCommand Command(MySqlConnection connection, MySqlTransaction transaction, string sql,
            params MySqlParameter[] parameters)
        {
            MySqlCommand command = new MySqlCommand(sql, connection, transaction);
            command.Parameters.AddRange(parameters);
            return command;
        }

        // Надходження: запис руху за ціною закупівлі, збільшення залишку, оновлення поточної ціни
        public static void AddIncome(int supplyId, decimal qty, decimal price, string comment, int accountId)
        {
            using (MySqlConnection connection = DbConnectionHelper.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        Command(connection, transaction,
                            "INSERT INTO stock_transactions (supply_id, tx_type, qty, unit_price_at_tx, tx_date, account_id, comment_text) " +
                            "VALUES (@supply, @type, @qty, @price, NOW(), @account, @comment)",
                            DbConnectionHelper.Param("@supply", supplyId), DbConnectionHelper.Param("@type", Income),
                            DbConnectionHelper.Param("@qty", qty), DbConnectionHelper.Param("@price", price),
                            DbConnectionHelper.Param("@account", accountId), DbConnectionHelper.Param("@comment", comment)).ExecuteNonQuery();

                        Command(connection, transaction,
                            "UPDATE supplies SET stock_qty = stock_qty + @qty, unit_price = @price WHERE supply_id = @supply",
                            DbConnectionHelper.Param("@qty", qty), DbConnectionHelper.Param("@price", price),
                            DbConnectionHelper.Param("@supply", supplyId)).ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Ручне списання (наприклад, запчастини). Повертає false, якщо залишку недостатньо
        public static bool WriteOffManual(int supplyId, decimal qty, object plotId, string comment, int accountId, out string message)
        {
            message = "";
            using (MySqlConnection connection = DbConnectionHelper.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        DataTable stock = new DataTable();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(Command(connection, transaction,
                            "SELECT stock_qty, unit_price, unit FROM supplies WHERE supply_id = @supply FOR UPDATE",
                            DbConnectionHelper.Param("@supply", supplyId))))
                        {
                            adapter.Fill(stock);
                        }

                        decimal available = Convert.ToDecimal(stock.Rows[0]["stock_qty"]);
                        if (qty > available)
                        {
                            transaction.Rollback();
                            message = "Недостатньо матеріалу на складі.\nДоступно: " + available.ToString("N3") + " " +
                                      stock.Rows[0]["unit"] + ", потрібно: " + qty.ToString("N3") + ".";
                            return false;
                        }

                        Command(connection, transaction,
                            "INSERT INTO stock_transactions (supply_id, tx_type, qty, unit_price_at_tx, tx_date, plot_id, account_id, comment_text) " +
                            "VALUES (@supply, @type, @qty, @price, NOW(), @plot, @account, @comment)",
                            DbConnectionHelper.Param("@supply", supplyId), DbConnectionHelper.Param("@type", WriteOff),
                            DbConnectionHelper.Param("@qty", qty), DbConnectionHelper.Param("@price", stock.Rows[0]["unit_price"]),
                            DbConnectionHelper.Param("@plot", plotId), DbConnectionHelper.Param("@account", accountId),
                            DbConnectionHelper.Param("@comment", comment)).ExecuteNonQuery();

                        Command(connection, transaction,
                            "UPDATE supplies SET stock_qty = stock_qty - @qty WHERE supply_id = @supply",
                            DbConnectionHelper.Param("@qty", qty), DbConnectionHelper.Param("@supply", supplyId)).ExecuteNonQuery();

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Підтвердження виконання роботи: списання всіх запланованих матеріалів роботи.
        /// Матеріали списуються лише один раз (ознака stock_written_off).
        /// </summary>
        public static bool CompleteOperation(int operationId, int accountId, out string message)
        {
            message = "";
            using (MySqlConnection connection = DbConnectionHelper.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Блокуємо рядок роботи і перевіряємо, що матеріали ще не списувалися
                        DataTable operation = new DataTable();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(Command(connection, transaction,
                            "SELECT op_status, stock_written_off, plot_id, equipment_id FROM field_operations " +
                            "WHERE operation_id = @op FOR UPDATE", DbConnectionHelper.Param("@op", operationId))))
                        {
                            adapter.Fill(operation);
                        }
                        DataRow op = operation.Rows[0];
                        if (Convert.ToInt32(op["stock_written_off"]) == 1 || op["op_status"].ToString() == "Завершено")
                        {
                            transaction.Rollback();
                            message = "Ця робота вже завершена, матеріали за нею списано раніше. Повторне списання неможливе.";
                            return false;
                        }
                        if (op["op_status"].ToString() == "Скасовано")
                        {
                            transaction.Rollback();
                            message = "Скасовану роботу не можна підтвердити.";
                            return false;
                        }

                        // 2. Заплановані матеріали та їх залишки (рядки матеріалів теж блокуються)
                        DataTable items = new DataTable();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(Command(connection, transaction,
                            "SELECT os.supply_id, os.planned_qty, s.supply_name, s.unit, s.stock_qty, s.unit_price " +
                            "FROM operation_supplies os JOIN supplies s ON s.supply_id = os.supply_id " +
                            "WHERE os.operation_id = @op FOR UPDATE", DbConnectionHelper.Param("@op", operationId))))
                        {
                            adapter.Fill(items);
                        }

                        // 3. Перевірка достатності всіх матеріалів до будь-яких змін
                        List<string> shortages = new List<string>();
                        foreach (DataRow item in items.Rows)
                        {
                            decimal need = Convert.ToDecimal(item["planned_qty"]);
                            decimal have = Convert.ToDecimal(item["stock_qty"]);
                            if (need > have)
                                shortages.Add("• " + item["supply_name"] + ": потрібно " + need.ToString("N3") + ", є " +
                                              have.ToString("N3") + " " + item["unit"]);
                        }
                        if (shortages.Count > 0)
                        {
                            transaction.Rollback();
                            message = "Недостатньо матеріалів на складі:\n" + string.Join("\n", shortages);
                            return false;
                        }

                        // 4. Списання: рух матеріалу за поточною ціною (вона фіксується в unit_price_at_tx)
                        foreach (DataRow item in items.Rows)
                        {
                            Command(connection, transaction,
                                "INSERT INTO stock_transactions (supply_id, tx_type, qty, unit_price_at_tx, tx_date, operation_id, plot_id, account_id, comment_text) " +
                                "VALUES (@supply, @type, @qty, @price, NOW(), @op, @plot, @account, @comment)",
                                DbConnectionHelper.Param("@supply", item["supply_id"]), DbConnectionHelper.Param("@type", WriteOff),
                                DbConnectionHelper.Param("@qty", item["planned_qty"]), DbConnectionHelper.Param("@price", item["unit_price"]),
                                DbConnectionHelper.Param("@op", operationId), DbConnectionHelper.Param("@plot", op["plot_id"]),
                                DbConnectionHelper.Param("@account", accountId),
                                DbConnectionHelper.Param("@comment", "Виконання роботи №" + operationId)).ExecuteNonQuery();

                            Command(connection, transaction,
                                "UPDATE supplies SET stock_qty = stock_qty - @qty WHERE supply_id = @supply",
                                DbConnectionHelper.Param("@qty", item["planned_qty"]),
                                DbConnectionHelper.Param("@supply", item["supply_id"])).ExecuteNonQuery();
                        }

                        // 5. Позначаємо роботу як завершену, звільняємо техніку
                        Command(connection, transaction,
                            "UPDATE field_operations SET op_status = 'Завершено', stock_written_off = 1, completed_at = NOW() " +
                            "WHERE operation_id = @op", DbConnectionHelper.Param("@op", operationId)).ExecuteNonQuery();

                        if (op["equipment_id"] != DBNull.Value)
                        {
                            Command(connection, transaction,
                                "UPDATE equipment SET tech_state = 'Доступна' WHERE equipment_id = @eq AND tech_state = 'На роботі'",
                                DbConnectionHelper.Param("@eq", op["equipment_id"])).ExecuteNonQuery();
                        }

                        transaction.Commit();
                        message = "Роботу завершено. Списано матеріалів: " + items.Rows.Count + ".";
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
