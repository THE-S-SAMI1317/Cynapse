using System;
using System.Drawing;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormDialog : Form
    {
        public FormDialog(string message, string title, string type, bool isConfirm)
        {
            InitializeComponent();

            lblTitle.Text = title;
            lblMessage.Text = message;

            if (type == "Warning")
            {
                pnlTopBar.FillColor = Color.FromArgb(245, 158, 11);
            }
            else if (type == "Question")
            {
                pnlTopBar.FillColor = Color.FromArgb(37, 99, 235);
            }
            else
            {
                pnlTopBar.FillColor = Color.FromArgb(13, 122, 111);
            }

            if (isConfirm == true)
            {
                btnOk.Visible = false;
                btnYes.Visible = true;
                btnNo.Visible = true;
                this.AcceptButton = btnYes;
                this.CancelButton = btnNo;
            }
            else
            {
                btnOk.Visible = true;
                btnYes.Visible = false;
                btnNo.Visible = false;
                this.AcceptButton = btnOk;
                this.CancelButton = btnOk;
            }
        }

        public static void ShowMessage(string message, string title, string type)
        {
            FormDialog dialog = new FormDialog(message, title, type, false);
            dialog.ShowDialog();
            dialog.Dispose();
        }

        public static DialogResult ShowConfirm(string message, string title)
        {
            FormDialog dialog = new FormDialog(message, title, "Question", true);
            DialogResult result = dialog.ShowDialog();
            dialog.Dispose();
            return result;
        }

        // Show an input box using FormDialog and return what the user typed
        public static string ShowInput(string message, string title)
        {
            FormDialog dialog = new FormDialog(message, title, "Info", true);
            dialog.lblMessage.Height = 40;
            dialog.txtInput.Visible = true;
            dialog.btnYes.Text = "Apply";
            dialog.btnNo.Text = "Cancel";
            dialog.txtInput.Focus();

            DialogResult result = dialog.ShowDialog();
            string text = "";
            if (result == DialogResult.Yes)
            {
                text = dialog.txtInput.Text.Trim();
            }

            dialog.Dispose();
            return text;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        }
    }
}
