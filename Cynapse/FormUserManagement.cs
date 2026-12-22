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
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            
        }

        private DataAccess Da { get; set; }

        private void PopulateGridView(string sql= "select * from UserTbl;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvUser.AutoGenerateColumns = false;
            this.dgvUser.DataSource = ds.Tables[0];
        }

        public void GetTotalUsers()
        {
            string sql = "select Count(UserId) from UserTbl;";
            var ds = this.Da.ExecuteQuery(sql);
            int totalUsers = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueTotalUsers.Text = $"{totalUsers} Total";
        }

        public void GetActiveUsers()
        {
            string sql = "select Count(UserId) from UserTbl where IsActive = 1;";
            var ds = this.Da.ExecuteQuery(sql);
            int activeUsers = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueActiveUsers.Text = $"{activeUsers} Active";
        }

        public void GetInactiveUsers()
        {
            string sql = "select Count(UserId) from UserTbl where IsActive = 0;";
            var ds = this.Da.ExecuteQuery(sql);
            int inactiveUsers = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
            lblCardValueInactiveUsers.Text = $"{inactiveUsers} Inactive";
        }

        private void FormUserManagement_Load(object sender, EventArgs e)
        {
            this.GetTotalUsers();
            this.GetActiveUsers();
            this.GetInactiveUsers();
            lblDate.Text = DateCls.GetSystemDate();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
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
