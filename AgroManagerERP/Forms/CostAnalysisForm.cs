using System;
using System.Data;
using System.Text;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;
using AgroManagerERP.Reports;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Собівартість урожаю: фактичні витрати завершених робіт / зібраний урожай.
    /// SQL-запити з поясненнями — у Reports/CostReport.cs.
    /// </summary>
    public partial class CostAnalysisForm : Form
    {
        public const string NoDataMessage = "Недостатньо даних для розрахунку собівартості";
        private bool loading = true;

        public CostAnalysisForm()
        {
            InitializeComponent();
        }

        private void CostAnalysisForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvYearSummary);
            numCostYear.Value = DateTime.Today.Year;
            numSummaryYear.Value = DateTime.Today.Year;
            try
            {
                UiStyle.BindPlots(cbCostPlot, null);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            loading = false;
            ResetResult();
        }

        // Зміна поля чи року — оновлюється список посівів цього поля за рік
        private void CostSelection_Changed(object sender, EventArgs e)
        {
            if (loading)
                return;
            ResetResult();
            int plot = UiStyle.SelectedId(cbCostPlot);
            if (plot == 0)
                return;
            try
            {
                UiStyle.BindCombo(cbCostSeason,
                    "SELECT cs.season_id AS id, CONCAT(c.crop_name, ' · ', cs.sown_area_ha, ' га (', cs.season_status, ')') AS title " +
                    "FROM crop_seasons cs JOIN crop_catalog c ON c.crop_id = cs.crop_id " +
                    "WHERE cs.plot_id = @plot AND cs.season_year = @year AND cs.season_status <> 'Скасовано' ORDER BY c.crop_name",
                    "— усі посіви поля за рік —",
                    DbConnectionHelper.Param("@plot", plot),
                    DbConnectionHelper.Param("@year", (int)numCostYear.Value));
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ResetResult()
        {
            foreach (Label value in new[] { lblCostSeed, lblCostFert, lblCostFuel, lblCostMachine, lblCostOther, lblCostTotal,
                                            lblCostHarvest, lblCostArea, lblCostYield, lblCostPerTon })
                value.Text = "—";
            rtbCostExplanation.Text = "Виберіть поле, рік і (за потреби) конкретний посів, потім натисніть «Розрахувати».";
        }

        private void btnCalculateCost_Click(object sender, EventArgs e)
        {
            int plot = UiStyle.SelectedId(cbCostPlot);
            if (plot == 0)
            {
                UiStyle.Warning("Виберіть земельну ділянку.");
                return;
            }
            try
            {
                CostSummary s = CostReport.Load(plot, (int)numCostYear.Value, UiStyle.SelectedId(cbCostSeason));
                lblCostSeed.Text = Money(s.SeedCost);
                lblCostFert.Text = Money(s.FertCost);
                lblCostFuel.Text = Money(s.FuelCost);
                lblCostMachine.Text = Money(s.MachineCost);
                lblCostOther.Text = Money(s.OtherCost);
                lblCostTotal.Text = Money(s.TotalCost);
                lblCostHarvest.Text = s.HarvestT.ToString("N3") + " т";
                lblCostArea.Text = s.SownArea > 0 ? s.SownArea.ToString("N2") + " га" : "—";
                lblCostYield.Text = s.SownArea > 0 && s.HasHarvest ? s.YieldPerHa.ToString("N2") + " т/га" : "—";

                StringBuilder text = new StringBuilder();
                text.AppendLine("Поле: " + cbCostPlot.Text + ", рік " + numCostYear.Value + ", " + cbCostSeason.Text);
                text.AppendLine();

                // Ділення на нуль неможливе: без урожаю собівартість не рахується
                if (!s.CanCalculateCost)
                {
                    lblCostPerTon.Text = NoDataMessage;
                    if (!s.HasHarvest)
                        text.AppendLine(NoDataMessage + ": за вибраний період урожай не облікований.");
                    if (s.TotalCost == 0)
                        text.AppendLine(NoDataMessage + ": немає фактичних витрат завершених робіт (заплановані роботи не враховуються).");
                }
                else
                {
                    lblCostPerTon.Text = Money(s.CostPerTon) + " / т";
                    text.AppendLine("Собівартість 1 т = загальні витрати / зібраний урожай = " +
                                    s.TotalCost.ToString("N2") + " / " + s.HarvestT.ToString("N3") + " = " +
                                    s.CostPerTon.ToString("N2") + " грн/т");
                    if (s.SownArea > 0)
                        text.AppendLine("Урожайність = " + s.HarvestT.ToString("N3") + " т / " + s.SownArea.ToString("N2") + " га = " +
                                        s.YieldPerHa.ToString("N2") + " т/га");
                }
                text.AppendLine();
                text.AppendLine("Як рахується:");
                text.AppendLine("• враховуються лише роботи зі статусом «Завершено» — планові дані з фактом не змішуються;");
                text.AppendLine("• матеріали — за ціною на момент списання зі складу, а не за поточною ціною;");
                text.AppendLine("• витрати на техніку та інші витрати беруться з картки виконаної роботи;");
                text.AppendLine("• витрати та врожай агрегуються окремими підзапитами (SUM … GROUP BY) і лише потім об'єднуються LEFT JOIN,");
                text.AppendLine("  щоб рядки руху матеріалів не «розмножували» суми.");
                rtbCostExplanation.Text = text.ToString();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private static string Money(decimal value)
        {
            return value.ToString("N2") + " грн";
        }

        private void btnBuildSummary_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable table = CostReport.LoadYearSummary((int)numSummaryYear.Value);
                dgvYearSummary.DataSource = table;
                UiStyle.FormatColumns(dgvYearSummary, "N2", "Матеріали, грн", "Техніка та інше, грн", "Усього витрат, грн", "Собівартість, грн/т");
                UiStyle.FormatColumns(dgvYearSummary, "N3", "Урожай, т");
                foreach (DataGridViewRow row in dgvYearSummary.Rows)
                {
                    if (row.Cells["Собівартість, грн/т"].Value == DBNull.Value)
                    {
                        row.Cells["Собівартість, грн/т"].Style.ForeColor = System.Drawing.Color.Gray;
                        row.Cells["Собівартість, грн/т"].Style.NullValue = "недостатньо даних";
                    }
                }
                if (table.Rows.Count == 0)
                    UiStyle.Info("За " + numSummaryYear.Value + " рік немає ні фактичних витрат, ні врожаю.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
