using System;
using System.Data;
using AgroManagerERP.Data;
using ClosedXML.Excel;

namespace AgroManagerERP.Reports
{
    /// <summary>
    /// Експорт паспорта земельної ділянки в Excel (ClosedXML).
    /// Один аркуш, шість розділів: загальна інформація, посіви, роботи, матеріали, урожайність, економіка.
    /// </summary>
    public static class FieldPassportExporter
    {
        private static readonly XLColor SectionGreen = XLColor.FromArgb(34, 85, 51);    // темно-зелений
        private static readonly XLColor HeaderGreen = XLColor.FromArgb(198, 224, 180);  // світло-зелений
        private static readonly XLColor TotalGreen = XLColor.FromArgb(226, 239, 218);
        private const string MoneyFormat = "#,##0.00\" ₴\"";
        private const string QtyFormat = "#,##0.000";
        private const string DateFormat = "dd.mm.yyyy";
        private const int Width = 7;   // кількість колонок у таблицях
        private const string NoData = "Недостатньо даних для розрахунку собівартості";

        public static void Export(string path, int plotId, int yearFrom, int yearTo)
        {
            DataRow plot = DbConnectionHelper.Select("SELECT * FROM land_plots WHERE plot_id = @p",
                DbConnectionHelper.Param("@p", plotId)).Rows[0];

            using (XLWorkbook book = new XLWorkbook())
            {
                IXLWorksheet sheet = book.Worksheets.Add("Паспорт поля");
                sheet.Style.Font.FontName = "Calibri";
                sheet.Style.Font.FontSize = 11;
                int row = 1;

                // ---------- Шапка ----------
                sheet.Cell(row, 1).Value = "AgroManager ERP";
                sheet.Cell(row, 1).Style.Font.SetBold().Font.SetFontSize(16).Font.SetFontColor(SectionGreen);
                row++;
                sheet.Cell(row, 1).Value = "Паспорт земельної ділянки";
                sheet.Cell(row, 1).Style.Font.SetBold().Font.SetFontSize(14);
                row++;
                sheet.Cell(row, 1).Value = "Період: " + yearFrom + "–" + yearTo + " рр.   Дата формування: " +
                                           DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                sheet.Cell(row, 1).Style.Font.SetItalic().Font.SetFontColor(XLColor.Gray);
                row += 2;

                // ---------- 1. Загальна інформація ----------
                row = Section(sheet, row, "1. Загальна інформація");
                string[,] info =
                {
                    { "Номер і назва поля", "№" + plot["field_no"] + " «" + plot["field_name"] + "»" },
                    { "Кадастровий номер", plot["cadastral_no"].ToString() },
                    { "Площа, га", Convert.ToDecimal(plot["area_ha"]).ToString("N2") },
                    { "Тип ґрунту", plot["soil_type"].ToString() },
                    { "Форма користування", plot["tenure_type"] + LeaseText(plot) },
                    { "Власник", plot["owner_name"].ToString() }
                };
                for (int i = 0; i < info.GetLength(0); i++)
                {
                    sheet.Cell(row, 1).Value = info[i, 0];
                    sheet.Cell(row, 1).Style.Font.SetBold().Fill.SetBackgroundColor(HeaderGreen);
                    sheet.Cell(row, 2).Value = info[i, 1];
                    sheet.Range(row, 2, row, 4).Merge();
                    sheet.Range(row, 1, row, 4).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                        .Border.SetInsideBorder(XLBorderStyleValues.Thin);
                    row++;
                }
                row++;

                DataTable seasons = DbConnectionHelper.Select(
                    "SELECT cs.season_year, cc.crop_name, cs.sown_area_ha, cs.sowing_date, cs.season_status " +
                    "FROM crop_seasons cs JOIN crop_catalog cc ON cc.crop_id = cs.crop_id " +
                    "WHERE cs.plot_id = @p AND cs.season_year BETWEEN @from AND @to ORDER BY cs.season_year, cc.crop_name",
                    P(plotId), From(yearFrom), To(yearTo));

                // ---------- 2. Історія посівів ----------
                row = Section(sheet, row, "2. Історія посівів");
                int start = row;
                row = Header(sheet, row, "Рік", "Культура", "Площа посіву, га", "Дата посіву", "Статус");
                foreach (DataRow r in seasons.Rows)
                {
                    sheet.Cell(row, 1).Value = Convert.ToInt32(r["season_year"]);
                    sheet.Cell(row, 2).Value = r["crop_name"].ToString();
                    Number(sheet.Cell(row, 3), r["sown_area_ha"], "#,##0.00");
                    DateCell(sheet.Cell(row, 4), r["sowing_date"]);
                    sheet.Cell(row, 5).Value = r["season_status"].ToString();
                    row++;
                }
                row = EndTable(sheet, start, row, seasons.Rows.Count, 5);

                // ---------- 3. Історія робіт ----------
                DataTable operations = DbConnectionHelper.Select(
                    "SELECT fo.start_date, fo.op_type, COALESCE(e.eq_name, '—') AS eq_name, fo.worked_area_ha, fo.op_status, " +
                    "  CASE WHEN fo.op_status = 'Завершено' THEN fo.machine_cost + fo.other_cost + " +
                    "       COALESCE((SELECT SUM(t.qty * t.unit_price_at_tx) FROM stock_transactions t " +
                    "                 WHERE t.operation_id = fo.operation_id AND t.tx_type = 'Списання'), 0) " +
                    "  ELSE 0 END AS actual_cost " +
                    "FROM field_operations fo LEFT JOIN equipment e ON e.equipment_id = fo.equipment_id " +
                    "WHERE fo.plot_id = @p AND fo.op_year BETWEEN @from AND @to ORDER BY fo.start_date",
                    P(plotId), From(yearFrom), To(yearTo));

                row = Section(sheet, row, "3. Історія робіт");
                start = row;
                row = Header(sheet, row, "Дата", "Вид роботи", "Техніка", "Площа обробки, га", "Статус", "Фактичні витрати");
                decimal operationsTotal = 0;
                foreach (DataRow r in operations.Rows)
                {
                    DateCell(sheet.Cell(row, 1), r["start_date"]);
                    sheet.Cell(row, 2).Value = r["op_type"].ToString();
                    sheet.Cell(row, 3).Value = r["eq_name"].ToString();
                    Number(sheet.Cell(row, 4), r["worked_area_ha"], "#,##0.00");
                    sheet.Cell(row, 5).Value = r["op_status"].ToString();
                    Number(sheet.Cell(row, 6), r["actual_cost"], MoneyFormat);
                    operationsTotal += Convert.ToDecimal(r["actual_cost"]);
                    row++;
                }
                row = TotalRow(sheet, row, "Разом фактичних витрат на роботи", 6, operationsTotal);
                row = EndTable(sheet, start, row, operations.Rows.Count, 6);

                // ---------- 4. Використані матеріали (за ціною на момент списання) ----------
                DataTable materials = DbConnectionHelper.Select(
                    "SELECT s.supply_name, s.category, SUM(t.qty) AS qty, s.unit, t.unit_price_at_tx AS price, " +
                    "       SUM(t.qty * t.unit_price_at_tx) AS total " +
                    "FROM stock_transactions t " +
                    "JOIN supplies s ON s.supply_id = t.supply_id " +
                    "JOIN field_operations fo ON fo.operation_id = t.operation_id " +
                    // ті самі дані, що й у собівартості: списання за завершеними роботами поля
                    "WHERE t.tx_type = 'Списання' AND fo.op_status = 'Завершено' AND fo.plot_id = @p " +
                    "  AND fo.op_year BETWEEN @from AND @to " +
                    "GROUP BY s.supply_id, s.supply_name, s.category, s.unit, t.unit_price_at_tx " +
                    "ORDER BY s.category, s.supply_name",
                    P(plotId), From(yearFrom), To(yearTo));

                row = Section(sheet, row, "4. Використані матеріали");
                start = row;
                row = Header(sheet, row, "Матеріал", "Категорія", "Кількість", "Од.", "Ціна", "Загальна вартість");
                decimal materialsTotal = 0;
                foreach (DataRow r in materials.Rows)
                {
                    sheet.Cell(row, 1).Value = r["supply_name"].ToString();
                    sheet.Cell(row, 2).Value = r["category"].ToString();
                    Number(sheet.Cell(row, 3), r["qty"], QtyFormat);
                    sheet.Cell(row, 4).Value = r["unit"].ToString();
                    Number(sheet.Cell(row, 5), r["price"], MoneyFormat);
                    Number(sheet.Cell(row, 6), r["total"], MoneyFormat);
                    materialsTotal += Convert.ToDecimal(r["total"]);
                    row++;
                }
                row = TotalRow(sheet, row, "Разом матеріалів", 6, materialsTotal);
                row = EndTable(sheet, start, row, materials.Rows.Count, 6);

                // ---------- 5. Врожайність ----------
                DataTable harvest = DbConnectionHelper.Select(
                    "SELECT cc.crop_name, hb.harvest_date, hb.gross_t, hb.moisture_pct, hb.quality_class, " +
                    "       hb.gross_t / NULLIF(cs.sown_area_ha, 0) AS yield_t_ha " +
                    "FROM harvest_batches hb JOIN crop_catalog cc ON cc.crop_id = hb.crop_id " +
                    "LEFT JOIN crop_seasons cs ON cs.season_id = hb.season_id " +
                    "WHERE hb.plot_id = @p AND hb.harvest_year BETWEEN @from AND @to ORDER BY hb.harvest_date",
                    P(plotId), From(yearFrom), To(yearTo));

                row = Section(sheet, row, "5. Врожайність");
                start = row;
                row = Header(sheet, row, "Культура", "Дата збирання", "Маса, т", "Вологість, %", "Клас якості", "Урожайність, т/га");
                decimal harvestTotal = 0;
                foreach (DataRow r in harvest.Rows)
                {
                    sheet.Cell(row, 1).Value = r["crop_name"].ToString();
                    DateCell(sheet.Cell(row, 2), r["harvest_date"]);
                    Number(sheet.Cell(row, 3), r["gross_t"], QtyFormat);
                    Number(sheet.Cell(row, 4), r["moisture_pct"], "0.00");
                    sheet.Cell(row, 5).Value = r["quality_class"].ToString();
                    if (r["yield_t_ha"] != DBNull.Value)
                        Number(sheet.Cell(row, 6), r["yield_t_ha"], "0.00");
                    else
                        sheet.Cell(row, 6).Value = "—";
                    harvestTotal += Convert.ToDecimal(r["gross_t"]);
                    row++;
                }
                row = TotalRow(sheet, row, "Разом зібрано, т", 3, harvestTotal, QtyFormat);
                row = EndTable(sheet, start, row, harvest.Rows.Count, 6);

                // ---------- 6. Економічні показники (окремо за кожен рік періоду) ----------
                // Собівартість рахується лише за роки, де є і фактичні витрати, і врожай,
                // щоб урожай одного року не ділився на витрати іншого.
                row = Section(sheet, row, "6. Економічні показники");
                start = row;
                row = Header(sheet, row, "Рік", "Фактичні витрати", "Зібрано, т", "Собівартість 1 т");
                decimal fullCost = 0, fullHarvest = 0, allCost = 0, allHarvest = 0;
                for (int year = yearFrom; year <= yearTo; year++)
                {
                    CostSummary s = CostReport.Load(plotId, year, 0);
                    allCost += s.TotalCost;
                    allHarvest += s.HarvestT;
                    sheet.Cell(row, 1).Value = year;
                    Number(sheet.Cell(row, 2), s.TotalCost, MoneyFormat);
                    Number(sheet.Cell(row, 3), s.HarvestT, QtyFormat);
                    if (s.CanCalculateCost)
                    {
                        Number(sheet.Cell(row, 4), s.CostPerTon, MoneyFormat);
                        fullCost += s.TotalCost;
                        fullHarvest += s.HarvestT;
                    }
                    else
                        sheet.Cell(row, 4).Value = NoData;
                    row++;
                }
                sheet.Cell(row, 1).Value = "Разом за період";
                Number(sheet.Cell(row, 2), allCost, MoneyFormat);
                Number(sheet.Cell(row, 3), allHarvest, QtyFormat);
                if (fullHarvest > 0)
                    Number(sheet.Cell(row, 4), fullCost / fullHarvest, MoneyFormat);
                else
                    sheet.Cell(row, 4).Value = NoData;
                sheet.Range(row, 1, row, 4).Style.Fill.SetBackgroundColor(TotalGreen).Font.SetBold();
                row++;
                row = EndTable(sheet, start, row, yearTo - yearFrom + 1, 4);
                sheet.Cell(row - 1, 1).Value = "Собівартість за період — лише за роки, де є і витрати завершених робіт, і зібраний урожай.";
                sheet.Cell(row - 1, 1).Style.Font.SetItalic();

                row += 2;
                sheet.Cell(row, 1).Value = "Документ сформовано програмою AgroManager ERP (навчальний проєкт, демонстраційні дані).";
                sheet.Cell(row, 1).Style.Font.SetItalic().Font.SetFontColor(XLColor.Gray);

                // Автоматична ширина колонок і параметри друку
                sheet.Columns().AdjustToContents();
                for (int c = 1; c <= Width; c++)
                {
                    // довгі рядки шапки та підпису не повинні робити колонки надто широкими
                    if (sheet.Column(c).Width > 42)
                        sheet.Column(c).Width = 42;
                }
                sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
                sheet.PageSetup.FitToPages(1, 0);
                book.SaveAs(path);
            }
        }

        // ---------- Допоміжні методи оформлення ----------

        private static int Section(IXLWorksheet sheet, int row, string title)
        {
            sheet.Cell(row, 1).Value = title;
            IXLRange range = sheet.Range(row, 1, row, Width);
            range.Style.Fill.SetBackgroundColor(SectionGreen).Font.SetBold().Font.SetFontColor(XLColor.White);
            return row + 1;
        }

        private static int Header(IXLWorksheet sheet, int row, params string[] titles)
        {
            for (int i = 0; i < titles.Length; i++)
                sheet.Cell(row, i + 1).Value = titles[i];
            IXLRange range = sheet.Range(row, 1, row, titles.Length);
            range.Style.Fill.SetBackgroundColor(HeaderGreen).Font.SetBold();
            range.Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin).Border.SetInsideBorder(XLBorderStyleValues.Thin);
            return row + 1;
        }

        // Тонкі межі всієї таблиці (від заголовка до останнього рядка); якщо записів немає — «Немає даних»
        private static int EndTable(IXLWorksheet sheet, int start, int row, int dataRows, int columns)
        {
            if (dataRows == 0)
            {
                sheet.Cell(row, 1).Value = "Немає даних за вибраний період";
                sheet.Cell(row, 1).Style.Font.SetItalic();
                row++;
            }
            sheet.Range(start, 1, row - 1, columns).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
            return row + 1;
        }

        private static int TotalRow(IXLWorksheet sheet, int row, string title, int column, decimal value, string format = MoneyFormat)
        {
            sheet.Cell(row, 1).Value = title;
            Number(sheet.Cell(row, column), value, format);
            sheet.Range(row, 1, row, column).Style.Fill.SetBackgroundColor(TotalGreen).Font.SetBold();
            return row + 1;
        }

        private static int KeyValue(IXLWorksheet sheet, int row, string title, decimal value, string format)
        {
            sheet.Cell(row, 1).Value = title;
            sheet.Cell(row, 1).Style.Font.SetBold().Fill.SetBackgroundColor(HeaderGreen);
            Number(sheet.Cell(row, 2), value, format);
            sheet.Range(row, 1, row, 2).Style.Border.SetOutsideBorder(XLBorderStyleValues.Thin)
                .Border.SetInsideBorder(XLBorderStyleValues.Thin);
            return row + 1;
        }

        private static void Number(IXLCell cell, object value, string format)
        {
            cell.Value = Convert.ToDouble(value);
            cell.Style.NumberFormat.Format = format;
        }

        private static void DateCell(IXLCell cell, object value)
        {
            if (value == DBNull.Value)
            {
                cell.Value = "—";
                return;
            }
            cell.Value = Convert.ToDateTime(value);
            cell.Style.NumberFormat.Format = DateFormat;
        }

        private static string LeaseText(DataRow plot)
        {
            if (plot["lease_start"] == DBNull.Value || plot["lease_end"] == DBNull.Value)
                return "";
            return " (з " + Convert.ToDateTime(plot["lease_start"]).ToString("dd.MM.yyyy") + " по " +
                   Convert.ToDateTime(plot["lease_end"]).ToString("dd.MM.yyyy") + ")";
        }

        private static MySql.Data.MySqlClient.MySqlParameter P(int plotId) { return DbConnectionHelper.Param("@p", plotId); }
        private static MySql.Data.MySqlClient.MySqlParameter From(int year) { return DbConnectionHelper.Param("@from", year); }
        private static MySql.Data.MySqlClient.MySqlParameter To(int year) { return DbConnectionHelper.Param("@to", year); }
    }
}
