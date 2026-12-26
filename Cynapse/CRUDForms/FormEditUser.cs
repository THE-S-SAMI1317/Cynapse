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
    public partial class FormEditUser : Form
    {
        public FormEditUser()
        {
            InitializeComponent();
            this.Da = new DataAccess();
           

        }
        private DataAccess Da { get; set; }

       
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(txtUserName.Text) || string.IsNullOrEmpty(this.cmbRole.Text) ||
               string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.txtPhone.Text))
                return false;
            else
                return true;
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please fill all the empty fields", "Cynapse", "Warning");
                    return;
                }

                
                var query = "select * from UserTbl where UserId = '" + this.txtUserId.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count != 1)
                {
                    FormDialog.ShowMessage("No user found with this ID.", "Cynapse", "Warning");
                    return;
                }

           
                var sql = @"update UserTbl
                    set UserName = '" + this.txtUserName.Text + @"',
                    Role = '" + this.cmbRole.Text + @"',
                    Password = '" + this.txtPassword.Text + @"',
                    Phone = '" + this.txtPhone.Text + @"',
                    IsActive = " + (this.chkIsActive.Checked ? "1" : "0") + @"
                    where UserId = '" + this.txtUserId.Text + "';";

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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void LoadUser(string userId, string userName, string role, string phone, bool isActive)
        {
            this.txtUserId.Text = userId;
            this.txtUserName.Text = userName;
            this.cmbRole.Text = role;
            this.txtPhone.Text = phone;
            this.chkIsActive.Checked = isActive;
            this.txtUserId.ReadOnly = true;
        }
    }
}
