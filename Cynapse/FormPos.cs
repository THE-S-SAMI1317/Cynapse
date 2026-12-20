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
        public pos()
        {
            InitializeComponent();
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
            lblCartTitle.Text = "Current Transaction Cart (Invoice: #INV-2026-" + _invoiceSeq + ")";
            txtSearchMedicine.Focus();
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {

            if (_cart.Count == 0)
            {
                MessageBox.Show("Add at least one medicine to the cart before completing the sale.", "Cynapse POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal payable = GetFinalPayable();
            decimal received = ParseAmount(txtAmountReceived.Text);
            if (received < payable)
            {
                MessageBox.Show(string.Format("Amount received (৳{0:0.00}) is less than Final Payable (৳{1:0.00}).", received, payable), "Cynapse POS", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAmountReceived.Focus();
                return;
            }

            string method = btnPayCard.Checked ? "Card" : (btnPayBkash.Checked ? "bKash/MFS" : "Cash");
            MessageBox.Show(
                string.Format("Sale completed!\nInvoice: #INV-2026-{0}\nTotal: ৳{1:0.00} ({2})\nChange Due: ৳{3:0.00}{4}",
                    _invoiceSeq,
                    payable,
                    method,
                    received - payable,
                    chkAutoPrint.Checked ? "\nReceipt queued for printing." : string.Empty),
                "Cynapse POS",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            StartNewSale();
        }
    }
}
