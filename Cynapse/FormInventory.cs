using Cynapse.CRUDForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormInventory : Form
    {
        public FormInventory()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }

        private DataAccess Da { get; set; }

        
        private void PopulateGridView(string sql = "select m.MedicineId, m.MedicineName, m.SellingPrice, m.StockQuantity, u.UnitName, mf.ManufacturerName from MedicineTbl m inner join MedUnitTbl u on m.UnitId = u.UnitId inner join ManufacturerTbl mf on m.ManufacturerId = mf.ManufacturerId;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvInventory.AutoGenerateColumns = false;
            this.dgvInventory.DataSource = ds.Tables[0];
        }

        public void GetTotalMedicines()
        {
            string sql = "select Count(MedicineId) from MedicineTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalMedicines = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueTotalMedicines.Text = $"{totalMedicines} Products";
        }

        public void GetTotalStock()
        {
            string sql = "select Sum(StockQuantity) from MedicineTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalStock = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueTotalStock.Text = $"{totalStock} Units";
        }

        public void GetTotalCategories()
        {
            string sql = "select Count(UnitId) from MedUnitTbl;"; 
            var ds = this.Da.ExecuteQuery(sql);
            int totalCategories = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardTotalCategories.Text = $"Across {totalCategories} Categories";
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            FormUserManagement userManagement = new FormUserManagement();
            userManagement.Show();
            this.Close();
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            FormPurchase purchase = new FormPurchase();
            purchase.Show();
            this.Close();
        }

        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            FormSales sales = new FormSales();
            sales.Show();
            this.Close();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            FormSupplier suppliers = new FormSupplier();
            suppliers.Show();
            this.Close();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnTitleClose_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
            this.dgvInventory.ClearSelection();
        }

        private void btnAddMed_Click(object sender, EventArgs e)
        {
            FormAddMed addMed = new FormAddMed();
            addMed.ShowDialog();
            this.PopulateGridView();


        }

        private void btnDeleteMed_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvInventory.SelectedRows.Count < 1)
                {
                    FormDialog.ShowMessage("Please select a medicine first to remove.", "Cynapse", "Warning");
                    return;
                }

                var row = this.dgvInventory.SelectedRows[0];
                var id = row.Cells["colMedId"].Value.ToString();
                var name = row.Cells["colMedName"].Value.ToString();

                DialogResult result = FormDialog.ShowConfirm($"Are you sure to remove {name}?", "Warning");
                if (result == DialogResult.No)
                    return;

                var sql = "delete from MedicineTbl where MedicineId = " + id + ";";
                int count = this.Da.ExecuteDmlQuery(sql);

                if (count == 1)
                    FormDialog.ShowMessage(name.ToUpper() + " has been removed from list", "Cynapse", "Info");
                else
                    FormDialog.ShowMessage("Data hasn't been removed", "Cynapse", "Warning");

                this.PopulateGridView();
            }
            catch (Exception exc)
            {
                FormDialog.ShowMessage("An error has occured:\n" + exc.Message, "Cynapse", "Warning");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (this.dgvInventory.SelectedRows.Count < 1)
            {
                FormDialog.ShowMessage("Please select a medicine first to edit.", "Cynapse", "Warning");
                return;
            }

            var id = Convert.ToInt32(this.dgvInventory.SelectedRows[0].Cells["colMedId"].Value);

            
            var ds = this.Da.ExecuteQuery("select * from MedicineTbl where MedicineId = " + id + ";");
            if (ds.Tables[0].Rows.Count != 1)
            {
                FormDialog.ShowMessage("No medicine found with this ID.", "Cynapse", "Warning");
                return;
            }

            var r = ds.Tables[0].Rows[0];
            FormEditMed editMed = new FormEditMed();
            editMed.LoadMedicine(
                Convert.ToInt32(r["MedicineId"]),
                r["MedicineName"].ToString(),
                Convert.ToDecimal(r["SellingPrice"]),
                Convert.ToInt32(r["StockQuantity"]),
                Convert.ToInt32(r["UnitId"]),
                Convert.ToInt32(r["ManufacturerId"]));

            editMed.ShowDialog();
            this.PopulateGridView();
        }

        private void FormInventory_Load(object sender, EventArgs e)
        {
            this.GetTotalCategories();
            this.GetTotalStock();
            this.GetTotalMedicines();
        }
    }
}
