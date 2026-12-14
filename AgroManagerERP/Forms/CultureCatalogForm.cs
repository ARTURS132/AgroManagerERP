using System;
using System.Data;
using System.Windows.Forms;
using AgroManagerERP.Data;
using AgroManagerERP.Helpers;

namespace AgroManagerERP.Forms
{
    /// <summary>
    /// Довідник сільськогосподарських культур (умовні демонстраційні норми).
    /// </summary>
    public partial class CultureCatalogForm : Form
    {
        private int selectedCropId = 0;

        public CultureCatalogForm()
        {
            InitializeComponent();
        }

        private void CultureCatalogForm_Load(object sender, EventArgs e)
        {
            UiStyle.PrepareGrid(dgvCrops);
            bool admin = CurrentUser.IsAdministrator;
            btnSaveCrop.Enabled = admin;     // агроном переглядає довідник, змінює — адміністратор
            btnDeleteCrop.Enabled = admin;
            btnNewCrop.Enabled = admin;
            ClearFields();
            LoadCrops();
        }

        private void LoadCrops()
        {
            try
            {
                dgvCrops.DataSource = DbConnectionHelper.Select(
                    "SELECT c.crop_id, c.crop_name AS `Культура`, c.crop_group AS `Група`, " +
                    "c.seed_rate_kg_ha AS `Висів, кг/га`, c.fert_rate_kg_ha AS `Добрива, кг/га`, " +
                    "IF(c.no_repeat_next = 1, 'так', 'ні') AS `Заборона повтору`, " +
                    "(SELECT COUNT(*) FROM crop_seasons s WHERE s.crop_id = c.crop_id) AS `Посівів` " +
                    "FROM crop_catalog c ORDER BY c.crop_name");
                UiStyle.HideColumns(dgvCrops, "crop_id");
                UiStyle.FormatColumns(dgvCrops, "N2", "Висів, кг/га", "Добрива, кг/га");
                UiStyle.SelectRow(dgvCrops, "crop_id", selectedCropId);
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void dgvCrops_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            try
            {
                int id = UiStyle.CurrentRowId(dgvCrops, "crop_id");
                DataTable t = DbConnectionHelper.Select("SELECT * FROM crop_catalog WHERE crop_id = @id",
                    DbConnectionHelper.Param("@id", id));
                if (t.Rows.Count == 0)
                    return;
                DataRow r = t.Rows[0];
                selectedCropId = id;
                txtCropName.Text = r["crop_name"].ToString();
                cbCropGroup.Text = r["crop_group"].ToString();
                numSeedRate.Value = Convert.ToDecimal(r["seed_rate_kg_ha"]);
                numFertRate.Value = Convert.ToDecimal(r["fert_rate_kg_ha"]);
                chkNoRepeat.Checked = Convert.ToBoolean(r["no_repeat_next"]);
                txtCropNotes.Text = UiStyle.AsText(r["notes"]);
                grpCrop.Text = "Культура: " + txtCropName.Text;
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void ClearFields()
        {
            selectedCropId = 0;
            txtCropName.Clear();
            cbCropGroup.SelectedIndex = -1;
            cbCropGroup.Text = "";
            numSeedRate.Value = 0;
            numFertRate.Value = 0;
            chkNoRepeat.Checked = false;
            txtCropNotes.Clear();
            grpCrop.Text = "Нова культура";
            errorProvider.Clear();
        }

        private void btnNewCrop_Click(object sender, EventArgs e)
        {
            ClearFields();
            dgvCrops.ClearSelection();
            txtCropName.Focus();
        }

        private void btnSaveCrop_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            bool ok = true;
            if (txtCropName.Text.Trim() == "") { errorProvider.SetError(txtCropName, "Вкажіть назву культури"); ok = false; }
            if (cbCropGroup.Text.Trim() == "") { errorProvider.SetError(cbCropGroup, "Вкажіть групу культури"); ok = false; }
            if (numSeedRate.Value <= 0) { errorProvider.SetError(numSeedRate, "Норма висіву має бути більшою за нуль"); ok = false; }
            if (!ok)
            {
                UiStyle.Warning("Перевірте поля, позначені значком помилки.");
                return;
            }

            var p = new[]
            {
                DbConnectionHelper.Param("@name", txtCropName.Text.Trim()),
                DbConnectionHelper.Param("@grp", cbCropGroup.Text.Trim()),
                DbConnectionHelper.Param("@seed", numSeedRate.Value),
                DbConnectionHelper.Param("@fert", numFertRate.Value),
                DbConnectionHelper.Param("@norep", chkNoRepeat.Checked ? 1 : 0),
                DbConnectionHelper.Param("@notes", UiStyle.NullIfBlank(txtCropNotes.Text)),
                DbConnectionHelper.Param("@id", selectedCropId)
            };
            try
            {
                if (selectedCropId == 0)
                    selectedCropId = DbConnectionHelper.InsertAndGetId(
                        "INSERT INTO crop_catalog (crop_name, crop_group, seed_rate_kg_ha, fert_rate_kg_ha, no_repeat_next, notes) " +
                        "VALUES (@name, @grp, @seed, @fert, @norep, @notes)", p);
                else
                    DbConnectionHelper.Run(
                        "UPDATE crop_catalog SET crop_name = @name, crop_group = @grp, seed_rate_kg_ha = @seed, " +
                        "fert_rate_kg_ha = @fert, no_repeat_next = @norep, notes = @notes WHERE crop_id = @id", p);
                LoadCrops();
                UiStyle.Info("Культуру збережено.");
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }

        private void btnDeleteCrop_Click(object sender, EventArgs e)
        {
            if (selectedCropId == 0)
            {
                UiStyle.Warning("Виберіть культуру в таблиці.");
                return;
            }
            try
            {
                decimal used = DbConnectionHelper.ScalarDecimal(
                    "SELECT (SELECT COUNT(*) FROM crop_seasons WHERE crop_id = @id) + " +
                    "(SELECT COUNT(*) FROM harvest_batches WHERE crop_id = @id)",
                    DbConnectionHelper.Param("@id", selectedCropId));
                if (used > 0)
                {
                    UiStyle.Warning("Культуру використано в посівах або партіях урожаю, тому її неможливо видалити.");
                    return;
                }
                if (!UiStyle.Ask("Видалити культуру «" + txtCropName.Text + "»?"))
                    return;
                DbConnectionHelper.Run("DELETE FROM crop_catalog WHERE crop_id = @id", DbConnectionHelper.Param("@id", selectedCropId));
                ClearFields();
                LoadCrops();
            }
            catch (Exception ex)
            {
                UiStyle.DbError(ex);
            }
        }
    }
}
