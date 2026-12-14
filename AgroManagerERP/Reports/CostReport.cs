using System;
using System.Data;
using AgroManagerERP.Data;

namespace AgroManagerERP.Reports
{
    /// <summary>Підсумки собівартості для поля / року / посіву.</summary>
    public class CostSummary
    {
        public decimal SeedCost, FertCost, FuelCost, OtherMaterialCost;
        public decimal MachineCost, OtherOperationCost;
        public decimal HarvestT, SownArea;

        // Інші витрати = інші матеріали (ЗЗР, запчастини...) + інші витрати робіт
        public decimal OtherCost { get { return OtherMaterialCost + OtherOperationCost; } }

        public decimal TotalCost
        {
            get { return SeedCost + FertCost + FuelCost + MachineCost + OtherCost; }
        }

        public bool HasHarvest { get { return HarvestT > 0; } }

        // Собівартість має сенс, лише коли є і врожай, і зафіксовані фактичні витрати
        public bool CanCalculateCost { get { return HarvestT > 0 && TotalCost > 0; } }

        // Урожайність, т/га (без ділення на нуль)
        public decimal YieldPerHa { get { return SownArea > 0 ? HarvestT / SownArea : 0m; } }

        // Собівартість 1 т = загальні фактичні витрати / маса врожаю (без ділення на нуль)
        public decimal CostPerTon { get { return HarvestT > 0 ? TotalCost / HarvestT : 0m; } }
    }

    /// <summary>
    /// Розрахунок собівартості врожаю агрегатними SQL-запитами.
    /// Витрати та врожай агрегуються ОКРЕМО в підзапитах, а вже потім об'єднуються
    /// через LEFT JOIN за plot_id. Якщо з'єднати таблиці напряму (роботи × списання × партії врожаю),
    /// кожна сума повторилася б стільки разів, скільки рядків у іншій таблиці.
    /// </summary>
    public static class CostReport
    {
        // @season = 0 — усі посіви поля за рік; інакше — конкретний посів
        private const string SeasonSql =
            "SELECT " +
            "  COALESCE(m.seed_cost, 0) AS seed_cost, COALESCE(m.fert_cost, 0) AS fert_cost, " +
            "  COALESCE(m.fuel_cost, 0) AS fuel_cost, COALESCE(m.other_mat, 0) AS other_mat, " +
            "  COALESCE(o.machine, 0) AS machine, COALESCE(o.other_op, 0) AS other_op, " +
            "  COALESCE(h.harvest_t, 0) AS harvest_t, COALESCE(a.sown_area, 0) AS sown_area " +
            "FROM land_plots p " +
            // (1) Фактичні витрати матеріалів: лише СПИСАННЯ за ЗАВЕРШЕНИМИ роботами,
            //     вартість — за ціною на момент списання (unit_price_at_tx), розподіл за категорією матеріалу
            "LEFT JOIN ( " +
            "  SELECT fo.plot_id, " +
            "    SUM(CASE WHEN s.category = 'Насіння' THEN t.qty * t.unit_price_at_tx ELSE 0 END) AS seed_cost, " +
            "    SUM(CASE WHEN s.category = 'Добрива' THEN t.qty * t.unit_price_at_tx ELSE 0 END) AS fert_cost, " +
            "    SUM(CASE WHEN s.category = 'Пальне'  THEN t.qty * t.unit_price_at_tx ELSE 0 END) AS fuel_cost, " +
            "    SUM(CASE WHEN s.category NOT IN ('Насіння', 'Добрива', 'Пальне') THEN t.qty * t.unit_price_at_tx ELSE 0 END) AS other_mat " +
            "  FROM stock_transactions t " +
            "  JOIN field_operations fo ON fo.operation_id = t.operation_id " +
            "  JOIN supplies s ON s.supply_id = t.supply_id " +
            "  WHERE t.tx_type = 'Списання' AND fo.op_status = 'Завершено' " +
            "    AND fo.plot_id = @plot AND fo.op_year = @year AND (@season = 0 OR fo.season_id = @season) " +
            "  GROUP BY fo.plot_id " +
            ") m ON m.plot_id = p.plot_id " +
            // (2) Витрати на техніку та інші витрати завершених робіт (планові роботи не враховуються)
            "LEFT JOIN ( " +
            "  SELECT plot_id, SUM(machine_cost) AS machine, SUM(other_cost) AS other_op " +
            "  FROM field_operations " +
            "  WHERE op_status = 'Завершено' AND plot_id = @plot AND op_year = @year AND (@season = 0 OR season_id = @season) " +
            "  GROUP BY plot_id " +
            ") o ON o.plot_id = p.plot_id " +
            // (3) Зібраний урожай
            "LEFT JOIN ( " +
            "  SELECT plot_id, SUM(gross_t) AS harvest_t FROM harvest_batches " +
            "  WHERE plot_id = @plot AND harvest_year = @year AND (@season = 0 OR season_id = @season) " +
            "  GROUP BY plot_id " +
            ") h ON h.plot_id = p.plot_id " +
            // (4) Фактично засіяна площа (скасовані посіви не враховуються)
            "LEFT JOIN ( " +
            "  SELECT plot_id, SUM(sown_area_ha) AS sown_area FROM crop_seasons " +
            "  WHERE season_status <> 'Скасовано' AND plot_id = @plot AND season_year = @year AND (@season = 0 OR season_id = @season) " +
            "  GROUP BY plot_id " +
            ") a ON a.plot_id = p.plot_id " +
            "WHERE p.plot_id = @plot";

        public static CostSummary Load(int plotId, int year, int seasonId)
        {
            DataTable table = DbConnectionHelper.Select(SeasonSql,
                DbConnectionHelper.Param("@plot", plotId),
                DbConnectionHelper.Param("@year", year),
                DbConnectionHelper.Param("@season", seasonId));

            CostSummary summary = new CostSummary();
            if (table.Rows.Count == 0)
                return summary;

            DataRow row = table.Rows[0];
            summary.SeedCost = Convert.ToDecimal(row["seed_cost"]);
            summary.FertCost = Convert.ToDecimal(row["fert_cost"]);
            summary.FuelCost = Convert.ToDecimal(row["fuel_cost"]);
            summary.OtherMaterialCost = Convert.ToDecimal(row["other_mat"]);
            summary.MachineCost = Convert.ToDecimal(row["machine"]);
            summary.OtherOperationCost = Convert.ToDecimal(row["other_op"]);
            summary.HarvestT = Convert.ToDecimal(row["harvest_t"]);
            summary.SownArea = Convert.ToDecimal(row["sown_area"]);
            return summary;
        }

        /// <summary>
        /// Зведення по всіх полях за рік: окремі підзапити з GROUP BY plot_id для матеріалів, робіт,
        /// врожаю та культур, об'єднані LEFT JOIN. Собівартість рахується лише там, де є і врожай, і фактичні витрати.
        /// </summary>
        public static DataTable LoadYearSummary(int year)
        {
            return DbConnectionHelper.Select(
                "SELECT CONCAT('№', p.field_no, ' ', p.field_name) AS `Поле`, " +
                "  COALESCE(c.crops, '—') AS `Культури`, " +
                "  COALESCE(m.material_cost, 0) AS `Матеріали, грн`, " +
                "  COALESCE(o.operation_cost, 0) AS `Техніка та інше, грн`, " +
                "  COALESCE(m.material_cost, 0) + COALESCE(o.operation_cost, 0) AS `Усього витрат, грн`, " +
                "  COALESCE(h.harvest_t, 0) AS `Урожай, т`, " +
                "  CASE WHEN COALESCE(h.harvest_t, 0) > 0 AND COALESCE(m.material_cost, 0) + COALESCE(o.operation_cost, 0) > 0 " +
                "       THEN (COALESCE(m.material_cost, 0) + COALESCE(o.operation_cost, 0)) / h.harvest_t END AS `Собівартість, грн/т` " +
                "FROM land_plots p " +
                "LEFT JOIN (SELECT fo.plot_id, SUM(t.qty * t.unit_price_at_tx) AS material_cost " +
                "           FROM stock_transactions t JOIN field_operations fo ON fo.operation_id = t.operation_id " +
                "           WHERE t.tx_type = 'Списання' AND fo.op_status = 'Завершено' AND fo.op_year = @year " +
                "           GROUP BY fo.plot_id) m ON m.plot_id = p.plot_id " +
                "LEFT JOIN (SELECT plot_id, SUM(machine_cost + other_cost) AS operation_cost FROM field_operations " +
                "           WHERE op_status = 'Завершено' AND op_year = @year GROUP BY plot_id) o ON o.plot_id = p.plot_id " +
                "LEFT JOIN (SELECT plot_id, SUM(gross_t) AS harvest_t FROM harvest_batches " +
                "           WHERE harvest_year = @year GROUP BY plot_id) h ON h.plot_id = p.plot_id " +
                "LEFT JOIN (SELECT cs.plot_id, GROUP_CONCAT(DISTINCT cc.crop_name ORDER BY cc.crop_name SEPARATOR ', ') AS crops " +
                "           FROM crop_seasons cs JOIN crop_catalog cc ON cc.crop_id = cs.crop_id " +
                "           WHERE cs.season_year = @year AND cs.season_status <> 'Скасовано' GROUP BY cs.plot_id) c ON c.plot_id = p.plot_id " +
                "WHERE m.plot_id IS NOT NULL OR o.plot_id IS NOT NULL OR h.plot_id IS NOT NULL " +
                "ORDER BY CAST(p.field_no AS UNSIGNED)",
                DbConnectionHelper.Param("@year", year));
        }
    }
}
