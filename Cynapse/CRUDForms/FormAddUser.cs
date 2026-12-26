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
    public partial class FormAddUser : Form
    {
        public FormAddUser()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }
        private DataAccess Da { get; set; }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(this.cmbRole.Text) ||
               string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtPhone.Text))
                return false;
            else
                return true;
        }

 

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please fill all the empty fields", "Warning", "Warning");
                    return;
                }

                var query = "select * from UserTbl where UserId = '" + this.txtUserId.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    FormDialog.ShowMessage("This User ID already exists.", "Cynapse", "Warning");
                    return;
                }

                var sql = @"insert into UserTbl values('" + this.txtUserId.Text + "', '"
                        + this.txtUserName.Text + "', '"
                        + this.cmbRole.Text + "', '"
                        + this.txtPassword.Text + "', '"
                        + this.txtPhone.Text + "', "
                        + (this.chkIsActive.Checked ? "1" : "0") + ");";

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

    }
}