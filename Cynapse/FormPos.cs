using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class pos : Form
    {
        // Database helper object (connects dynamically using App.config inside DataAccess)
        private DataAccess Da { get; set; }

        // Simple class to hold one medicine row loaded from the database
        class MedicineRow
        {
            public int MedicineId;
            public string MedicineName = "";
            public string UnitName = "";
            public string ManufacturerName = "";
            public int StockQuantity = 0;
            public decimal SellingPrice = 0;
        }

        // Simple class to hold one medicine added to the cart
        class CartItem
        {
            public int MedicineId;
            public string Name = "";
            public decimal UnitPrice = 0;
            public int Quantity = 0;
            public int AvailableStock = 0;
            public decimal Discount = 0;
        }

        // Lists to store loaded medicines and current cart items
        List<MedicineRow> _medicines = new List<MedicineRow>();
        List<CartItem> _cart = new List<CartItem>();
        string _activeCategory = "All";
        decimal _orderDiscount = 0;
        int _invoiceSeq = 1;

        public pos()
        {
            InitializeComponent();
            this.Da = new DataAccess(); // Create dynamic database connection
        }

        // Runs when the POS form opens
        private void pos_Load(object sender, EventArgs e)
        {
            lblCashier.Text = "Cashier: " + Login.LoggedInUserName + " (" + Login.LoggedInUserRole + ")";
            LoadNextInvoiceNumber(); // Get next invoice number from database
            LoadMedicines();         // Load medicines from database into the table
            ResetOrderState();       // Clear cart and set all totals to zero
            txtSearchMedicine.Focus();
        }

        // Load medicines dynamically from MedicineTbl, MedUnitTbl, and ManufacturerTbl
        private void LoadMedicines()
        {
            // WHERE 1=1 makes it easy to add AND conditions below
            string query = @"SELECT m.MedicineId, m.MedicineName, m.StockQuantity, m.SellingPrice,
                                    u.UnitName, mf.ManufacturerName
                             FROM MedicineTbl m
                             INNER JOIN MedUnitTbl u ON m.UnitId = u.UnitId
                             INNER JOIN ManufacturerTbl mf ON m.ManufacturerId = mf.ManufacturerId
                             WHERE 1=1";

            List<SqlParameter> parameters = new List<SqlParameter>();

            // Filter by category button if not "All"
            if (_activeCategory != "All")
            {
                query = query + " AND u.UnitName LIKE @UnitName";
                parameters.Add(new SqlParameter("@UnitName", "%" + _activeCategory + "%"));
            }

            // Filter by search box text if user typed anything
            string search = txtSearchMedicine.Text.Trim();
            if (search != "")
            {
                query = query + " AND (m.MedicineName LIKE @Search OR mf.ManufacturerName LIKE @Search OR u.UnitName LIKE @Search OR CAST(m.MedicineId AS VARCHAR(20)) LIKE @Search)";
                parameters.Add(new SqlParameter("@Search", "%" + search + "%"));
            }

            query = query + " ORDER BY m.MedicineName;";

            // Run the query using DataAccess connection
            SqlCommand cmd = new SqlCommand(query, this.Da.Sqlcon);
            cmd.Parameters.AddRange(parameters.ToArray());
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            _medicines.Clear();
            dgvSearchMedicines.Rows.Clear();

            // Loop through every row from database and show it in dgvSearchMedicines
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

                _medicines.Add(med);

                string displayText = med.MedicineName + "\n" + med.UnitName + " • " + med.ManufacturerName;
                dgvSearchMedicines.Rows.Add(
                    displayText,
                    med.StockQuantity,
                    "৳" + med.SellingPrice.ToString("0.00"));
            }
        }

        // Get the next invoice number dynamically from SalesTbl
        private void LoadNextInvoiceNumber()
        {
            DataTable dt = this.Da.ExecutQueryTable("SELECT ISNULL(MAX(SaleId), 0) + 1 FROM SalesTbl;");
            _invoiceSeq = Convert.ToInt32(dt.Rows[0][0]);
            lblCartTitle.Text = "Cart (Invoice: #INV-" + DateTime.Now.Year + "-" + _invoiceSeq.ToString("0000") + ")";
        }

        // Convert money text like "৳500.00" into a decimal number
        decimal ParseAmount(string text)
        {
            string cleanedText = text.Replace("৳", "").Replace(",", "").Trim();
            decimal amount;
            bool ok = decimal.TryParse(cleanedText, out amount);
            if (ok == true)
                return amount;
            else
                return 0;
        }

        // Reset cart, payment method, and all summary labels to zero
        void ResetOrderState()
        {
            _cart.Clear();
            dgvCart.Rows.Clear();
            txtAmountReceived.Clear();
            btnPayCash.Checked = true;
            _orderDiscount = 0;

            lblItemsCountValue.Text = "0 Items / 0 Units";
            lblSubtotalValue.Text = "৳0.00";
            lblDiscountValue.Text = "-৳0.00";
            lblVatValue.Text = "৳0.00";
            lblFinalPayableValue.Text = "৳0.00";
            lblChangeDueValue.Text = "৳0.00";
            lblCartTotalsSummary.Text = "Total Items: 0   |   Total Units: 0";
        }

        // Calculate the final payable amount from all items in _cart
        decimal GetFinalPayable()
        {
            decimal total = 0;
            for (int i = 0; i < _cart.Count; i++)
            {
                CartItem item = _cart[i];
                total = total + (item.UnitPrice * item.Quantity) - item.Discount;
            }

            total = total - _orderDiscount;
            if (total < 0)
            {
                total = 0;
            }

            return total;
        }

        // Show all _cart items in dgvCart and update billing labels
        void RefreshCart()
        {
            dgvCart.Rows.Clear();

            for (int i = 0; i < _cart.Count; i++)
            {
                CartItem item = _cart[i];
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

        // Calculate and display subtotal, discount, payable, and change due
        void UpdateTotals()
        {
            int totalItems = _cart.Count;
            int totalUnits = 0;
            decimal subtotal = 0;
            decimal totalDiscount = _orderDiscount;

            for (int i = 0; i < _cart.Count; i++)
            {
                CartItem item = _cart[i];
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

            // Update change due based on amount received
            decimal received = ParseAmount(txtAmountReceived.Text);
            decimal change = received - payable;
            if (change < 0)
            {
                change = 0;
            }
            lblChangeDueValue.Text = "৳" + change.ToString("0.00");
        }

        // Add a medicine from _medicines into _cart
        void AddMedicineToCart(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _medicines.Count)
            {
                return;
            }

            MedicineRow med = _medicines[rowIndex];

            // Check if medicine is out of stock
            if (med.StockQuantity <= 0)
            {
                FormDialog.ShowMessage(med.MedicineName + " is out of stock.", "Cynapse POS", "Warning");
                return;
            }

            // Check if medicine is already in the cart
            bool found = false;
            for (int i = 0; i < _cart.Count; i++)
            {
                if (_cart[i].MedicineId == med.MedicineId)
                {
                    if (_cart[i].Quantity >= med.StockQuantity)
                    {
                        FormDialog.ShowMessage("Cannot add more. Only " + med.StockQuantity + " in stock.", "Cynapse POS", "Warning");
                        return;
                    }

                    _cart[i].Quantity = _cart[i].Quantity + 1;
                    found = true;
                    break;
                }
            }

            // If not in cart yet, add it as a new item with Quantity = 1
            if (found == false)
            {
                CartItem item = new CartItem();
                item.MedicineId = med.MedicineId;
                item.Name = med.MedicineName;
                item.UnitPrice = med.SellingPrice;
                item.Quantity = 1;
                item.AvailableStock = med.StockQuantity;
                item.Discount = 0;
                _cart.Add(item);
            }

            RefreshCart();
        }

        // Prepare for the next customer sale
        void StartNewSale()
        {
            ResetOrderState();
            _invoiceSeq = _invoiceSeq + 1;
            lblCartTitle.Text = "Cart (Invoice: #INV-" + DateTime.Now.Year + "-" + _invoiceSeq.ToString("0000") + ")";
            txtSearchMedicine.Focus();
        }

        // Search box: reload medicines whenever text changes
        private void txtSearchMedicine_TextChanged(object sender, EventArgs e)
        {
            LoadMedicines();
        }

        // Category buttons: filter medicines by unit category
        private void btnCatAll_Click(object sender, EventArgs e)
        {
            _activeCategory = "All";
            LoadMedicines();
        }

        private void btnCatTablets_Click(object sender, EventArgs e)
        {
            _activeCategory = "Tablet";
            LoadMedicines();
        }

        private void btnCatCapsules_Click(object sender, EventArgs e)
        {
            _activeCategory = "Capsule";
            LoadMedicines();
        }

        private void btnCatSyrups_Click(object sender, EventArgs e)
        {
            _activeCategory = "Syrup";
            LoadMedicines();
        }

        private void btnCatInjections_Click(object sender, EventArgs e)
        {
            _activeCategory = "Injection";
            LoadMedicines();
        }

        // Search table: click "Add" button (column 3) to add medicine to cart
        private void dgvSearchMedicines_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == 3)
            {
                AddMedicineToCart(e.RowIndex);
            }
        }

        // Cart table: handle "-", "+", and "Remove" button clicks
        private void dgvCart_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count)
            {
                return;
            }

            CartItem item = _cart[e.RowIndex];

            // Column 2 is "-" button
            if (e.ColumnIndex == 2)
            {
                item.Quantity = item.Quantity - 1;
                if (item.Quantity <= 0)
                {
                    _cart.RemoveAt(e.RowIndex);
                }
                RefreshCart();
            }
            // Column 4 is "+" button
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
            // Column 7 is Remove icon button
            else if (e.ColumnIndex == 7)
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshCart();
            }
        }

        // Quick cash buttons: add 50, 100, 500 or clear received amount
        private void btnQuick50_Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 50).ToString("0.00");
        }

        private void btnQuick100_Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 100).ToString("0.00");
        }

        private void btnQuick500_Click(object sender, EventArgs e)
        {
            decimal current = ParseAmount(txtAmountReceived.Text);
            txtAmountReceived.Text = (current + 500).ToString("0.00");
        }

        private void btnQuickClear_Click(object sender, EventArgs e)
        {
            txtAmountReceived.Clear();
        }

        // Discount button: ask user for discount amount and update totals
        private void btnCartDiscount_Click(object sender, EventArgs e)
        {
            // Step 1: check cart is not empty
            if (_cart.Count == 0)
            {
                FormDialog.ShowMessage("Add at least one medicine to the cart first.", "Discount", "Warning");
                return;
            }

            // Step 2: ask the user to enter a discount amount
            string input = FormDialog.ShowInput("Enter discount amount (৳):", "Apply Discount");
            if (input == "")
            {
                return;
            }

            // Step 3: convert text to decimal and check it is valid
            decimal discount = 0;
            bool ok = decimal.TryParse(input, out discount);
            if (ok == false || discount < 0)
            {
                FormDialog.ShowMessage("Please enter a valid discount amount.", "Discount", "Warning");
                return;
            }

            // Step 4: save the discount and update all totals
            _orderDiscount = discount;
            UpdateTotals();
        }

        // Amount received box: update change due whenever text changes
        private void txtAmountReceived_TextChanged(object sender, EventArgs e)
        {
            UpdateTotals();
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            // Step 1: check cart is not empty
            if (_cart.Count == 0)
            {
                FormDialog.ShowMessage("Add at least one medicine to the cart before completing the sale.", "Cynapse POS", "Warning");
                return;
            }

            // Step 2: calculate total payable and amount received
            decimal payable = GetFinalPayable();
            decimal received = ParseAmount(txtAmountReceived.Text);

            // Step 3: check amount received is enough
            if (received < payable)
            {
                FormDialog.ShowMessage("Amount received (৳" + received.ToString("0.00") + ") is less than Final Payable (৳" + payable.ToString("0.00") + ").", "Cynapse POS", "Warning");
                txtAmountReceived.Focus();
                return;
            }

            // Step 4: find payment method (Cash / Card / bKash)
            string method = "Cash";
            if (btnPayCard.Checked == true)
            {
                method = "Card";
            }
            else if (btnPayBkash.Checked == true)
            {
                method = "bKash/MFS";
            }

            // Step 5: update medicine stock dynamically in the database
            for (int i = 0; i < _cart.Count; i++)
            {
                CartItem item = _cart[i];
                string updateSql = "UPDATE MedicineTbl SET StockQuantity = StockQuantity - @Qty WHERE MedicineId = @MedId;";
                SqlCommand cmd = new SqlCommand(updateSql, this.Da.Sqlcon);
                cmd.Parameters.AddWithValue("@Qty", item.Quantity);
                cmd.Parameters.AddWithValue("@MedId", item.MedicineId);
                cmd.ExecuteNonQuery();
            }

            // Step 6: calculate change amount
            decimal change = received - payable;

            // Step 7: show the success message
            string message = "Sale completed!\n" +
                "Invoice: #INV-" + DateTime.Now.Year + "-" + _invoiceSeq.ToString("0000") + "\n" +
                "Total: ৳" + payable.ToString("0.00") + " (" + method + ")\n" +
                "Change Due: ৳" + change.ToString("0.00");

            if (chkAutoPrint.Checked == true)
            {
                message = message + "\nReceipt queued for printing.";
            }

            FormDialog.ShowMessage(message, "Cynapse POS", "Info");

            // Step 8: start new sale and reload medicines to show updated stock
            StartNewSale();
            LoadMedicines();
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            // Step 1: ask confirmation first, so order is not cleared by mistake
            DialogResult answer = FormDialog.ShowConfirm("Are you sure you want to clear this order?", "Clear Order");
            if (answer == DialogResult.No)
            {
                return;
            }

            // Step 2: reset cart, payment method, and all labels
            ResetOrderState();

            // Step 3: put cursor back in search box
            txtSearchMedicine.Focus();
        }

        private void btnNavDashboard_Click(object sender, EventArgs e)
        {
            FormDashboard dashboard = new FormDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnNavInventory_Click(object sender, EventArgs e)
        {
            FormInventory inventory = new FormInventory();
            inventory.Show();
            this.Close();
        }

        private void btnNavPurchases_Click(object sender, EventArgs e)
        {
            FormPurchase purchase = new FormPurchase();
            purchase.Show();
            this.Close();
        }

        private void btnReturnLogin_Click(object sender, EventArgs e)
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            FormSupplier suppliers = new FormSupplier();
            suppliers.Show();
            this.Close();
        }
    }
}
