using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cynapse.CRUDForms
{
    public partial class FormEditSupplier : Form
    {
        public FormEditSupplier()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private DataAccess Da { get; set; }
        private string supplierId = "";
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtSupplierName.Text) ||
                string.IsNullOrEmpty(this.txtAddress.Text) ||
                string.IsNullOrEmpty(this.txtPhone.Text))
                return false;
            else
                return true;
        }

        public void LoadSupplier(string supplierId, string supplierName, string address, string phone)
        {
            this.supplierId = supplierId;
            this.txtSupplierName.Text = supplierName;
            this.txtAddress.Text = address;
            this.txtPhone.Text = phone;
        }



        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please fill all the empty fields", "Cynapse", "Warning");
                    return;
                }

                // Guard: this form UPDATES only, so the supplier must already exist
                var query = "select * from SupplierTbl where SupplierId = '" + this.supplierId + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count != 1)
                {
                    FormDialog.ShowMessage("No supplier found with this ID.", "Cynapse", "Warning");
                    return;
                }

                var sql = @"update SupplierTbl
                    set SupplierName = '" + this.txtSupplierName.Text + @"',
                    Address = '" + this.txtAddress.Text + @"',
                    Phone = '" + this.txtPhone.Text + @"'
                    where SupplierId = '" + this.supplierId + "';";

                var count = this.Da.ExecuteDmlQuery(sql);

                if (count == 1)
                {
                    FormDialog.ShowMessage("Data updated", "Cynapse", "Info");
                    this.Close();
                }
                else
                    FormDialog.ShowMessage("Data hasn't been updated", "Cynapse", "Warning");
            }
            catch (Exception exc)
            {
                FormDialog.ShowMessage("An error has occured:\n" + exc.Message, "Cynapse", "Warning");
            }
        }

        private void btnCancel_Click_1(object sender, EventArgs e)
        {
            this.Close():
        }
    }
}
