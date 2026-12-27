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
    public partial class FormPurchase : Form
    {
        public FormPurchase()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            this.Load += FormPurchase_Load;
        }

        private DataAccess Da { get; set; }

        private void PopulateGridView(string sql = "select p.PurchaseId, p.PurchaseDate, s.SupplierName, u.UserName, p.TotalAmount from PurchaseTbl p inner join SupplierTbl s on p.SupplierId = s.SupplierId inner join UserTbl u on p.UserId = u.UserId order by p.PurchaseId desc;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvPurchase.AutoGenerateColumns = false;
            this.dgvPurchase.DataSource = ds.Tables[0];
        }

        public void GetTotalPurchase()
        {
            string sql = "select Count(PurchaseId) from PurchaseTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalPurchase = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValue.Text = $"{totalPurchase} Purchases";
        }

        public void GetTotalUnitPurchased()
        {
            string sql = "select ISNULL(Sum(Quantity), 0) from PurchaseItemTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalUnits = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            label1.Text = $"{totalUnits} Units";
        }

        public void GetTotalPurchaseAmount()
        {
            string sql = "select ISNULL(Sum(TotalAmount), 0) from PurchaseTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            decimal totalAmount = Convert.ToDecimal(ds.Tables[0].Rows[0][0]);
            label3.Text = "৳" + totalAmount.ToString("0.00");
        }

        private void FormPurchase_Load(object sender, EventArgs e)
        {
            lblCardTitle.Text = "TOTAL PURCHASES";
            label2.Text = "TOTAL UNIT PURCHASED";
            label4.Text = "TOTAL PURCHASE AMOUNT";

            this.GetTotalPurchase();
            this.GetTotalUnitPurchased();
            this.GetTotalPurchaseAmount();
            lblDate.Text = DateCls.GetSystemDate();
            this.dgvPurchase.ClearSelection();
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

        private void btnInventory_Click(object sender, EventArgs e)
        {
            FormInventory inventory = new FormInventory();
            inventory.Show();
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

        private void btnAddPurchase_Click(object sender, EventArgs e)
        {
            FormAddPurchase addPurchase = new FormAddPurchase();
            addPurchase.ShowDialog();

            this.PopulateGridView();
            this.GetTotalPurchase();
            this.GetTotalUnitPurchased();
            this.GetTotalPurchaseAmount();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
            this.dgvPurchase.ClearSelection();
        }
    }
}
