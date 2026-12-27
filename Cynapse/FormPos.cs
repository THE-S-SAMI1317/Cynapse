using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class pos : Form
    {
        private DataAccess Da { get; set; }

                                        // Simple class to hold medicine data loaded from the database
        private sealed class MedicineRow
        {
            public int MedicineId;
            public string MedicineName = "";
            public string UnitName = "";
            public string ManufacturerName = "";
            public int StockQuantity = 0;
            public decimal SellingPrice = 0;
        }

                            //  one medicine added to the cart
        private sealed class CartItem
        {
            public int MedicineId;
            public string Name = "";
            public decimal UnitPrice = 0;
            public int Quantity = 0;
            public int AvailableStock = 0;
            public decimal Discount = 0;
        }

        
        private List<MedicineRow> Medicines { get; } = new List<MedicineRow>();
        private List<CartItem> Cart { get; } = new List<CartItem>();
        private string ActiveCategory { get; set; } = "All";
        private decimal OrderDiscount { get; set; } = 0;
        private int InvoiceSeq { get; set; } = 1;

        public pos()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

                    // Runs when the POS form opens
        
        private void posLoad(object sender, EventArgs e)
        {
            lblCashier.Text = "Cashier: " + Login.LoggedInUserName + " (" + Login.LoggedInUserRole + ")";
            LoadNextInvoiceNumber();
            LoadMedicines();
            ResetOrderState(); 
            txtSearchMedicine.Focus();
        }

        private void LoadMedicines()
        {
            string query = @"SELECT m.MedicineId, m.MedicineName, m.StockQuantity, m.SellingPrice,
                                    u.UnitName, mf.ManufacturerName
                             FROM MedicineTbl m
                             INNER JOIN MedUnitTbl u ON m.UnitId = u.UnitId
                             INNER JOIN ManufacturerTbl mf ON m.ManufacturerId = mf.ManufacturerId
                             WHERE 1=1";

            List<SqlParameter> parameters = new List<SqlParameter>();

                                             // Filter category
            if (this.ActiveCategory != "All")
            {
                query = query + " AND u.UnitName LIKE @UnitName";
                parameters.Add(new SqlParameter("@UnitName", "%" + this.ActiveCategory + "%"));
            }
    
                                             // Filter search box if anything is typed
            string search = txtSearchMedicine.Text.Trim();
            if (search != "")
            {
                query = query + " AND (m.MedicineName LIKE @Search OR mf.ManufacturerName LIKE @Search OR u.UnitName LIKE @Search OR CAST(m.MedicineId AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }

            query = query + " ORDER BY m.MedicineName;";

            SqlCommand cmd = new SqlCommand(query, this.Da.Sqlcon);
            cmd.Parameters.AddRange(parameters.ToArray());
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            this.Medicines.Clear();
            dgvSearchMedicines.Rows.Clear();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                DataRow row = dt.Rows[i];

                MedicineRow med = new MedicineRow();
                med.MedicineId = Convert.ToInt32(row["MedicineId"]);
                med.MedicineName = row["MedicineName"].ToString();
                med.UnitName = row["UnitName"].ToString();
                med.ManufacturerName = row["ManufacturerName"].ToString();
                med.StockQuantity = Convert.ToInt32(row["StockQuantity"]);
                med.SellingPrice = Convert.ToDecimal(row["SellingPrice"]);

                this.Medicines.Add(med);

                string displayText = med.MedicineName + "\n" + med.UnitName + " • " + med.ManufacturerName;
                dgvSearchMedicines.Rows.Add(
                    displayText,
                    med.StockQuantity,
                    "৳" + med.SellingPrice.ToString("0.00"));
            }
        }

        private void LoadNextInvoiceNumber()
        {
            DataTable dt = this.Da.ExecutQueryTable("SELECT ISNULL(MAX(SaleId), 0) + 1 FROM SalesTbl;");
            this.InvoiceSeq = Convert.ToInt32(dt.Rows[0][0]);
            lblCartTitle.Text = "Cart (Invoice: #INV-" + DateTime.Now.Year + "-" + this.InvoiceSeq.ToString("0000") + ")";
        }

        private decimal ParseAmount(string text)
        {
            string cleanedText = text.Replace("৳", "").Replace(",", "").Trim();
            decimal amount;
            bool ok = decimal.TryParse(cleanedText, out amount);
            if (ok == true)
                return amount;
            else
                return 0;
        }

                                                        // Reset cart, payment method, and all summary labels to 0
        private void ResetOrderState()
        {
            this.Cart.Clear();
            dgvCart.Rows.Clear();
            txtAmountReceived.Clear();
            btnPayCash.Checked = true;
            this.OrderDiscount = 0;

            lblItemsCountValue.Text = "0 Items / 0 Units";
            lblSubtotalValue.Text = "৳0.00";
            lblDiscountValue.Text = "-৳0.00";
            lblVatValue.Text = "৳0.00";
            lblFinalPayableValue.Text = "৳0.00";
            lblChangeDueValue.Text = "৳0.00";
            lblCartTotalsSummary.Text = "Total Items: 0   |   Total Units: 0";
        }

                                                     // Calculate final payable total
        private decimal GetFinalPayable()
        {
            decimal total = 0;
            for (int i = 0; i < this.Cart.Count; i++)
            {
                CartItem item = this.Cart[i];
                total = total + (item.UnitPrice * item.Quantity) - item.Discount;
            }

            total = total - this.OrderDiscount;
            if (total < 0)
            {
                total = 0;
            }

            return total;
        }

        private void RefreshCart()
        {
            dgvCart.Rows.Clear();

            for (int i = 0; i < this.Cart.Count; i++)
            {
                CartItem item = this.Cart[i];
                decimal lineTotal = (item.UnitPrice * item.Quantity) - item.Discount;

                dgvCart.Rows.Add(
                    item.Name,
                    "৳" + item.UnitPrice.ToString("0.00"),
                    "-",
                    item.Quantity,
                    "+",
                    "৳" + item.Discount.ToString("0.00"),
                    "৳" + lineTotal.ToString("0.00"),
                    null);
            }

            UpdateTotals();
        }

        private void UpdateTotals()
        {
            int totalItems = this.Cart.Count;
            int totalUnits = 0;
            decimal subtotal = 0;
            decimal totalDiscount = this.OrderDiscount;

            for (int i = 0; i < this.Cart.Count; i++)
            {
                CartItem item = this.Cart[i];
                totalUnits = totalUnits + item.Quantity;
                subtotal = subtotal + (item.UnitPrice * item.Quantity);
                totalDiscount = totalDiscount + item.Discount;
            }

            decimal payable = subtotal - totalDiscount;
            if (payable < 0)
            {
                payable = 0;
            }

            lblItemsCountValue.Text = totalItems + " Items / " + totalUnits + " Units";
            lblSubtotalValue.Text = "৳" + subtotal.ToString("0.00");
            lblDiscountValue.Text = "-৳" + totalDiscount.ToString("0.00");
            lblVatValue.Text = "৳0.00";
            lblFinalPayableValue.Text = "৳" + payable.ToString("0.00");
            lblCartTotalsSummary.Text = "Total Items: " + totalItems + "   |   Total Units: " + totalUnits;

            decimal received = ParseAmount(txtAmountReceived.Text);
            decimal change = received - payable;
            if (change < 0)
            {
                change = 0;
            }
            lblChangeDueValue.Text = "৳" + change.ToString("0.00");
        }

        private void AddMedicineToCart(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= this.Medicines.Count)
            {
                return;
            }

            MedicineRow med = this.Medicines[rowIndex];

                                                     // Check out of stock or not
            if (med.StockQuantity <= 0)
            {
                FormDialog.ShowMessage(med.MedicineName + " is out of stock.", "Cynapse POS", "Warning");
                return;
            }

                                                                 // Check if the medicine is already in cart
            bool found = false;
            for (int i = 0; i < this.Cart.Count; i++)
            {
                if (this.Cart[i].MedicineId == med.MedicineId)
                {
                    if (this.Cart[i].Quantity >= med.StockQuantity)
                    {
                        FormDialog.ShowMessage("Cannot add more. Only " + med.StockQuantity + " in stock.", "Cynapse POS", "Warning");
                        return;
                    }

                    this.Cart[i].Quantity = this.Cart[i].Quantity + 1;
                    found = true;
                    break;
                }
            }

            if (found == false)
            {
                CartItem item = new CartItem();
                item.MedicineId = med.MedicineId;
                item.Name = med.MedicineName;
                item.UnitPrice = med.SellingPrice;
                item.Quantity = 1;
                item.AvailableStock = med.StockQuantity;
                item.Discount = 0;
                this.Cart.Add(item);
            }

            RefreshCart();
        }

        private void StartNewSale()
        {
            ResetOrderState();
            this.InvoiceSeq = this.InvoiceSeq + 1;
            lblCartTitle.Text = "Cart (Invoice: #INV-" + DateTime.Now.Year + "-" + this.InvoiceSeq.ToString("0000") + ")";
            txtSearchMedicine.Focus();
        }

                                        // Search box when medicine text changes
        private void txtSearchMedicineTextChanged(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        private void btnCatAllClick(object sender, EventArgs e)
        {
            this.ActiveCategory = "All";
            LoadMedicines();
        }

        private void btnCatTabletsClick(object sender, EventArgs e)
        {
            this.ActiveCategory = "Tablet";
            LoadMedicines();
        }

        private void btnCatCapsulesClick(object sender, EventArgs e)
        {
            this.ActiveCategory = "Capsule";
            LoadMedicines();
        }

        private void btnCatSyrupsClick(object sender, EventArgs e)
        {
            this.ActiveCategory = "Syrup";
            LoadMedicines();
        }

        private void btnCatInjectionsClick(object sender, EventArgs e)
        {
            this.ActiveCategory = "Injection";
            LoadMedicines();
        }

        private void dgvSearchMedicinesCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                AddMedicineToCart(e.RowIndex);
            }
        }

        private void dgvCartCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= this.Cart.Count)
            {
                return;
            }

            CartItem item = this.Cart[e.RowIndex];

            
            if (e.ColumnIndex == 2)
            {
                item.Quantity = item.Quantity - 1;
                if (item.Quantity <= 0)
                {
                    this.Cart.RemoveAt(e.RowIndex);
                }
                RefreshCart();
            }
            
            else if (e.ColumnIndex == 4)
            {
                if (item.Quantity < item.AvailableStock)
                {
                    item.Quantity = item.Quantity + 1;
                    RefreshCart();
                }
                else
                {
                    FormDialog.ShowMessage("Cannot add more. Only " + item.AvailableStock + " in stock.", "Cynapse POS", "Warning");
                }
            }
            
            else if (e.ColumnIndex == 7)
            {
                this.Cart.RemoveAt(e.RowIndex);
                RefreshCart();
            }
        }

        
        private void btnQuick50Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 50).ToString("0.00");
        }

        private void btnQuick100Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 100).ToString("0.00");
        }

        private void btnQuick500Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 500).ToString("0.00");
        }

        private void btnQuickClearClick(object sender, EventArgs e)
        {
            txtAmountReceived.Clear();
        }

        private void btnCartDiscountClick(object sender, EventArgs e)
        {
            if (this.Cart.Count == 0)
            {
                FormDialog.ShowMessage("Add at least one medicine to the cart first.", "Discount", "Warning");
                return;
            }

            string input = FormDialog.ShowInput("Enter discount amount (৳):", "Apply Discount");
            if (input == "")
            {
                return;
            }

            decimal discount = 0;
            bool ok = decimal.TryParse(input, out discount);
            if (ok == false || discount < 0)
            {
                FormDialog.ShowMessage("Please enter a valid discount amount.", "Discount", "Warning");
                return;
            }

            this.OrderDiscount = discount;
            UpdateTotals();
        }

        private void txtAmountReceivedTextChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void btnCompleteSaleClick(object sender, EventArgs e)
        {
            if (this.Cart.Count == 0)
            {
                FormDialog.ShowMessage("Add at least one medicine to the cart before completing the sale.", "Cynapse POS", "Warning");
                return;
            }

            decimal payable = GetFinalPayable();
            decimal received = ParseAmount(txtAmountReceived.Text);

            if (received < payable)
            {
                FormDialog.ShowMessage("Amount received (৳" + received.ToString("0.00") + ") is less than Final Payable (৳" + payable.ToString("0.00") + ").", "Cynapse POS", "Warning");
                txtAmountReceived.Focus();
                return;
            }

            string method = "Cash";
            if (btnPayCard.Checked == true)
            {
                method = "Card";
            }
            else if (btnPayBkash.Checked == true)
            {
                method = "bKash/MFS";
            }

            for (int i = 0; i < this.Cart.Count; i++)
            {
                CartItem item = this.Cart[i];
                string updateSql = "UPDATE MedicineTbl SET StockQuantity = StockQuantity - @Qty WHERE MedicineId = @MedId;";
                SqlCommand cmd = new SqlCommand(updateSql, this.Da.Sqlcon);
                cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                cmd.Parameters.AddWithValue("@MedId", item.MedicineId);
                cmd.ExecuteNonQuery();
            }

            decimal change = received - payable;

            string message = "Sale completed!\n" +
                "Invoice: #INV-" + DateTime.Now.Year + "-" + this.InvoiceSeq.ToString("0000") + "\n" +
                "Total: ৳" + payable.ToString("0.00") + " (" + method + ")\n" +
                "Change Due: ৳" + change.ToString("0.00");

            FormDialog.ShowMessage(message, "Cynapse POS", "Info");

            StartNewSale();
            LoadMedicines();
        }

        private void btnClearOrderClick(object sender, EventArgs e)
        {
            DialogResult answer = FormDialog.ShowConfirm("Are you sure you want to clear this order?", "Clear Order");
            if (answer == DialogResult.No)
            {
                return;
            }

            ResetOrderState();
            txtSearchMedicine.Focus();
        }

        private void btnNavDashboardClick(object sender, EventArgs e)
        {
            FormDashboardEmployee dashboard = new FormDashboardEmployee();
            dashboard.Show();
            this.Close();
        }

        private void btnNavInventoryClick(object sender, EventArgs e)
        {
            FormInventory inventory = new FormInventory();
            inventory.Show();
            this.Close();
        }

        private void btnNavPurchasesClick(object sender, EventArgs e)
        {
            FormPurchase purchase = new FormPurchase();
            purchase.Show();
            this.Close();
        }

        private void btnReturnLoginClick(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnTitleCloseClick(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogoutClick(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnSupplierClick(object sender, EventArgs e)
        {
            FormSupplier suppliers = new FormSupplier();
            suppliers.Show();
            this.Close();
        }
    }
}