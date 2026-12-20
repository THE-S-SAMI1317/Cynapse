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
