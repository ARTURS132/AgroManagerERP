using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;
using AgroManagerERP.Reports;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Паспорт земельної ділянки: параметри, короткий перегляд та експорт у Excel (ClosedXML).
    /// </summary>
    public partial class FieldPassportForm : Form
    {
        private readonly int initialPlotId;

        public FieldPassportForm() : this(0)
        {
        }

        public FieldPassportForm(int plotId)
        {
            initialPlotId = plotId;
            InitializeComponent();
        }

        private void FieldPassportForm_Load(object sender, EventArgs e)
        {
            numPassportTo.Value = DateTime.Today.Year;
            numPassportFrom.Value = DateTime.Today.Year - 2;
            try
            {
                UiStyle.BindPlots(cbPassportPlot, null);
                if (initialPlotId > 0)
                    cbPassportPlot.SelectedValue = initialPlotId;
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
            ShowPreview();
        }

        private void PassportParams_Changed(object sender, EventArgs e)
        {
            ShowPreview();
        }

        private bool ValidateParams()
        {
            if (UiStyle.SelectedId(cbPassportPlot) == 0)
            {
                UiStyle.Warning("Виберіть земельну ділянку.");
                return false;
            }
            if (numPassportFrom.Value > numPassportTo.Value)
            {
                UiStyle.Warning("Початковий рік періоду більший за кінцевий.");
                return false;
            }
            return true;
        }

        private void btnPreviewPassport_Click(object sender, EventArgs e)
        {
            if (ValidateParams())
                ShowPreview();
        }

        // Короткий зміст паспорта перед експортом
        private void ShowPreview()
        {
            int plot = UiStyle.SelectedId(cbPassportPlot);
            if (plot == 0 || numPassportFrom.Value > numPassportTo.Value)
            {
                rtbPassportPreview.Text = "Виберіть поле та коректний період.";
                return;
            }
            int from = (int)numPassportFrom.Value, to = (int)numPassportTo.Value;
            try
            {
                DataTable counts = DbConnectionHelper.Select(
                    "SELECT (SELECT COUNT(*) FROM crop_seasons WHERE plot_id = @p AND season_year BETWEEN @from AND @to) AS seasons, " +
                    "(SELECT COUNT(*) FROM field_operations WHERE plot_id = @p AND op_year BETWEEN @from AND @to AND op_status = 'Завершено') AS works, " +
                    "(SELECT COUNT(*) FROM harvest_batches WHERE plot_id = @p AND harvest_year BETWEEN @from AND @to) AS batches",
                    DbConnectionHelper.Param("@p", plot), DbConnectionHelper.Param("@from", from), DbConnectionHelper.Param("@to", to));
                DataRow c = counts.Rows[0];

                // Як і в Excel: собівартість лише за роки, де є і фактичні витрати, і врожай
                decimal totalCost = 0, totalHarvest = 0, fullCost = 0, fullHarvest = 0;
                StringBuilder years = new StringBuilder();
                for (int year = from; year <= to; year++)
                {
                    CostSummary s = CostReport.Load(plot, year, 0);
                    totalCost += s.TotalCost;
                    totalHarvest += s.HarvestT;
                    if (s.CanCalculateCost)
                    {
                        fullCost += s.TotalCost;
                        fullHarvest += s.HarvestT;
                    }
                    years.AppendLine("  " + year + ": витрати " + s.TotalCost.ToString("N2") + " грн, урожай " + s.HarvestT.ToString("N3") +
                                     " т, собівартість " + (s.CanCalculateCost ? s.CostPerTon.ToString("N2") + " грн/т" : "— недостатньо даних"));
                }

                StringBuilder text = new StringBuilder();
                text.AppendLine("Паспорт земельної ділянки " + cbPassportPlot.Text);
                text.AppendLine("Період: " + from + "–" + to + " рр.");
                text.AppendLine();
                text.AppendLine("Розділи файлу Excel:");
                text.AppendLine("  1. Загальна інформація про ділянку");
                text.AppendLine("  2. Історія посівів — записів: " + c["seasons"]);
                text.AppendLine("  3. Історія виконаних робіт — записів: " + c["works"]);
                text.AppendLine("  4. Використані матеріали (за ціною списання)");
                text.AppendLine("  5. Урожайність — партій: " + c["batches"]);
                text.AppendLine("  6. Економічні показники");
                text.AppendLine();
                text.AppendLine("Економічні показники за роками:");
                text.Append(years);
                text.AppendLine();
                text.AppendLine("Фактичні витрати за період: " + totalCost.ToString("N2") + " грн");
                text.AppendLine("Зібрано врожаю: " + totalHarvest.ToString("N3") + " т");
                text.AppendLine(fullHarvest > 0
                    ? "Собівартість 1 т за роки з повними даними: " + (fullCost / fullHarvest).ToString("N2") + " грн"
                    : "Собівартість 1 т: " + CostAnalysisForm.NoDataMessage);
                rtbPassportPreview.Text = text.ToString();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnExportPassport_Click(object sender, EventArgs e)
        {
            if (!ValidateParams())
                return;
            int plot = UiStyle.SelectedId(cbPassportPlot);
            string fieldNo = cbPassportPlot.Text.Split(' ')[0].Replace("№", "");
            saveFileDialog.FileName = "Паспорт_поля_" + fieldNo + "_" + numPassportFrom.Value + "-" + numPassportTo.Value + ".xlsx";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                FieldPassportExporter.Export(saveFileDialog.FileName, plot, (int)numPassportFrom.Value, (int)numPassportTo.Value);
                Cursor = Cursors.Default;
                if (chkOpenAfterExport.Checked)
                    Process.Start(saveFileDialog.FileName);
                else
                    UiStyle.Info("Паспорт поля збережено:\n" + saveFileDialog.FileName);
            }
            catch (IOException ex)
            {
                Cursor = Cursors.Default;
                UiStyle.Error("Не вдалося зберегти файл. Можливо, його відкрито в Excel.\n" + ex.Message);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                UiStyle.DbError(ex);
            }
        }

        private void btnClosePassport_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
