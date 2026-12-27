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
    public partial class FormAddPurchase : Form
    {
        public FormAddPurchase()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.LoadCombos();
        }

        private DataAccess Da { get; set; }

        
        private decimal totalAmount = 0;

        private void LoadCombos()
        {
            var suppliers = this.Da.ExecuteQuery("select SupplierId, SupplierName from SupplierTbl;");
            this.cmbSupplier.DisplayMember = "SupplierName";
            this.cmbSupplier.ValueMember = "SupplierId";
            this.cmbSupplier.DataSource = suppliers.Tables[0];

            var medicines = this.Da.ExecuteQuery("select MedicineId, MedicineName from MedicineTbl;");
            this.cmbMedicine.DisplayMember = "MedicineName";
            this.cmbMedicine.ValueMember = "MedicineId";
            this.cmbMedicine.DataSource = medicines.Tables[0];
        }

        private void UpdateTotal()
        {
            totalAmount = 0;

            for (int i = 0; i < this.dgvPurchaseItems.Rows.Count; i++)
            {
                totalAmount = totalAmount + Convert.ToDecimal(this.dgvPurchaseItems.Rows[i].Cells["colPurchaseSubtotal"].Value);
            }

            this.lblTotalAmount.Text = "Total: ৳" + totalAmount.ToString("0.00");
        }

        private void btnAddLine_Click(object sender, EventArgs e)
        {

        }

        private void dgvPurchaseItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex >= 0 && this.dgvPurchaseItems.Columns[e.ColumnIndex].Name == "colPurchaseRemove")
            {
                this.dgvPurchaseItems.Rows.RemoveAt(e.RowIndex);
                this.UpdateTotal();
            }
        }

        private bool IsValidToSave()
        {
            if (this.cmbSupplier.SelectedIndex == -1 || this.dgvPurchaseItems.Rows.Count < 1)
                return false;
            else
                return true;
        }

        private void btnSavePurchase_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    FormDialog.ShowMessage("Please select supplier and add at least one medicine", "Cynapse", "Warning");
                    return;
                }

                string date = this.dtpPurchaseDate.Value.ToString("yyyy-MM-dd");

                var sql = @"insert into PurchaseTbl (PurchaseDate, SupplierId, UserId, TotalAmount) values('"
                        + date + "', "
                        + this.cmbSupplier.SelectedValue + ", '"
                        + Login.LoggedInUserId + "', "
                        + totalAmount.ToString("0.00") + ");";

                var count = this.Da.ExecuteDmlQuery(sql);

                if (count != 1)
                {
                    FormDialog.ShowMessage("Data hasn't been added", "Cynapse", "Warning");
                    return;
                }

                var ds = this.Da.ExecuteQuery("select ISNULL(MAX(PurchaseId), 0) from PurchaseTbl;");
                int purchaseId = Convert.ToInt32(ds.Tables[0].Rows[0][0]);

                for (int i = 0; i < this.dgvPurchaseItems.Rows.Count; i++)
                {
                    var row = this.dgvPurchaseItems.Rows[i];

                    var itemSql = @"insert into PurchaseItemTbl (PurchaseId, MedicineId, Quantity, UnitCost, Subtotal) values("
                        + purchaseId + ", "
                        + row.Cells["colPurchaseMedId"].Value + ", "
                        + row.Cells["colPurchaseQty"].Value + ", "
                        + row.Cells["colPurchaseCost"].Value + ", "
                        + row.Cells["colPurchaseSubtotal"].Value + ");";

                    this.Da.ExecuteDmlQuery(itemSql);

                    var stockSql = "update MedicineTbl set StockQuantity = StockQuantity + "
                        + row.Cells["colPurchaseQty"].Value
                        + " where MedicineId = " + row.Cells["colPurchaseMedId"].Value + ";";

                    this.Da.ExecuteDmlQuery(stockSql);
                }

                FormDialog.ShowMessage("Data added", "Cynapse", "Info");
                this.Close();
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
