namespace Flavor_Crave_System___Chef_Dashboard
{
    partial class ChefDashboard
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
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.btnRefreshOrders = new System.Windows.Forms.Button();
            this.dgvIncomingOrders = new System.Windows.Forms.DataGridView();
            this.grpOrderProcessing = new System.Windows.Forms.GroupBox();
            this.btnConfirmUpdate = new System.Windows.Forms.Button();
            this.cboUpdateStatus = new System.Windows.Forms.ComboBox();
            this.lblUpdateStatus = new System.Windows.Forms.Label();
            this.txtSelectedOrderID = new System.Windows.Forms.TextBox();
            this.lblSelectedOrderTitle = new System.Windows.Forms.Label();
            this.btnCheckInventory = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncomingOrders)).BeginInit();
            this.grpOrderProcessing.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(1147, 25);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 37);
            this.btnLogout.TabIndex = 0;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.Location = new System.Drawing.Point(909, 25);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(200, 37);
            this.btnUpdateProfile.TabIndex = 1;
            this.btnUpdateProfile.Text = "UpdateProfile";
            this.btnUpdateProfile.UseVisualStyleBackColor = true;
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // btnRefreshOrders
            // 
            this.btnRefreshOrders.Location = new System.Drawing.Point(36, 25);
            this.btnRefreshOrders.Name = "btnRefreshOrders";
            this.btnRefreshOrders.Size = new System.Drawing.Size(253, 66);
            this.btnRefreshOrders.TabIndex = 2;
            this.btnRefreshOrders.Text = "Refresh Orders";
            this.btnRefreshOrders.UseVisualStyleBackColor = true;
            this.btnRefreshOrders.Click += new System.EventHandler(this.btnRefreshOrders_Click);
            // 
            // dgvIncomingOrders
            // 
            this.dgvIncomingOrders.AllowUserToAddRows = false;
            this.dgvIncomingOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvIncomingOrders.Location = new System.Drawing.Point(36, 153);
            this.dgvIncomingOrders.Name = "dgvIncomingOrders";
            this.dgvIncomingOrders.ReadOnly = true;
            this.dgvIncomingOrders.RowHeadersWidth = 72;
            this.dgvIncomingOrders.RowTemplate.Height = 33;
            this.dgvIncomingOrders.Size = new System.Drawing.Size(774, 593);
            this.dgvIncomingOrders.TabIndex = 3;
            this.dgvIncomingOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvIncomingOrders_CellContentClick);
            // 
            // grpOrderProcessing
            // 
            this.grpOrderProcessing.Controls.Add(this.btnConfirmUpdate);
            this.grpOrderProcessing.Controls.Add(this.cboUpdateStatus);
            this.grpOrderProcessing.Controls.Add(this.lblUpdateStatus);
            this.grpOrderProcessing.Controls.Add(this.txtSelectedOrderID);
            this.grpOrderProcessing.Controls.Add(this.lblSelectedOrderTitle);
            this.grpOrderProcessing.Location = new System.Drawing.Point(866, 153);
            this.grpOrderProcessing.Name = "grpOrderProcessing";
            this.grpOrderProcessing.Size = new System.Drawing.Size(468, 545);
            this.grpOrderProcessing.TabIndex = 4;
            this.grpOrderProcessing.TabStop = false;
            this.grpOrderProcessing.Text = "Order Processing";
            // 
            // btnConfirmUpdate
            // 
            this.btnConfirmUpdate.Location = new System.Drawing.Point(134, 430);
            this.btnConfirmUpdate.Name = "btnConfirmUpdate";
            this.btnConfirmUpdate.Size = new System.Drawing.Size(196, 52);
            this.btnConfirmUpdate.TabIndex = 4;
            this.btnConfirmUpdate.Text = "CONFIRM UPDATE";
            this.btnConfirmUpdate.UseVisualStyleBackColor = true;
            this.btnConfirmUpdate.Click += new System.EventHandler(this.btnConfirmUpdate_Click);
            // 
            // cboUpdateStatus
            // 
            this.cboUpdateStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUpdateStatus.FormattingEnabled = true;
            this.cboUpdateStatus.Items.AddRange(new object[] {
            "In Progress",
            "Completed"});
            this.cboUpdateStatus.Location = new System.Drawing.Point(11, 325);
            this.cboUpdateStatus.Name = "cboUpdateStatus";
            this.cboUpdateStatus.Size = new System.Drawing.Size(451, 29);
            this.cboUpdateStatus.TabIndex = 3;
            // 
            // lblUpdateStatus
            // 
            this.lblUpdateStatus.AutoSize = true;
            this.lblUpdateStatus.Location = new System.Drawing.Point(7, 270);
            this.lblUpdateStatus.Name = "lblUpdateStatus";
            this.lblUpdateStatus.Size = new System.Drawing.Size(175, 21);
            this.lblUpdateStatus.TabIndex = 2;
            this.lblUpdateStatus.Text = "Update Status: ";
            // 
            // txtSelectedOrderID
            // 
            this.txtSelectedOrderID.Location = new System.Drawing.Point(11, 159);
            this.txtSelectedOrderID.Name = "txtSelectedOrderID";
            this.txtSelectedOrderID.ReadOnly = true;
            this.txtSelectedOrderID.Size = new System.Drawing.Size(451, 31);
            this.txtSelectedOrderID.TabIndex = 1;
            // 
            // lblSelectedOrderTitle
            // 
            this.lblSelectedOrderTitle.AutoSize = true;
            this.lblSelectedOrderTitle.Location = new System.Drawing.Point(7, 101);
            this.lblSelectedOrderTitle.Name = "lblSelectedOrderTitle";
            this.lblSelectedOrderTitle.Size = new System.Drawing.Size(197, 21);
            this.lblSelectedOrderTitle.TabIndex = 0;
            this.lblSelectedOrderTitle.Text = "Selected OrderID:";
            // 
            // btnCheckInventory
            // 
            this.btnCheckInventory.Location = new System.Drawing.Point(1147, 730);
            this.btnCheckInventory.Name = "btnCheckInventory";
            this.btnCheckInventory.Size = new System.Drawing.Size(200, 37);
            this.btnCheckInventory.TabIndex = 5;
            this.btnCheckInventory.Text = "Check Inventory";
            this.btnCheckInventory.UseVisualStyleBackColor = true;
            this.btnCheckInventory.Click += new System.EventHandler(this.btnCheckInventory_Click);
            // 
            // ChefDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1359, 798);
            this.Controls.Add(this.btnCheckInventory);
            this.Controls.Add(this.grpOrderProcessing);
            this.Controls.Add(this.dgvIncomingOrders);
            this.Controls.Add(this.btnRefreshOrders);
            this.Controls.Add(this.btnUpdateProfile);
            this.Controls.Add(this.btnLogout);
            this.Name = "ChefDashboard";
            this.Text = "Chef Dashboard";
            this.Load += new System.EventHandler(this.ChefDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvIncomingOrders)).EndInit();
            this.grpOrderProcessing.ResumeLayout(false);
            this.grpOrderProcessing.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnUpdateProfile;
        private System.Windows.Forms.Button btnRefreshOrders;
        private System.Windows.Forms.DataGridView dgvIncomingOrders;
        private System.Windows.Forms.GroupBox grpOrderProcessing;
        private System.Windows.Forms.Label lblUpdateStatus;
        private System.Windows.Forms.TextBox txtSelectedOrderID;
        private System.Windows.Forms.Label lblSelectedOrderTitle;
        private System.Windows.Forms.Button btnConfirmUpdate;
        private System.Windows.Forms.ComboBox cboUpdateStatus;
        private System.Windows.Forms.Button btnCheckInventory;
    }
}

