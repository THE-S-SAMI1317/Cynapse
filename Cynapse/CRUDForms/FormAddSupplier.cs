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
    public partial class FormAddSupplier : Form
    {
        public FormAddSupplier()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private DataAccess Da { get; set; }

        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtSupplierName.Text) ||
                string.IsNullOrEmpty(this.txtAddress.Text) ||
                string.IsNullOrEmpty(this.txtPhone.Text))
                return false;
            else
                return true;
        }

        private void btnSaveSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please fill all the empty fields", "Cynapse", "Warning");
                    return;
                }

                
                var query = "select * from SupplierTbl where SupplierName = '" + this.txtSupplierName.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    FormDialog.ShowMessage("A supplier with this name already exists.", "Cynapse", "Warning");
                    return;
                }

                
                var sql = @"insert into SupplierTbl (SupplierName, Address, Phone) values('"
                            + this.txtSupplierName.Text + "', '"
                            + this.txtAddress.Text + "', '"
                            + this.txtPhone.Text + "');";

                var count = this.Da.ExecuteDmlQuery(sql);

                if (count == 1)
                {
                    FormDialog.ShowMessage("Data added", "Cynapse", "Info");
                    this.Close();
                }
                else
                    FormDialog.ShowMessage("Data hasn't been added", "Cynapse", "Warning");
            }
            catch (Exception exc)
            {
                FormDialog.ShowMessage("An error has occured:\n" + exc.Message, "Cynapse", "Warning");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
