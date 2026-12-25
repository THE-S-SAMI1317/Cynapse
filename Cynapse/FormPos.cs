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
    public partial class pos : Form
    {

        private DataAccess Da { get; set; }
        public pos()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        // One medicine item added to the cart
        class CartItem
        {
            public string Name = "";
            public decimal UnitPrice = 0;
            public int Quantity = 0;
            public decimal Discount = 0;
        }

        List<CartItem> _cart = new List<CartItem>();
        int _invoiceSeq = 8840;

        decimal GetFinalPayable()
        {
            decimal payable = 0;
            for (int i = 0; i < _cart.Count; i++)
            {
                payable = payable + (_cart[i].UnitPrice * _cart[i].Quantity - _cart[i].Discount);
            }
            return payable;
        }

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

        void StartNewSale()
        {
            _cart.Clear();
            dgvCart.Rows.Clear();
            txtAmountReceived.Clear();
            _invoiceSeq = _invoiceSeq + 1;
            lblCartTitle.Text = "Cart (Invoice: #INV-2026-" + _invoiceSeq + ")";
            txtSearchMedicine.Focus();
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            // Step 1: check cart is not empty
            if (_cart.Count == 0)
            {
                MessageBox.Show("Add at least one medicine to the cart before completing the sale.", "Cynapse POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Step 2: calculate total payable and amount received
            decimal payable = GetFinalPayable();
            decimal received = ParseAmount(txtAmountReceived.Text);

            // Step 3: check amount received is enough
            if (received < payable)
            {
                MessageBox.Show("Amount received (৳" + received.ToString("0.00") + ") is less than Final Payable (৳" + payable.ToString("0.00") + ").", "Cynapse POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            // Step 5: calculate change amount
            decimal change = received - payable;

            // Step 6: make the success message line by line
            // \n means new line in the message
            string message = "Sale completed!\n" +
                "Invoice: #INV-2026-" + _invoiceSeq + "\n" +
                "Total: ৳" + payable.ToString("0.00") + " (" + method + ")\n" +
                "Change Due: ৳" + change.ToString("0.00");

            if (chkAutoPrint.Checked == true)
            {
                message = message + "\nReceipt queued for printing.";
            }

            MessageBox.Show(message, "Cynapse POS", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Step 7: start new sale (clear cart, new invoice number)
            StartNewSale();
        }

        private void btnClearOrder_Click(object sender, EventArgs e)
        {
            // Step 1: ask confirmation first, so order is not cleared by mistake
            DialogResult answer = MessageBox.Show("Are you sure you want to clear this order?", "Clear Order", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.No)
            {
                return;
            }

            // Step 2: clear the cart list and the cart grid/table
            _cart.Clear();
            dgvCart.Rows.Clear();

            // Step 3: clear the amount received box
            txtAmountReceived.Clear();

            // Step 4: set payment method back to Cash
            btnPayCash.Checked = true;

            // Step 5: reset all amount labels to zero
            lblItemsCountValue.Text = "0 Items / 0 Units";
            lblSubtotalValue.Text = "৳0.00";
            lblDiscountValue.Text = "-৳0.00";
            lblVatValue.Text = "৳0.00";
            lblFinalPayableValue.Text = "৳0.00";
            lblChangeDueValue.Text = "৳0.00";
            lblCartTotalsSummary.Text = "Total Items: 0   |   Total Units: 0";

            // Step 6: put cursor back in search box
            // Note: invoice number is NOT changed, because sale is not completed yet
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

        private void btnNavQuickAdd_Click(object sender, EventArgs e)
        {
            txtSearchMedicine.Focus();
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
