namespace manager_ioop
{
    partial class Form1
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
            this.btnManageInventory = new System.Windows.Forms.Button();
            this.btnViewSalesReport = new System.Windows.Forms.Button();
            this.btnManageMenuDetails = new System.Windows.Forms.Button();
            this.btnUpdateProfile = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnManageInventory
            // 
            this.btnManageInventory.Location = new System.Drawing.Point(115, 106);
            this.btnManageInventory.Name = "btnManageInventory";
            this.btnManageInventory.Size = new System.Drawing.Size(166, 23);
            this.btnManageInventory.TabIndex = 0;
            this.btnManageInventory.Text = "Manage Inventory";
            this.btnManageInventory.UseVisualStyleBackColor = true;
            this.btnManageInventory.Click += new System.EventHandler(this.btnManageInventory_Click);
            // 
            // btnViewSalesReport
            // 
            this.btnViewSalesReport.Location = new System.Drawing.Point(469, 106);
            this.btnViewSalesReport.Name = "btnViewSalesReport";
            this.btnViewSalesReport.Size = new System.Drawing.Size(183, 23);
            this.btnViewSalesReport.TabIndex = 1;
            this.btnViewSalesReport.Text = "View Sales Report";
            this.btnViewSalesReport.UseVisualStyleBackColor = true;
            this.btnViewSalesReport.Click += new System.EventHandler(this.btnViewSalesReport_Click);
            // 
            // btnManageMenuDetails
            // 
            this.btnManageMenuDetails.Location = new System.Drawing.Point(115, 225);
            this.btnManageMenuDetails.Name = "btnManageMenuDetails";
            this.btnManageMenuDetails.Size = new System.Drawing.Size(166, 23);
            this.btnManageMenuDetails.TabIndex = 2;
            this.btnManageMenuDetails.Text = "Manage Menu Details";
            this.btnManageMenuDetails.UseVisualStyleBackColor = true;
            this.btnManageMenuDetails.Click += new System.EventHandler(this.btnManageMenuDetails_Click);
            // 
            // btnUpdateProfile
            // 
            this.btnUpdateProfile.Location = new System.Drawing.Point(469, 225);
            this.btnUpdateProfile.Name = "btnUpdateProfile";
            this.btnUpdateProfile.Size = new System.Drawing.Size(183, 23);
            this.btnUpdateProfile.TabIndex = 3;
            this.btnUpdateProfile.Text = "Update Profile";
            this.btnUpdateProfile.UseVisualStyleBackColor = true;
            this.btnUpdateProfile.Click += new System.EventHandler(this.btnUpdateProfile_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnUpdateProfile);
            this.Controls.Add(this.btnManageMenuDetails);
            this.Controls.Add(this.btnViewSalesReport);
            this.Controls.Add(this.btnManageInventory);
            this.Name = "Form1";
            this.Text = "Manager";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnManageInventory;
        private System.Windows.Forms.Button btnViewSalesReport;
        private System.Windows.Forms.Button btnManageMenuDetails;
        private System.Windows.Forms.Button btnUpdateProfile;
    }
}

