using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using AgroManagerERP.Data;
using MySql.Data.MySqlClient;

namespace AgroManagerERP.Helpers
{
    /// <summary>
    /// Кольори програми, оформлення таблиць, заповнення списків і стандартні повідомлення.
    /// </summary>
    public static class UiStyle
    {
        public static readonly Color DarkGreen = Color.FromArgb(34, 85, 51);
        public static readonly Color AccentGreen = Color.FromArgb(76, 140, 74);
        public static readonly Color LightGreen = Color.FromArgb(226, 239, 218);
        public static readonly Color Beige = Color.FromArgb(245, 240, 225);
        public static readonly Color LowStock = Color.FromArgb(255, 214, 214);
        public static readonly Color Attention = Color.FromArgb(255, 243, 205);

        private const string Title = "AgroManager ERP";

        // Біла таблиця з темно-зеленим заголовком
        public static void PrepareGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(210, 215, 200);
            grid.RowHeadersWidth = 24;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = DarkGreen;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(198, 224, 180);
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }

        // Числовий формат колонок (суми — 2 знаки, кількість — 3 знаки)
        public static void FormatColumns(DataGridView grid, string format, params string[] columns)
        {
            foreach (string name in columns)
            {
                if (!grid.Columns.Contains(name))
                    continue;
                grid.Columns[name].DefaultCellStyle.Format = format;
                grid.Columns[name].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        public static void HideColumns(DataGridView grid, params string[] columns)
        {
            foreach (string name in columns)
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name].Visible = false;
            }
        }

        // Заповнення ComboBox. firstItem — необов'язковий перший рядок (наприклад, «— Усі поля —») з id = 0
        public static void BindCombo(ComboBox combo, string sql, string firstItem, params MySqlParameter[] parameters)
        {
            DataTable table = DbConnectionHelper.Select(sql, parameters);   // колонки: id, title
            if (firstItem != null)
            {
                DataRow row = table.NewRow();
                row["id"] = 0;
                row["title"] = firstItem;
                table.Rows.InsertAt(row, 0);
            }
            combo.DataSource = null;
            combo.DisplayMember = "title";
            combo.ValueMember = "id";
            combo.DataSource = table;
            combo.SelectedIndex = firstItem != null ? 0 : -1;
        }

        // Список полів: «№1 · Біля ставу (52,40 га)»
        public static void BindPlots(ComboBox combo, string firstItem)
        {
            BindCombo(combo,
                "SELECT plot_id AS id, CONCAT('№', field_no, ' · ', field_name, ' (', area_ha, ' га)') AS title " +
                "FROM land_plots ORDER BY CAST(field_no AS UNSIGNED), field_no", firstItem);
        }

        public static void BindCrops(ComboBox combo, string firstItem)
        {
            BindCombo(combo, "SELECT crop_id AS id, crop_name AS title FROM crop_catalog ORDER BY crop_name", firstItem);
        }

        // Значення id з ComboBox (0, якщо нічого не вибрано)
        public static int SelectedId(ComboBox combo)
        {
            if (combo.SelectedValue == null || combo.SelectedValue is DataRowView)
                return 0;
            int id;
            return int.TryParse(combo.SelectedValue.ToString(), out id) ? id : 0;
        }

        // Значення прихованої колонки з id у поточному рядку таблиці
        public static int CurrentRowId(DataGridView grid, string idColumn)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains(idColumn))
                return 0;
            object value = grid.CurrentRow.Cells[idColumn].Value;
            return value == null || value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        // Повторне виділення рядка після оновлення таблиці
        public static void SelectRow(DataGridView grid, string idColumn, int id)
        {
            grid.ClearSelection();
            if (id == 0 || !grid.Columns.Contains(idColumn))
                return;
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (Convert.ToInt32(row.Cells[idColumn].Value) == id)
                {
                    row.Selected = true;
                    foreach (DataGridViewColumn column in grid.Columns)
                    {
                        if (column.Visible)
                        {
                            grid.CurrentCell = row.Cells[column.Index];
                            break;
                        }
                    }
                    break;
                }
            }
        }

        public static string AsText(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        public static object NullIfBlank(string text)
        {
            return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        }

        public static void Info(string text)
        {
            MessageBox.Show(text, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warning(string text)
        {
            MessageBox.Show(text, Title + " — увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Error(string text)
        {
            MessageBox.Show(text, Title + " — помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Ask(string text)
        {
            return MessageBox.Show(text, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Зрозуміле українське повідомлення про помилку бази даних
        public static void DbError(Exception ex)
        {
            MySqlException db = ex as MySqlException;
            if (db == null)
            {
                Error("Сталася помилка: " + ex.Message);
                return;
            }

            switch (db.Number)
            {
                case 0:
                case 1042:
                    Error("Немає підключення до сервера MySQL.\n\nЗапустіть MySQL у панелі XAMPP і перевірте рядок підключення в App.config.");
                    break;
                case 1045:
                    Error("Сервер MySQL відхилив логін або пароль із App.config.\nПеревірте користувача agro_app (див. README).");
                    break;
                case 1049:
                    Error("Базу даних agro_manager_erp не знайдено.\nІмпортуйте файл SQL/agro_manager_erp.sql через phpMyAdmin.");
                    break;
                case 1062:
                    Error("Запис із таким значенням уже існує (порушено унікальність).\n" + db.Message);
                    break;
                case 1153:
                    Error("Файл завеликий для налаштувань сервера (max_allowed_packet).\nЗбільште max_allowed_packet у my.ini до 64M і перезапустіть MySQL.");
                    break;
                case 1451:
                    Error("Запис неможливо видалити, бо з ним пов'язані інші дані.");
                    break;
                default:
                    Error("Помилка бази даних (код " + db.Number + "):\n" + db.Message);
                    break;
            }
        }
    }
}
