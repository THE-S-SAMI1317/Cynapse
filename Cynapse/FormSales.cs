using System;
using System.Data;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormSales : Form
    {
        private DataAccess da = new DataAccess();
        private DataTable medicinesTable = new DataTable();

        public FormSales()
        {
            InitializeComponent();
            this.Load += FormSales_Load;
        }

        private void FormSales_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInUserName != "")
            {
                lblUserName.Text = Login.LoggedInUserName;
            }

            if (Login.LoggedInUserRole.ToLower() == "employee")
            {
                btnUserManagement.Visible = false;
            }

            LoadMedicines();
        }

        private void LoadMedicines()
        {
            string sql = @"SELECT m.MedicineId, m.MedicineName, m.SellingPrice, m.StockQuantity, u.UnitName
                           FROM MedicineTbl m
                           INNER JOIN MedUnitTbl u ON m.UnitId = u.UnitId
                           ORDER BY m.MedicineName";
            medicinesTable = da.ExecutQueryTable(sql);

            AutoCompleteStringCollection autoSource = new AutoCompleteStringCollection();
            for (int i = 0; i < medicinesTable.Rows.Count; i++)
            {
                autoSource.Add(medicinesTable.Rows[i]["MedicineName"].ToString());
            }

            txtMedicine.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtMedicine.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtMedicine.AutoCompleteCustomSource = autoSource;
        }

        private DataRow FindMedicineByName(string name)
        {
            string trimmed = name.Trim().ToLower();
            if (trimmed == "")
            {
                return null;
            }

           
            for (int i = 0; i < medicinesTable.Rows.Count; i++)
            {
                DataRow row = medicinesTable.Rows[i];
                if (row["MedicineName"].ToString().ToLower() == trimmed)
                {
                    return row;
                }
            }

            return null;
        }

        private void txtMedicine_TextChanged(object sender, EventArgs e)
        {
            DataRow med = FindMedicineByName(txtMedicine.Text);
            if (med != null)
            {
                txtUnitPrice.Text = Convert.ToDecimal(med["SellingPrice"]).ToString("0.00");
                if (txtQty.Text.Trim() == "")
                {
                    txtQty.Text = "1";
                }
                if (txtDisc.Text.Trim() == "")
                {
                    txtDisc.Text = "0";
                }
                RecalculateEntryTotal(sender, e);
            }
        }

        private void RecalculateEntryTotal(object sender, EventArgs e)
        {
            decimal price = 0;
            decimal qty = 0;
            decimal disc = 0;

            decimal.TryParse(txtUnitPrice.Text, out price);
            decimal.TryParse(txtQty.Text, out qty);
            decimal.TryParse(txtDisc.Text, out disc);
            decimal total = (price * qty) - disc;
            if (total < 0)
            {
                total = 0;
            }

            txtTotal.Text = total.ToString("0.00");
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            DataRow med = FindMedicineByName(txtMedicine.Text);
            if (med == null)
            {
                FormDialog.ShowMessage("Please select a valid medicine.", "Cynapse Sales", "Warning");
                txtMedicine.Focus();
                return;
            }

            int qty = 0;
            int.TryParse(txtQty.Text, out qty);
            if (qty <= 0)
            {
                FormDialog.ShowMessage("Please enter a valid quantity.", "Cynapse Sales", "Warning");
                txtQty.Focus();
                return;
            }

            int sl = dgvTransactions.Rows.Count + 1;
            string medId = med["MedicineId"].ToString();
            string medName = med["MedicineName"].ToString();
            string unit = med["UnitName"].ToString();

            dgvTransactions.Rows.Add(
                sl,
                medId,
                medName,
                "-",
                "-",
                qty,
                unit,
                txtUnitPrice.Text,
                txtDisc.Text,
                "0.00",
                txtTotal.Text,
                "Remove"
            );

            txtMedicine.Clear();
            txtUnitPrice.Clear();
            txtQty.Clear();
            txtDisc.Clear();
            txtTotal.Clear();
            txtMedicine.Focus();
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
