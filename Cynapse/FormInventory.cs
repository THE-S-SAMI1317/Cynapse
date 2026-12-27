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

        private void PopulateGridView(string sql = "select * from UserTbl;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvUser.AutoGenerateColumns = false;
            this.dgvUser.DataSource = ds.Tables[0];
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
            string sql = "select Count(UnitId) from UnitTbl;";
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

        }

        private void btnDeleteMed_Click(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {

        }
    }
}
