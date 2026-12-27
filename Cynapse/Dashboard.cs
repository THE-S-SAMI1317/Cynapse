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
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateSalesGridView();
            this.PopulateStockGridView();
        }

        private DataAccess Da { get; set; }

        private void PopulateSalesGridView(string sql = "select s.SaleId, s.SaleDate, u.UserName, s.PaymentMethod, s.TotalAmount from SalesTbl s inner join UserTbl u on s.UserId = u.UserId order by s.SaleId desc;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.DataSource = ds.Tables[0];
        }

       
        private void PopulateStockGridView(string sql = "select m.MedicineId, m.MedicineName, m.StockQuantity, u.UnitName, m.SellingPrice from MedicineTbl m inner join MedUnitTbl u on m.UnitId = u.UnitId;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvStockDashbrd.AutoGenerateColumns = false;
            this.dgvStockDashbrd.DataSource = ds.Tables[0];
        }

        public void GetTotalSales()
        {
            string sql = "select ISNULL(Sum(TotalAmount), 0) from SalesTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            decimal totalSales = Convert.ToDecimal(ds.Tables[0].Rows[0][0]);
            lblCardValueSales.Text = "৳" + totalSales.ToString("0.00");
        }

        public void GetTotalProducts()
        {
            string sql = "select Count(MedicineId) from MedicineTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalProducts = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueTotalProducts.Text = $"{totalProducts} Products";
        }

        public void GetLowStockItems()
        {
            
            string sql = "select Count(MedicineId) from MedicineTbl where StockQuantity < 10;";
            var ds = this.Da.ExecuteQuery(sql);
            int lowStock = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueLowStock.Text = $"{lowStock} Items";
        }
        private void FormDashboard_Load(object sender, EventArgs e)
        {
            lblDate.Text = DateCls.GetSystemDate();
            this.GetTotalSales();
            this.GetTotalProducts();
            this.GetLowStockItems();
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            FormInventory inventory = new FormInventory();
            inventory.Show();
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

        private void btnUserManagement_Click(object sender, EventArgs e)
        {
            FormUserManagement userManagement = new FormUserManagement();
            userManagement.Show();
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
    }
    
}
