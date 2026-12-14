using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace AgroManagerERP.Data
{
    /// <summary>
    /// Відвантаження врожаю покупцям. Запис відвантаження і зменшення залишку партії — в одній транзакції.
    /// </summary>
    public static class HarvestSales
    {
        public static bool Ship(int buyerId, int batchId, DateTime date, decimal qty, decimal pricePerTon, string notes, out string message)
        {
            message = "";
            using (MySqlConnection connection = DbConnectionHelper.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // Блокуємо партію, щоб залишок не змінився між перевіркою та оновленням
                        object value = WarehouseOperations.Command(connection, transaction,
                            "SELECT available_t FROM harvest_batches WHERE batch_id = @batch FOR UPDATE",
                            DbConnectionHelper.Param("@batch", batchId)).ExecuteScalar();
                        decimal available = Convert.ToDecimal(value);

                        if (qty > available)
                        {
                            transaction.Rollback();
                            message = "Не можна відвантажити більше, ніж є в партії.\nДоступно: " + available.ToString("N3") +
                                      " т, запитано: " + qty.ToString("N3") + " т.";
                            return false;
                        }

                        decimal total = Math.Round(qty * pricePerTon, 2);   // загальна сума = тонни × ціна за тонну

                        WarehouseOperations.Command(connection, transaction,
                            "INSERT INTO harvest_shipments (buyer_id, batch_id, ship_date, qty_t, price_per_t, total_amount, notes) " +
                            "VALUES (@buyer, @batch, @date, @qty, @price, @total, @notes)",
                            DbConnectionHelper.Param("@buyer", buyerId), DbConnectionHelper.Param("@batch", batchId),
                            DbConnectionHelper.Param("@date", date.Date), DbConnectionHelper.Param("@qty", qty),
                            DbConnectionHelper.Param("@price", pricePerTon), DbConnectionHelper.Param("@total", total),
                            DbConnectionHelper.Param("@notes", notes)).ExecuteNonQuery();

                        WarehouseOperations.Command(connection, transaction,
                            "UPDATE harvest_batches SET available_t = available_t - @qty WHERE batch_id = @batch",
                            DbConnectionHelper.Param("@qty", qty), DbConnectionHelper.Param("@batch", batchId)).ExecuteNonQuery();

                        transaction.Commit();
                        message = "Відвантаження збережено. Сума: " + total.ToString("N2") + " грн.";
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

        // Скасування відвантаження повертає кількість у партію
        public static void Cancel(int shipmentId)
        {
            using (MySqlConnection connection = DbConnectionHelper.CreateConnection())
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        DataTable row = new DataTable();
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(WarehouseOperations.Command(connection, transaction,
                            "SELECT batch_id, qty_t FROM harvest_shipments WHERE shipment_id = @id FOR UPDATE",
                            DbConnectionHelper.Param("@id", shipmentId))))
                        {
                            adapter.Fill(row);
                        }

                        WarehouseOperations.Command(connection, transaction,
                            "UPDATE harvest_batches SET available_t = available_t + @qty WHERE batch_id = @batch",
                            DbConnectionHelper.Param("@qty", row.Rows[0]["qty_t"]),
                            DbConnectionHelper.Param("@batch", row.Rows[0]["batch_id"])).ExecuteNonQuery();

                        WarehouseOperations.Command(connection, transaction,
                            "DELETE FROM harvest_shipments WHERE shipment_id = @id",
                            DbConnectionHelper.Param("@id", shipmentId)).ExecuteNonQuery();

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
    }
}
