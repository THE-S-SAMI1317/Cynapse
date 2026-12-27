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
    public partial class FormAddMed : Form
    {
        public FormAddMed()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.LoadCombos();
        }
        
        private DataAccess Da { get; set; }

        private void LoadCombos()
        {
            var units = this.Da.ExecuteQuery("select UnitId, UnitName from MedUnitTbl;");
            this.cmbUnitName.DisplayMember = "UnitName";
            this.cmbUnitName.ValueMember = "UnitId";
            this.cmbUnitName.DataSource = units.Tables[0];

            var manufacturers = this.Da.ExecuteQuery("select ManufacturerId, ManufacturerName from ManufacturerTbl;");
            this.cmbManufacturer.DisplayMember = "ManufacturerName";
            this.cmbManufacturer.ValueMember = "ManufacturerId";
            this.cmbManufacturer.DataSource = manufacturers.Tables[0];
        }

        private bool IsValidToSave()
        {
            decimal price;
            if (string.IsNullOrEmpty(this.txtMedicineName.Text) ||
                string.IsNullOrEmpty(this.txtSellingPrice.Text) ||
                !decimal.TryParse(this.txtSellingPrice.Text, out price) ||
                this.cmbUnitName.SelectedIndex == -1 ||
                this.cmbManufacturer.SelectedIndex == -1)
                return false;
            else
                return true;
        }

        private void btnSaveMedicine_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please fill all the empty fields", "Cynapse", "Warning");
                    return;
                }

                
                var query = "select * from MedicineTbl where MedicineName = '" + this.txtMedicineName.Text + "';";
                var ds = this.Da.ExecuteQuery(query);

                if (ds.Tables[0].Rows.Count == 1)
                {
                    FormDialog.ShowMessage("A medicine with this name already exists.", "Cynapse", "Warning");
                    return;
                }

                
                var sql = @"insert into MedicineTbl (MedicineName, SellingPrice, StockQuantity, UnitId, ManufacturerId) values('"
                            + this.txtMedicineName.Text + "', "
                            + this.txtSellingPrice.Text + ", "
                            + Convert.ToInt32(this.numStockQuantity.Value) + ", "
                            + this.cmbUnitName.SelectedValue + ", "
                            + this.cmbManufacturer.SelectedValue + ");";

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
