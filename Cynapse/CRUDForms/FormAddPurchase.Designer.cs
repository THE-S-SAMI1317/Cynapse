namespace Cynapse.CRUDForms
{
    partial class FormAddPurchase
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbSupplier = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblPurchaseDate = new System.Windows.Forms.Label();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.lblMedicine = new System.Windows.Forms.Label();
            this.cmbMedicine = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.numQuantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblUnitCost = new System.Windows.Forms.Label();
            this.txtUnitCost = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnAddLine = new Guna.UI2.WinForms.Guna2Button();
            this.dgvPurchaseItems = new System.Windows.Forms.DataGridView();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.btnSavePurchase = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            this.colPurchaseMedId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseMedName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseQty = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseCost = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(291, 41);
            this.lblTitle.TabIndex = 17;
            this.lblTitle.Text = "Add Purchase Form";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(24, 58);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(468, 23);
            this.lblSubtitle.TabIndex = 18;
            this.lblSubtitle.Text = "Select supplier, add purchased medicines, and update stock.";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSupplier.Location = new System.Drawing.Point(24, 94);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(72, 23);
            this.lblSupplier.TabIndex = 19;
            this.lblSupplier.Text = "Supplier";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.BackColor = System.Drawing.Color.Transparent;
            this.cmbSupplier.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.cmbSupplier.BorderRadius = 8;
            this.cmbSupplier.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FocusedColor = System.Drawing.Color.Empty;
            this.cmbSupplier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbSupplier.ItemHeight = 30;
            this.cmbSupplier.Location = new System.Drawing.Point(24, 118);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(360, 36);
            this.cmbSupplier.TabIndex = 20;
            // 
            // lblPurchaseDate
            // 
            this.lblPurchaseDate.AutoSize = true;
            this.lblPurchaseDate.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblPurchaseDate.Location = new System.Drawing.Point(404, 94);
            this.lblPurchaseDate.Name = "lblPurchaseDate";
            this.lblPurchaseDate.Size = new System.Drawing.Size(120, 23);
            this.lblPurchaseDate.TabIndex = 21;
            this.lblPurchaseDate.Text = "Purchase Date";
            // 
            // dtpPurchaseDate
            // 
            this.dtpPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpPurchaseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpPurchaseDate.Location = new System.Drawing.Point(404, 122);
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            this.dtpPurchaseDate.Size = new System.Drawing.Size(212, 30);
            this.dtpPurchaseDate.TabIndex = 22;
            // 
            // lblMedicine
            // 
            this.lblMedicine.AutoSize = true;
            this.lblMedicine.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMedicine.Location = new System.Drawing.Point(24, 168);
            this.lblMedicine.Name = "lblMedicine";
            this.lblMedicine.Size = new System.Drawing.Size(80, 23);
            this.lblMedicine.TabIndex = 23;
            this.lblMedicine.Text = "Medicine";
            // 
            // cmbMedicine
            // 
            this.cmbMedicine.BackColor = System.Drawing.Color.Transparent;
            this.cmbMedicine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.cmbMedicine.BorderRadius = 8;
            this.cmbMedicine.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbMedicine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMedicine.FocusedColor = System.Drawing.Color.Empty;
            this.cmbMedicine.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbMedicine.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbMedicine.ItemHeight = 30;
            this.cmbMedicine.Location = new System.Drawing.Point(24, 192);
            this.cmbMedicine.Name = "cmbMedicine";
            this.cmbMedicine.Size = new System.Drawing.Size(250, 36);
            this.cmbMedicine.TabIndex = 24;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblQuantity.Location = new System.Drawing.Point(286, 168);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(77, 23);
            this.lblQuantity.TabIndex = 25;
            this.lblQuantity.Text = "Quantity";
            // 
            // numQuantity
            // 
            this.numQuantity.BackColor = System.Drawing.Color.Transparent;
            this.numQuantity.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.numQuantity.BorderRadius = 8;
            this.numQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numQuantity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numQuantity.Location = new System.Drawing.Point(286, 192);
            this.numQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numQuantity.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numQuantity.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numQuantity.Name = "numQuantity";
            this.numQuantity.Size = new System.Drawing.Size(96, 36);
            this.numQuantity.TabIndex = 26;
            this.numQuantity.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblUnitCost
            // 
            this.lblUnitCost.AutoSize = true;
            this.lblUnitCost.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblUnitCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUnitCost.Location = new System.Drawing.Point(394, 168);
            this.lblUnitCost.Name = "lblUnitCost";
            this.lblUnitCost.Size = new System.Drawing.Size(116, 23);
            this.lblUnitCost.TabIndex = 27;
            this.lblUnitCost.Text = "Unit Cost (৳)";
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtUnitCost.BorderRadius = 8;
            this.txtUnitCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUnitCost.DefaultText = "";
            this.txtUnitCost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtUnitCost.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUnitCost.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtUnitCost.Location = new System.Drawing.Point(394, 192);
            this.txtUnitCost.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.PlaceholderText = "e.g. 12.00";
            this.txtUnitCost.SelectedText = "";
            this.txtUnitCost.Size = new System.Drawing.Size(112, 36);
            this.txtUnitCost.TabIndex = 28;
            // 
            // btnAddLine
            // 
            this.btnAddLine.BorderRadius = 8;
            this.btnAddLine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddLine.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.btnAddLine.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnAddLine.ForeColor = System.Drawing.Color.White;
            this.btnAddLine.Location = new System.Drawing.Point(518, 192);
            this.btnAddLine.Name = "btnAddLine";
            this.btnAddLine.Size = new System.Drawing.Size(98, 36);
            this.btnAddLine.TabIndex = 29;
            this.btnAddLine.Text = "+ Add";
            this.btnAddLine.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // dgvPurchaseItems
            // 
            this.dgvPurchaseItems.AllowUserToAddRows = false;
            this.dgvPurchaseItems.AllowUserToDeleteRows = false;
            this.dgvPurchaseItems.AllowUserToResizeRows = false;
            this.dgvPurchaseItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPurchaseItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvPurchaseItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPurchaseMedId,
            this.colPurchaseMedName,
            this.colPurchaseQty,
            this.colPurchaseCost,
            this.colPurchaseSubtotal});
            this.dgvPurchaseItems.Location = new System.Drawing.Point(24, 244);
            this.dgvPurchaseItems.Name = "dgvPurchaseItems";
            this.dgvPurchaseItems.ReadOnly = true;
            this.dgvPurchaseItems.RowHeadersVisible = false;
            this.dgvPurchaseItems.RowHeadersWidth = 51;
            this.dgvPurchaseItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPurchaseItems.Size = new System.Drawing.Size(592, 210);
            this.dgvPurchaseItems.TabIndex = 30;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTotalAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTotalAmount.Location = new System.Drawing.Point(24, 476);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(126, 28);
            this.lblTotalAmount.TabIndex = 31;
            this.lblTotalAmount.Text = "Total: ৳0.00";
            // 
            // btnSavePurchase
            // 
            this.btnSavePurchase.BorderRadius = 8;
            this.btnSavePurchase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSavePurchase.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.btnSavePurchase.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnSavePurchase.ForeColor = System.Drawing.Color.White;
            this.btnSavePurchase.Location = new System.Drawing.Point(346, 468);
            this.btnSavePurchase.Name = "btnSavePurchase";
            this.btnSavePurchase.Size = new System.Drawing.Size(148, 40);
            this.btnSavePurchase.TabIndex = 32;
            this.btnSavePurchase.Text = "Save";
            this.btnSavePurchase.Click += new System.EventHandler(this.btnSavePurchase_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.BorderThickness = 1;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FillColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancel.Location = new System.Drawing.Point(506, 468);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.TabIndex = 33;
            this.btnCancel.Text = "Cancel";
            // 
            // colPurchaseMedId
            // 
            this.colPurchaseMedId.DataPropertyName = "MedicineId";
            this.colPurchaseMedId.FillWeight = 14F;
            this.colPurchaseMedId.HeaderText = "ID";
            this.colPurchaseMedId.MinimumWidth = 6;
            this.colPurchaseMedId.Name = "colPurchaseMedId";
            this.colPurchaseMedId.ReadOnly = true;
            // 
            // colPurchaseMedName
            // 
            this.colPurchaseMedName.DataPropertyName = "MedicineName";
            this.colPurchaseMedName.FillWeight = 36F;
            this.colPurchaseMedName.HeaderText = "Medicine";
            this.colPurchaseMedName.MinimumWidth = 6;
            this.colPurchaseMedName.Name = "colPurchaseMedName";
            this.colPurchaseMedName.ReadOnly = true;
            // 
            // colPurchaseQty
            // 
            this.colPurchaseQty.DataPropertyName = "Quantity";
            this.colPurchaseQty.FillWeight = 14F;
            this.colPurchaseQty.HeaderText = "Qty";
            this.colPurchaseQty.MinimumWidth = 6;
            this.colPurchaseQty.Name = "colPurchaseQty";
            this.colPurchaseQty.ReadOnly = true;
            // 
            // colPurchaseCost
            // 
            this.colPurchaseCost.DataPropertyName = "UnitCost";
            this.colPurchaseCost.FillWeight = 18F;
            this.colPurchaseCost.HeaderText = "Unit Cost";
            this.colPurchaseCost.MinimumWidth = 6;
            this.colPurchaseCost.Name = "colPurchaseCost";
            this.colPurchaseCost.ReadOnly = true;
            // 
            // colPurchaseSubtotal
            // 
            this.colPurchaseSubtotal.DataPropertyName = "Subtotal";
            this.colPurchaseSubtotal.FillWeight = 18F;
            this.colPurchaseSubtotal.HeaderText = "Subtotal";
            this.colPurchaseSubtotal.MinimumWidth = 6;
            this.colPurchaseSubtotal.Name = "colPurchaseSubtotal";
            this.colPurchaseSubtotal.ReadOnly = true;
            // 
            // FormAddPurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 526);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.cmbSupplier);
            this.Controls.Add(this.lblPurchaseDate);
            this.Controls.Add(this.dtpPurchaseDate);
            this.Controls.Add(this.lblMedicine);
            this.Controls.Add(this.cmbMedicine);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.numQuantity);
            this.Controls.Add(this.lblUnitCost);
            this.Controls.Add(this.txtUnitCost);
            this.Controls.Add(this.btnAddLine);
            this.Controls.Add(this.dgvPurchaseItems);
            this.Controls.Add(this.lblTotalAmount);
            this.Controls.Add(this.btnSavePurchase);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FormAddPurchase";
            this.Text = "FormAddPurchase";
            ((System.ComponentModel.ISupportInitialize)(this.numQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblSupplier;
        private Guna.UI2.WinForms.Guna2ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblPurchaseDate;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.Label lblMedicine;
        private Guna.UI2.WinForms.Guna2ComboBox cmbMedicine;
        private System.Windows.Forms.Label lblQuantity;
        private Guna.UI2.WinForms.Guna2NumericUpDown numQuantity;
        private System.Windows.Forms.Label lblUnitCost;
        private Guna.UI2.WinForms.Guna2TextBox txtUnitCost;
        private Guna.UI2.WinForms.Guna2Button btnAddLine;
        private System.Windows.Forms.DataGridView dgvPurchaseItems;
        private System.Windows.Forms.Label lblTotalAmount;
        private Guna.UI2.WinForms.Guna2Button btnSavePurchase;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseMedId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseMedName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseQty;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseCost;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseSubtotal;
    }
}