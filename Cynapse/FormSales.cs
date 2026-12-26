using System;
using System.Data;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormSales : Form
    {
        private DataAccess da = new DataAccess();        // Reference: database helper object from DataAccess.cs
        private DataTable medicinesTable = new DataTable(); // Reference: stores medicine list loaded from MedicineTbl

        public FormSales()
        {
            InitializeComponent();
            this.Load += FormSales_Load; // Reference: runs FormSales_Load when form opens
        }

        private void FormSales_Load(object sender, EventArgs e)
        {
            if (Login.LoggedInUserName != "") // Reference: show logged-in user's name from Login.cs
            {
                lblUserName.Text = Login.LoggedInUserName;
            }

            if (Login.LoggedInUserRole.ToLower() == "employee") // Reference: hide User Management button for Employee
            {
                btnUserManagement.Visible = false;
            }

            LoadMedicines();         // Reference: load medicine names for autocomplete
        }

        private void LoadMedicines()
        {
            string sql = @"SELECT m.MedicineId, m.MedicineName, m.SellingPrice, m.StockQuantity, u.UnitName
                           FROM MedicineTbl m
                           INNER JOIN MedUnitTbl u ON m.UnitId = u.UnitId
                           ORDER BY m.MedicineName";
            medicinesTable = da.ExecutQueryTable(sql); // Reference: load medicines from database into medicinesTable

            AutoCompleteStringCollection autoSource = new AutoCompleteStringCollection();
            for (int i = 0; i < medicinesTable.Rows.Count; i++) // Reference: add each medicine name to autocomplete list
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

            for (int i = 0; i < medicinesTable.Rows.Count; i++) // Reference: search medicinesTable by MedicineName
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
            DataRow med = FindMedicineByName(txtMedicine.Text); // Reference: find selected medicine details
            if (med != null)
            {
                txtUnitPrice.Text = Convert.ToDecimal(med["SellingPrice"]).ToString("0.00"); // Reference: fill unit price
                if (txtQty.Text.Trim() == "")
                {
                    txtQty.Text = "1"; // Reference: default quantity to 1
                }
                if (txtDisc.Text.Trim() == "")
                {
                    txtDisc.Text = "0"; // Reference: default discount to 0
                }
                RecalculateEntryTotal(sender, e); // Reference: update txtTotal
            }
        }

        private void RecalculateEntryTotal(object sender, EventArgs e)
        {
            decimal price = 0;
            decimal qty = 0;
            decimal disc = 0;

            decimal.TryParse(txtUnitPrice.Text, out price); // Reference: convert UnitPrice text to number
            decimal.TryParse(txtQty.Text, out qty);         // Reference: convert Qty text to number
            decimal.TryParse(txtDisc.Text, out disc);       // Reference: convert Discount text to number

            decimal total = (price * qty) - disc; // Reference: calculate line total
            if (total < 0)
            {
                total = 0;
            }

            txtTotal.Text = total.ToString("0.00"); // Reference: show result in txtTotal
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            DataRow med = FindMedicineByName(txtMedicine.Text); // Reference: check if medicine exists in medicinesTable
            if (med == null)
            {
                FormDialog.ShowMessage("Please select a valid medicine.", "Cynapse Sales", "Warning"); // Reference: show warning using FormDialog
                txtMedicine.Focus();
                return;
            }

            int qty = 0;
            int.TryParse(txtQty.Text, out qty); // Reference: convert quantity text to integer
            if (qty <= 0)
            {
                FormDialog.ShowMessage("Please enter a valid quantity.", "Cynapse Sales", "Warning"); // Reference: show warning using FormDialog
                txtQty.Focus();
                return;
            }

            int sl = dgvTransactions.Rows.Count + 1; // Reference: serial number for the new row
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
            ); // Reference: add item row to dgvTransactions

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
