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
    public partial class FormSupplier : Form
    {
        public FormSupplier()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
            
        }
        private DataAccess Da { get; set; }

        private void PopulateGridView(string sql = "select * from SupplierTbl;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvSupplier.AutoGenerateColumns = false;
            this.dgvSupplier.DataSource = ds.Tables[0];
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvSupplier.SelectedRows.Count < 1)
                {
                    FormDialog.ShowMessage("Please select a supplier first to remove.", "Cynapse", "Warning");
                    return;
                }

                var row = this.dgvSupplier.SelectedRows[0];
                var id = row.Cells["SupplierId"].Value.ToString();
                var name = row.Cells["SupplierName"].Value.ToString();

                DialogResult result = FormDialog.ShowConfirm($"Are you sure to remove {name}?", "Warning");
                if (result == DialogResult.No)
                    return;

                var sql = "delete from SupplierTbl where SupplierId = '" + id + "';";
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

        private void btnEditSupplier_Click(object sender, EventArgs e)
        {
            if (this.dgvSupplier.SelectedRows.Count < 1)
            {
                FormDialog.ShowMessage("Please select a supplier first to edit.", "Cynapse", "Warning");
                return;
            }

            var row = this.dgvSupplier.SelectedRows[0];

            FormEditSupplier editSupplier = new FormEditSupplier();
            editSupplier.LoadSupplier(
                row.Cells["SupplierId"].Value.ToString(),
                row.Cells["SupplierName"].Value.ToString(),
                row.Cells["Address"].Value.ToString(),
                row.Cells["Phone"].Value.ToString());

            editSupplier.ShowDialog();
            this.PopulateGridView();
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            FormAddSupplier addSupplier = new FormAddSupplier();
            addSupplier.ShowDialog();
            this.PopulateGridView();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.PopulateGridView();
            this.dgvSupplier.ClearSelection();
        }
    }
}
