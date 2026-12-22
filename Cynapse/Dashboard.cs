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
            this.PopulateGridView();
        }
        private DataAccess Da { get; set; }

        private void PopulateGridView(string sql = "select * from MedicineTbl;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvStockDashbrd.AutoGenerateColumns = false;
            this.dgvStockDashbrd.DataSource = ds.Tables[0];
        }

        public void GetTotalSales()
        {
            string sql = "select sum(TotalAmount) from salesTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalSales = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueSales.Text = $"Tk. {totalSales}";
        }

        public void GetTotalProducts()
        {
            string sql = "select sum(StockQuantity) from MedicineTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalProduct = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueTotalProducts.Text = $"{totalProduct} Products";
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            this.GetTotalSales();
            this.GetTotalProducts();
            /*this.GetInactiveUsers();*/
            lblDate.Text = DateCls.GetSystemDate();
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
