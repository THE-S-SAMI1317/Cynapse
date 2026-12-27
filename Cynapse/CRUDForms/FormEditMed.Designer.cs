namespace Cynapse.CRUDForms
{
    partial class FormEditMed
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
            this.lblSellingPrice = new System.Windows.Forms.Label();
            this.txtSellingPrice = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblStockQuantity = new System.Windows.Forms.Label();
            this.numStockQuantity = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.lblUnitName = new System.Windows.Forms.Label();
            this.cmbUnitName = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblManufacturer = new System.Windows.Forms.Label();
            this.cmbManufacturer = new Guna.UI2.WinForms.Guna2ComboBox();
            this.btnSaveMedicine = new Guna.UI2.WinForms.Guna2Button();
            this.btnCancel = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(33, 27);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(293, 41);
            this.lblTitle.TabIndex = 14;
            this.lblTitle.Text = "Edit Medicine Form";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubtitle.Location = new System.Drawing.Point(33, 77);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(393, 25);
            this.lblSubtitle.TabIndex = 15;
            this.lblSubtitle.Text = "Edit medicine details below to update inventory.";
            // 
            // lblMedicineName
            // 
            this.lblMedicineName.AutoSize = true;
            this.lblMedicineName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblMedicineName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblMedicineName.Location = new System.Drawing.Point(33, 126);
            this.lblMedicineName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMedicineName.Name = "lblMedicineName";
            this.lblMedicineName.Size = new System.Drawing.Size(143, 25);
            this.lblMedicineName.TabIndex = 16;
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
            this.txtMedicineName.Location = new System.Drawing.Point(33, 156);
            this.txtMedicineName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMedicineName.MaxLength = 50;
            this.txtMedicineName.Name = "txtMedicineName";
            this.txtMedicineName.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtMedicineName.PlaceholderText = "Enter medicine name...";
            this.txtMedicineName.SelectedText = "";
            this.txtMedicineName.Size = new System.Drawing.Size(565, 44);
            this.txtMedicineName.TabIndex = 17;
            // 
            // lblSellingPrice
            // 
            this.lblSellingPrice.AutoSize = true;
            this.lblSellingPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblSellingPrice.Location = new System.Drawing.Point(33, 218);
            this.lblSellingPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSellingPrice.Name = "lblSellingPrice";
            this.lblSellingPrice.Size = new System.Drawing.Size(153, 25);
            this.lblSellingPrice.TabIndex = 18;
            this.lblSellingPrice.Text = "Selling Price (৳)";
            // 
            // txtSellingPrice
            // 
            this.txtSellingPrice.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.txtSellingPrice.BorderRadius = 8;
            this.txtSellingPrice.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSellingPrice.DefaultText = "";
            this.txtSellingPrice.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtSellingPrice.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtSellingPrice.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSellingPrice.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtSellingPrice.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.txtSellingPrice.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtSellingPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtSellingPrice.Location = new System.Drawing.Point(33, 248);
            this.txtSellingPrice.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSellingPrice.Name = "txtSellingPrice";
            this.txtSellingPrice.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.txtSellingPrice.PlaceholderText = "e.g. 120.00";
            this.txtSellingPrice.SelectedText = "";
            this.txtSellingPrice.Size = new System.Drawing.Size(273, 44);
            this.txtSellingPrice.TabIndex = 19;
            // 
            // lblStockQuantity
            // 
            this.lblStockQuantity.AutoSize = true;
            this.lblStockQuantity.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblStockQuantity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblStockQuantity.Location = new System.Drawing.Point(324, 218);
            this.lblStockQuantity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStockQuantity.Name = "lblStockQuantity";
            this.lblStockQuantity.Size = new System.Drawing.Size(134, 25);
            this.lblStockQuantity.TabIndex = 20;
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
            this.numStockQuantity.Location = new System.Drawing.Point(324, 248);
            this.numStockQuantity.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.numStockQuantity.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numStockQuantity.Name = "numStockQuantity";
            this.numStockQuantity.Size = new System.Drawing.Size(273, 44);
            this.numStockQuantity.TabIndex = 21;
            // 
            // lblUnitName
            // 
            this.lblUnitName.AutoSize = true;
            this.lblUnitName.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblUnitName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblUnitName.Location = new System.Drawing.Point(33, 310);
            this.lblUnitName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUnitName.Name = "lblUnitName";
            this.lblUnitName.Size = new System.Drawing.Size(102, 25);
            this.lblUnitName.TabIndex = 22;
            this.lblUnitName.Text = "Unit Name";
            // 
            // cmbUnitName
            // 
            this.cmbUnitName.BackColor = System.Drawing.Color.Transparent;
            this.cmbUnitName.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.cmbUnitName.BorderRadius = 8;
            this.cmbUnitName.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbUnitName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnitName.FocusedColor = System.Drawing.Color.Empty;
            this.cmbUnitName.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbUnitName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbUnitName.ItemHeight = 30;
            this.cmbUnitName.Location = new System.Drawing.Point(33, 340);
            this.cmbUnitName.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbUnitName.Name = "cmbUnitName";
            this.cmbUnitName.Size = new System.Drawing.Size(272, 36);
            this.cmbUnitName.TabIndex = 23;
            // 
            // lblManufacturer
            // 
            this.lblManufacturer.AutoSize = true;
            this.lblManufacturer.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblManufacturer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblManufacturer.Location = new System.Drawing.Point(324, 310);
            this.lblManufacturer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblManufacturer.Name = "lblManufacturer";
            this.lblManufacturer.Size = new System.Drawing.Size(125, 25);
            this.lblManufacturer.TabIndex = 24;
            this.lblManufacturer.Text = "Manufacturer";
            // 
            // cmbManufacturer
            // 
            this.cmbManufacturer.BackColor = System.Drawing.Color.Transparent;
            this.cmbManufacturer.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(224)))), ((int)(((byte)(231)))));
            this.cmbManufacturer.BorderRadius = 8;
            this.cmbManufacturer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbManufacturer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbManufacturer.FocusedColor = System.Drawing.Color.Empty;
            this.cmbManufacturer.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbManufacturer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.cmbManufacturer.ItemHeight = 30;
            this.cmbManufacturer.Location = new System.Drawing.Point(324, 340);
            this.cmbManufacturer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.cmbManufacturer.Name = "cmbManufacturer";
            this.cmbManufacturer.Size = new System.Drawing.Size(272, 36);
            this.cmbManufacturer.TabIndex = 25;
            // 
            // btnSaveMedicine
            // 
            this.btnSaveMedicine.BorderRadius = 8;
            this.btnSaveMedicine.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveMedicine.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveMedicine.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSaveMedicine.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSaveMedicine.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSaveMedicine.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(122)))), ((int)(((byte)(111)))));
            this.btnSaveMedicine.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSaveMedicine.ForeColor = System.Drawing.Color.White;
            this.btnSaveMedicine.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.btnSaveMedicine.Location = new System.Drawing.Point(303, 430);
            this.btnSaveMedicine.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnSaveMedicine.Name = "btnSaveMedicine";
            this.btnSaveMedicine.Size = new System.Drawing.Size(152, 48);
            this.btnSaveMedicine.TabIndex = 26;
            this.btnSaveMedicine.Text = "Update";
            this.btnSaveMedicine.Click += new System.EventHandler(this.btnSaveMedicine_Click);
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
            this.btnCancel.Location = new System.Drawing.Point(469, 430);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(128, 48);
            this.btnCancel.TabIndex = 27;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormEditMed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(243)))));
            this.ClientSize = new System.Drawing.Size(630, 505);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblMedicineName);
            this.Controls.Add(this.txtMedicineName);
            this.Controls.Add(this.lblSellingPrice);
            this.Controls.Add(this.txtSellingPrice);
            this.Controls.Add(this.lblStockQuantity);
            this.Controls.Add(this.numStockQuantity);
            this.Controls.Add(this.lblUnitName);
            this.Controls.Add(this.cmbUnitName);
            this.Controls.Add(this.lblManufacturer);
            this.Controls.Add(this.cmbManufacturer);
            this.Controls.Add(this.btnSaveMedicine);
            this.Controls.Add(this.btnCancel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEditMed";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormEditMed";
            ((System.ComponentModel.ISupportInitialize)(this.numStockQuantity)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblMedicineName;
        private Guna.UI2.WinForms.Guna2TextBox txtMedicineName;
        private System.Windows.Forms.Label lblSellingPrice;
        private Guna.UI2.WinForms.Guna2TextBox txtSellingPrice;
        private System.Windows.Forms.Label lblStockQuantity;
        private Guna.UI2.WinForms.Guna2NumericUpDown numStockQuantity;
        private System.Windows.Forms.Label lblUnitName;
        private Guna.UI2.WinForms.Guna2ComboBox cmbUnitName;
        private System.Windows.Forms.Label lblManufacturer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbManufacturer;
        private Guna.UI2.WinForms.Guna2Button btnSaveMedicine;
        private Guna.UI2.WinForms.Guna2Button btnCancel;
    }
}