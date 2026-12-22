namespace Cynapse
{
    partial class AddInputForm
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
            this.lblMedicineName = new System.Windows.Forms.Label();
            this.txtMedicineName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblGenericName = new System.Windows.Forms.Label();
            this.txtGenericName = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblBatchNumber = new System.Windows.Forms.Label();
            this.txtBatchNumber = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStockQuantity = new System.Windows.Forms.Label();
            this.numStockQuantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblUnitCategory = new System.Windows.Forms.Label();
            this.cmbUnitCategory = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblSellingPrice = new System.Windows.Forms.Label();
            this.txtSellingPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.chkActiveStock = new Guna.UI2.WinForms.Guna2CheckBox();
            this.btnSaveInput = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(28, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(235, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AddInput Form";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(28, 62);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(446, 25);
            this.lblSubtitle.TabIndex = 1;
            this.lblSubtitle.Text = "Enter medicine input details below to add to inventory.";
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMedicineName.Location = new System.Drawing.Point(28, 104);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(143, 25);
            this.lblMedicineName.TabIndex = 2;
            this.lblMedicineName.Text = "Medicine Name";
            // 
            // txtMedicineName
            // 
            this.txtMedicineName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtMedicineName.BorderRadius = 8;
            this.txtMedicineName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMedicineName.DefaultText = "";
            this.txtMedicineName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtMedicineName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtMedicineName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMedicineName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtMedicineName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtMedicineName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtMedicineName.Location = new System.Drawing.Point(28, 130);
            this.txtMedicineName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtMedicineName.PlaceholderText = "Enter medicine name...";
            this.txtMedicineName.SelectedText = "";
            this.txtMedicineName.Size = new System.Drawing.Size(484, 38);
            this.txtMedicineName.TabIndex = 3;
            // 
            // lblGenericName
            // 
            this.lblGenericName.AutoSize = true;
            this.lblGenericName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblGenericName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblGenericName.Location = new System.Drawing.Point(28, 184);
            this.lblGenericName.Name = "lblGenericName";
            this.lblGenericName.Size = new System.Drawing.Size(130, 25);
            this.lblGenericName.TabIndex = 4;
            this.lblGenericName.Text = "Generic Name";
            // 
            // txtGenericName
            // 
            this.txtGenericName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtGenericName.BorderRadius = 8;
            this.txtGenericName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGenericName.DefaultText = "";
            this.txtGenericName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtGenericName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtGenericName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGenericName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtGenericName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtGenericName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtGenericName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtGenericName.Location = new System.Drawing.Point(28, 210);
            this.txtGenericName.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtGenericName.Name = "txtGenericName";
            this.txtGenericName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtGenericName.PlaceholderText = "Enter generic name...";
            this.txtGenericName.SelectedText = "";
            this.txtGenericName.Size = new System.Drawing.Size(484, 38);
            this.txtGenericName.TabIndex = 5;
            // 
            // lblBatchNumber
            // 
            this.lblBatchNumber.AutoSize = true;
            this.lblBatchNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblBatchNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblBatchNumber.Location = new System.Drawing.Point(28, 264);
            this.lblBatchNumber.Name = "lblBatchNumber";
            this.lblBatchNumber.Size = new System.Drawing.Size(131, 25);
            this.lblBatchNumber.TabIndex = 6;
            this.lblBatchNumber.Text = "Batch Number";
            // 
            // txtBatchNumber
            // 
            this.txtBatchNumber.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtBatchNumber.BorderRadius = 8;
            this.txtBatchNumber.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBatchNumber.DefaultText = "";
            this.txtBatchNumber.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtBatchNumber.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtBatchNumber.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBatchNumber.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtBatchNumber.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtBatchNumber.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtBatchNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtBatchNumber.Location = new System.Drawing.Point(28, 290);
            this.txtBatchNumber.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtBatchNumber.Name = "txtBatchNumber";
            this.txtBatchNumber.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtBatchNumber.PlaceholderText = "e.g. BAT-10492";
            this.txtBatchNumber.SelectedText = "";
            this.txtBatchNumber.Size = new System.Drawing.Size(234, 38);
            this.txtBatchNumber.TabIndex = 7;
            // 
            // lblStockQuantity
            // 
            this.lblStockQuantity.AutoSize = true;
            this.lblStockQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStockQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStockQuantity.Location = new System.Drawing.Point(28, 344);
            this.lblStockQuantity.Name = "lblStockQuantity";
            this.lblStockQuantity.Size = new System.Drawing.Size(134, 25);
            this.lblStockQuantity.TabIndex = 10;
            this.lblStockQuantity.Text = "Stock Quantity";
            // 
            // numStockQuantity
            // 
            this.numStockQuantity.BackColor = System.Drawing.Color.Transparent;
            this.numStockQuantity.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.numStockQuantity.BorderRadius = 8;
            this.numStockQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numStockQuantity.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.numStockQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.numStockQuantity.Location = new System.Drawing.Point(28, 370);
            this.numStockQuantity.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numStockQuantity.Name = "numStockQuantity";
            this.numStockQuantity.Size = new System.Drawing.Size(234, 38);
            this.numStockQuantity.TabIndex = 11;
            this.numStockQuantity.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblUnitCategory
            // 
            this.lblUnitCategory.AutoSize = true;
            this.lblUnitCategory.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblUnitCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUnitCategory.Location = new System.Drawing.Point(282, 280);
            this.lblUnitCategory.Name = "lblUnitCategory";
            this.lblUnitCategory.Size = new System.Drawing.Size(141, 25);
            this.lblUnitCategory.TabIndex = 12;
            this.lblUnitCategory.Text = "Unit / Category";
            // 
            // cmbUnitCategory
            // 
            this.cmbUnitCategory.BackColor = System.Drawing.Color.Transparent;
            this.cmbUnitCategory.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.cmbUnitCategory.BorderRadius = 8;
            this.cmbUnitCategory.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbUnitCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnitCategory.FocusedColor = System.Drawing.Color.Empty;
            this.cmbUnitCategory.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbUnitCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbUnitCategory.ItemHeight = 30;
            this.cmbUnitCategory.Items.AddRange(new object[] {
            "Tablet",
            "Capsule",
            "Syrup",
            "Injection"});
            this.cmbUnitCategory.Location = new System.Drawing.Point(278, 308);
            this.cmbUnitCategory.Name = "cmbUnitCategory";
            this.cmbUnitCategory.Size = new System.Drawing.Size(234, 36);
            this.cmbUnitCategory.TabIndex = 13;
            // 
            // lblSellingPrice
            // 
            this.lblSellingPrice.AutoSize = true;
            this.lblSellingPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSellingPrice.Location = new System.Drawing.Point(28, 424);
            this.lblSellingPrice.Name = "lblSellingPrice";
            this.lblSellingPrice.Size = new System.Drawing.Size(153, 25);
            this.lblSellingPrice.TabIndex = 14;
            this.lblSellingPrice.Text = "Selling Price (৳)";
            // 
            // txtSellingPrice
            // 
            this.txtSellingPrice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtSellingPrice.BorderRadius = 8;
            this.txtSellingPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSellingPrice.DefaultText = "2.50";
            this.txtSellingPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSellingPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSellingPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSellingPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSellingPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtSellingPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSellingPrice.Location = new System.Drawing.Point(28, 450);
            this.txtSellingPrice.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.txtSellingPrice.Name = "txtSellingPrice";
            this.txtSellingPrice.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtSellingPrice.PlaceholderText = "";
            this.txtSellingPrice.SelectedText = "";
            this.txtSellingPrice.Size = new System.Drawing.Size(234, 38);
            this.txtSellingPrice.TabIndex = 15;
            // 
            // chkActiveStock
            // 
            this.chkActiveStock.AutoSize = true;
            this.chkActiveStock.Checked = true;
            this.chkActiveStock.CheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.chkActiveStock.CheckedState.BorderRadius = 3;
            this.chkActiveStock.CheckedState.BorderThickness = 0;
            this.chkActiveStock.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.chkActiveStock.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkActiveStock.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkActiveStock.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkActiveStock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.chkActiveStock.Location = new System.Drawing.Point(28, 504);
            this.chkActiveStock.Name = "chkActiveStock";
            this.chkActiveStock.Size = new System.Drawing.Size(202, 29);
            this.chkActiveStock.TabIndex = 16;
            this.chkActiveStock.Text = "Mark as active stock";
            this.chkActiveStock.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.chkActiveStock.UncheckedState.BorderRadius = 3;
            this.chkActiveStock.UncheckedState.BorderThickness = 1;
            this.chkActiveStock.UncheckedState.FillColor = System.Drawing.Color.White;
            // 
            // btnSaveInput
            // 
            this.btnSaveInput.BorderRadius = 8;
            this.btnSaveInput.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveInput.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveInput.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveInput.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveInput.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveInput.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.btnSaveInput.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSaveInput.ForeColor = System.Drawing.Color.White;
            this.btnSaveInput.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnSaveInput.Location = new System.Drawing.Point(260, 590);
            this.btnSaveInput.Name = "btnSaveInput";
            this.btnSaveInput.Size = new System.Drawing.Size(130, 42);
            this.btnSaveInput.TabIndex = 17;
            this.btnSaveInput.Text = "Save Input";
            // 
            // btnCancel
            // 
            this.btnCancel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCancel.BorderRadius = 8;
            this.btnCancel.BorderThickness = 1;
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCancel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCancel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCancel.FillColor = System.Drawing.Color.White;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCancel.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.btnCancel.Location = new System.Drawing.Point(402, 590);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 42);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Cancel";
            // 
            // AddInputForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(540, 660);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSaveInput);
            this.Controls.Add(this.chkActiveStock);
            this.Controls.Add(this.txtSellingPrice);
            this.Controls.Add(this.lblSellingPrice);
            this.Controls.Add(this.cmbUnitCategory);
            this.Controls.Add(this.lblUnitCategory);
            this.Controls.Add(this.numStockQuantity);
            this.Controls.Add(this.lblStockQuantity);
            this.Controls.Add(this.txtBatchNumber);
            this.Controls.Add(this.lblBatchNumber);
            this.Controls.Add(this.txtGenericName);
            this.Controls.Add(this.lblGenericName);
            this.Controls.Add(this.txtMedicineName);
            this.Controls.Add(this.lblMedicineName);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddInputForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AddInput Form";
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblMedicineName;
        private Guna.UI2.WinForms.Guna2TextBox txtMedicineName;
        private System.Windows.Forms.Label lblGenericName;
        private Guna.UI2.WinForms.Guna2TextBox txtGenericName;
        private System.Windows.Forms.Label lblBatchNumber;
        private Guna.UI2.WinForms.Guna2TextBox txtBatchNumber;
        private System.Windows.Forms.Label lblStockQuantity;
        private Guna.UI2.WinForms.Guna2NumericUpDown numStockQuantity;
        private System.Windows.Forms.Label lblUnitCategory;
        private Guna.UI2.WinForms.Guna2ComboBox cmbUnitCategory;
        private System.Windows.Forms.Label lblSellingPrice;
        private Guna.UI2.WinForms.Guna2TextBox txtSellingPrice;
        private Guna.UI2.WinForms.Guna2CheckBox chkActiveStock;
        private Guna.UI2.WinForms.Guna2Button btnSaveInput;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}
