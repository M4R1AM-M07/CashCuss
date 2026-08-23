namespace Customer_Resturant_System
{
    partial class PanelCustomerOrder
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.CustomerDashboard = new System.Windows.Forms.Label();
            this.PanelCustomerInfo = new System.Windows.Forms.Panel();
            this.txtWalletBalance = new System.Windows.Forms.TextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.CustomerLogout_btn = new System.Windows.Forms.Button();
            this.CustomerAccountUpdate_btn = new System.Windows.Forms.Button();
            this.lblWalletBalance = new System.Windows.Forms.Label();
            this.lblCustomerName_cus = new System.Windows.Forms.Label();
            this.lblCustomerID_cus = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnCancelOrder = new System.Windows.Forms.Button();
            this.btnViewStatus_Customer = new System.Windows.Forms.Button();
            this.Customer_VGD_OrderStatus = new System.Windows.Forms.DataGridView();
            this.panel7 = new System.Windows.Forms.Panel();
            this.TxtTopUpAmountValue_Customer = new System.Windows.Forms.TextBox();
            this.lblCustomerBalance = new System.Windows.Forms.Label();
            this.btnTopUp_Customer = new System.Windows.Forms.Button();
            this.txtTopUpAmount_Customer = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.CustomerOrderNWalletTitle = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.CustomerTitle = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.CustomerMenuTitle = new System.Windows.Forms.Label();
            this.lblCustomerMenuOrderID = new System.Windows.Forms.Label();
            this.lblCustomerOrderQuantity = new System.Windows.Forms.Label();
            this.btnCustomerMakeOrder = new System.Windows.Forms.Button();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.Customer_DGV_Menu = new System.Windows.Forms.DataGridView();
            this.txtCustomerOrderQuantityValue = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.PanelCustomerInfo.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Customer_VGD_OrderStatus)).BeginInit();
            this.panel7.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Customer_DGV_Menu)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CustomerDashboard);
            this.panel1.Location = new System.Drawing.Point(-52, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2244, 250);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // CustomerDashboard
            // 
            this.CustomerDashboard.AutoSize = true;
            this.CustomerDashboard.Location = new System.Drawing.Point(886, 63);
            this.CustomerDashboard.Name = "CustomerDashboard";
            this.CustomerDashboard.Size = new System.Drawing.Size(251, 25);
            this.CustomerDashboard.TabIndex = 0;
            this.CustomerDashboard.Text = "~ Customer Dashboard ~";
            this.CustomerDashboard.Click += new System.EventHandler(this.CustomerDashboard_Click);
            // 
            // PanelCustomerInfo
            // 
            this.PanelCustomerInfo.Controls.Add(this.txtWalletBalance);
            this.PanelCustomerInfo.Controls.Add(this.txtCustomerName);
            this.PanelCustomerInfo.Controls.Add(this.txtCustomerID);
            this.PanelCustomerInfo.Controls.Add(this.CustomerLogout_btn);
            this.PanelCustomerInfo.Controls.Add(this.CustomerAccountUpdate_btn);
            this.PanelCustomerInfo.Controls.Add(this.lblWalletBalance);
            this.PanelCustomerInfo.Controls.Add(this.lblCustomerName_cus);
            this.PanelCustomerInfo.Controls.Add(this.lblCustomerID_cus);
            this.PanelCustomerInfo.Location = new System.Drawing.Point(0, 251);
            this.PanelCustomerInfo.Name = "PanelCustomerInfo";
            this.PanelCustomerInfo.Size = new System.Drawing.Size(557, 956);
            this.PanelCustomerInfo.TabIndex = 1;
            // 
            // txtWalletBalance
            // 
            this.txtWalletBalance.Location = new System.Drawing.Point(231, 200);
            this.txtWalletBalance.Name = "txtWalletBalance";
            this.txtWalletBalance.Size = new System.Drawing.Size(289, 31);
            this.txtWalletBalance.TabIndex = 6;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(231, 153);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(289, 31);
            this.txtCustomerName.TabIndex = 6;
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Location = new System.Drawing.Point(231, 100);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(289, 31);
            this.txtCustomerID.TabIndex = 5;
            // 
            // CustomerLogout_btn
            // 
            this.CustomerLogout_btn.Location = new System.Drawing.Point(34, 497);
            this.CustomerLogout_btn.Name = "CustomerLogout_btn";
            this.CustomerLogout_btn.Size = new System.Drawing.Size(162, 79);
            this.CustomerLogout_btn.TabIndex = 4;
            this.CustomerLogout_btn.Text = "Logout";
            this.CustomerLogout_btn.UseVisualStyleBackColor = true;
            this.CustomerLogout_btn.Click += new System.EventHandler(this.CustomerLogout_btn_Click);
            // 
            // CustomerAccountUpdate_btn
            // 
            this.CustomerAccountUpdate_btn.Location = new System.Drawing.Point(37, 379);
            this.CustomerAccountUpdate_btn.Name = "CustomerAccountUpdate_btn";
            this.CustomerAccountUpdate_btn.Size = new System.Drawing.Size(159, 79);
            this.CustomerAccountUpdate_btn.TabIndex = 3;
            this.CustomerAccountUpdate_btn.Text = "Update";
            this.CustomerAccountUpdate_btn.UseVisualStyleBackColor = true;
            this.CustomerAccountUpdate_btn.Click += new System.EventHandler(this.CustomerAccountUpdate_btn_Click);
            // 
            // lblWalletBalance
            // 
            this.lblWalletBalance.AutoSize = true;
            this.lblWalletBalance.Location = new System.Drawing.Point(32, 203);
            this.lblWalletBalance.Name = "lblWalletBalance";
            this.lblWalletBalance.Size = new System.Drawing.Size(168, 25);
            this.lblWalletBalance.TabIndex = 2;
            this.lblWalletBalance.Text = "Wallet Balance :";
            this.lblWalletBalance.Click += new System.EventHandler(this.label6_Click);
            // 
            // lblCustomerName_cus
            // 
            this.lblCustomerName_cus.AutoSize = true;
            this.lblCustomerName_cus.Location = new System.Drawing.Point(29, 153);
            this.lblCustomerName_cus.Name = "lblCustomerName_cus";
            this.lblCustomerName_cus.Size = new System.Drawing.Size(178, 25);
            this.lblCustomerName_cus.TabIndex = 1;
            this.lblCustomerName_cus.Text = "Customer Name :";
            // 
            // lblCustomerID_cus
            // 
            this.lblCustomerID_cus.AutoSize = true;
            this.lblCustomerID_cus.Location = new System.Drawing.Point(32, 100);
            this.lblCustomerID_cus.Name = "lblCustomerID_cus";
            this.lblCustomerID_cus.Size = new System.Drawing.Size(142, 25);
            this.lblCustomerID_cus.TabIndex = 0;
            this.lblCustomerID_cus.Text = "Customer ID :";
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnCancelOrder);
            this.panel3.Controls.Add(this.btnViewStatus_Customer);
            this.panel3.Controls.Add(this.Customer_VGD_OrderStatus);
            this.panel3.Controls.Add(this.panel7);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Location = new System.Drawing.Point(1245, 251);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(738, 1253);
            this.panel3.TabIndex = 2;
            // 
            // btnCancelOrder
            // 
            this.btnCancelOrder.Location = new System.Drawing.Point(31, 544);
            this.btnCancelOrder.Name = "btnCancelOrder";
            this.btnCancelOrder.Size = new System.Drawing.Size(145, 76);
            this.btnCancelOrder.TabIndex = 5;
            this.btnCancelOrder.Text = "Cancel Order ";
            this.btnCancelOrder.UseVisualStyleBackColor = true;
            this.btnCancelOrder.Click += new System.EventHandler(this.btnCancelOrder_Click);
            // 
            // btnViewStatus_Customer
            // 
            this.btnViewStatus_Customer.Location = new System.Drawing.Point(31, 448);
            this.btnViewStatus_Customer.Name = "btnViewStatus_Customer";
            this.btnViewStatus_Customer.Size = new System.Drawing.Size(145, 76);
            this.btnViewStatus_Customer.TabIndex = 4;
            this.btnViewStatus_Customer.Text = "View Order Status";
            this.btnViewStatus_Customer.UseVisualStyleBackColor = true;
            this.btnViewStatus_Customer.Click += new System.EventHandler(this.btnViewStatus_Customer_Click);
            // 
            // Customer_VGD_OrderStatus
            // 
            this.Customer_VGD_OrderStatus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Customer_VGD_OrderStatus.Location = new System.Drawing.Point(32, 96);
            this.Customer_VGD_OrderStatus.Name = "Customer_VGD_OrderStatus";
            this.Customer_VGD_OrderStatus.RowHeadersWidth = 82;
            this.Customer_VGD_OrderStatus.RowTemplate.Height = 33;
            this.Customer_VGD_OrderStatus.Size = new System.Drawing.Size(657, 327);
            this.Customer_VGD_OrderStatus.TabIndex = 3;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.TxtTopUpAmountValue_Customer);
            this.panel7.Controls.Add(this.lblCustomerBalance);
            this.panel7.Controls.Add(this.btnTopUp_Customer);
            this.panel7.Controls.Add(this.txtTopUpAmount_Customer);
            this.panel7.Location = new System.Drawing.Point(4, 651);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(717, 304);
            this.panel7.TabIndex = 2;
            this.panel7.Tag = "...";
            // 
            // TxtTopUpAmountValue_Customer
            // 
            this.TxtTopUpAmountValue_Customer.Location = new System.Drawing.Point(202, 26);
            this.TxtTopUpAmountValue_Customer.Name = "TxtTopUpAmountValue_Customer";
            this.TxtTopUpAmountValue_Customer.Size = new System.Drawing.Size(100, 31);
            this.TxtTopUpAmountValue_Customer.TabIndex = 3;
            this.TxtTopUpAmountValue_Customer.TextChanged += new System.EventHandler(this.TextBox1_TextChanged);
            // 
            // lblCustomerBalance
            // 
            this.lblCustomerBalance.AutoSize = true;
            this.lblCustomerBalance.Location = new System.Drawing.Point(217, 29);
            this.lblCustomerBalance.Name = "lblCustomerBalance";
            this.lblCustomerBalance.Size = new System.Drawing.Size(0, 25);
            this.lblCustomerBalance.TabIndex = 2;
            // 
            // btnTopUp_Customer
            // 
            this.btnTopUp_Customer.Location = new System.Drawing.Point(18, 117);
            this.btnTopUp_Customer.Name = "btnTopUp_Customer";
            this.btnTopUp_Customer.Size = new System.Drawing.Size(208, 114);
            this.btnTopUp_Customer.TabIndex = 1;
            this.btnTopUp_Customer.Text = "Top Up";
            this.btnTopUp_Customer.UseVisualStyleBackColor = true;
            this.btnTopUp_Customer.Click += new System.EventHandler(this.btnTopUp_Customer_Click);
            // 
            // txtTopUpAmount_Customer
            // 
            this.txtTopUpAmount_Customer.AutoSize = true;
            this.txtTopUpAmount_Customer.Location = new System.Drawing.Point(23, 29);
            this.txtTopUpAmount_Customer.Name = "txtTopUpAmount_Customer";
            this.txtTopUpAmount_Customer.Size = new System.Drawing.Size(173, 25);
            this.txtTopUpAmount_Customer.TabIndex = 0;
            this.txtTopUpAmount_Customer.Text = "Top Up Amount :";
            this.txtTopUpAmount_Customer.Click += new System.EventHandler(this.txtTopUpAmount_Customer_Click);
            // 
            // panel6
            // 
            this.panel6.Controls.Add(this.CustomerOrderNWalletTitle);
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(738, 60);
            this.panel6.TabIndex = 0;
            // 
            // CustomerOrderNWalletTitle
            // 
            this.CustomerOrderNWalletTitle.AutoSize = true;
            this.CustomerOrderNWalletTitle.Location = new System.Drawing.Point(44, 19);
            this.CustomerOrderNWalletTitle.Name = "CustomerOrderNWalletTitle";
            this.CustomerOrderNWalletTitle.Size = new System.Drawing.Size(138, 25);
            this.CustomerOrderNWalletTitle.TabIndex = 0;
            this.CustomerOrderNWalletTitle.Text = "Order & Wallet";
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.CustomerTitle);
            this.panel4.Location = new System.Drawing.Point(0, 249);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(557, 63);
            this.panel4.TabIndex = 3;
            // 
            // CustomerTitle
            // 
            this.CustomerTitle.AutoSize = true;
            this.CustomerTitle.Location = new System.Drawing.Point(29, 21);
            this.CustomerTitle.Name = "CustomerTitle";
            this.CustomerTitle.Size = new System.Drawing.Size(145, 25);
            this.CustomerTitle.TabIndex = 0;
            this.CustomerTitle.Text = "Customer Info";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.CustomerMenuTitle);
            this.panel5.Location = new System.Drawing.Point(557, 251);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(688, 61);
            this.panel5.TabIndex = 4;
            // 
            // CustomerMenuTitle
            // 
            this.CustomerMenuTitle.AutoSize = true;
            this.CustomerMenuTitle.Location = new System.Drawing.Point(26, 19);
            this.CustomerMenuTitle.Name = "CustomerMenuTitle";
            this.CustomerMenuTitle.Size = new System.Drawing.Size(207, 25);
            this.CustomerMenuTitle.TabIndex = 0;
            this.CustomerMenuTitle.Text = "MENU - Place Order";
            // 
            // lblCustomerMenuOrderID
            // 
            this.lblCustomerMenuOrderID.AutoSize = true;
            this.lblCustomerMenuOrderID.Location = new System.Drawing.Point(620, 614);
            this.lblCustomerMenuOrderID.Name = "lblCustomerMenuOrderID";
            this.lblCustomerMenuOrderID.Size = new System.Drawing.Size(86, 25);
            this.lblCustomerMenuOrderID.TabIndex = 6;
            this.lblCustomerMenuOrderID.Text = "MenuID";
            // 
            // lblCustomerOrderQuantity
            // 
            this.lblCustomerOrderQuantity.AutoSize = true;
            this.lblCustomerOrderQuantity.Location = new System.Drawing.Point(834, 614);
            this.lblCustomerOrderQuantity.Name = "lblCustomerOrderQuantity";
            this.lblCustomerOrderQuantity.Size = new System.Drawing.Size(45, 25);
            this.lblCustomerOrderQuantity.TabIndex = 7;
            this.lblCustomerOrderQuantity.Text = "Qty";
            this.lblCustomerOrderQuantity.Click += new System.EventHandler(this.lblCustomerName_Click);
            // 
            // btnCustomerMakeOrder
            // 
            this.btnCustomerMakeOrder.Location = new System.Drawing.Point(589, 732);
            this.btnCustomerMakeOrder.Name = "btnCustomerMakeOrder";
            this.btnCustomerMakeOrder.Size = new System.Drawing.Size(296, 139);
            this.btnCustomerMakeOrder.TabIndex = 10;
            this.btnCustomerMakeOrder.Text = "Place Order";
            this.btnCustomerMakeOrder.UseVisualStyleBackColor = true;
            this.btnCustomerMakeOrder.Click += new System.EventHandler(this.btnCustomerMakeOrder_Click);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(812, 663);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(183, 31);
            this.textBox4.TabIndex = 11;
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // Customer_DGV_Menu
            // 
            this.Customer_DGV_Menu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Customer_DGV_Menu.Location = new System.Drawing.Point(589, 362);
            this.Customer_DGV_Menu.Name = "Customer_DGV_Menu";
            this.Customer_DGV_Menu.RowHeadersWidth = 82;
            this.Customer_DGV_Menu.RowTemplate.Height = 33;
            this.Customer_DGV_Menu.Size = new System.Drawing.Size(605, 226);
            this.Customer_DGV_Menu.TabIndex = 13;
            this.Customer_DGV_Menu.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Customer_DGV_Menu_CellContentClick);
            // 
            // txtCustomerOrderQuantityValue
            // 
            this.txtCustomerOrderQuantityValue.Location = new System.Drawing.Point(589, 663);
            this.txtCustomerOrderQuantityValue.Name = "txtCustomerOrderQuantityValue";
            this.txtCustomerOrderQuantityValue.Size = new System.Drawing.Size(183, 31);
            this.txtCustomerOrderQuantityValue.TabIndex = 14;
            this.txtCustomerOrderQuantityValue.TextChanged += new System.EventHandler(this.txtCustomerOrderQuantityValue_TextChanged);
            // 
            // PanelCustomerOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1966, 1155);
            this.Controls.Add(this.txtCustomerOrderQuantityValue);
            this.Controls.Add(this.Customer_DGV_Menu);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.btnCustomerMakeOrder);
            this.Controls.Add(this.lblCustomerOrderQuantity);
            this.Controls.Add(this.lblCustomerMenuOrderID);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.PanelCustomerInfo);
            this.Controls.Add(this.panel1);
            this.Name = "PanelCustomerOrder";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PanelCustomerInfo.ResumeLayout(false);
            this.PanelCustomerInfo.PerformLayout();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.Customer_VGD_OrderStatus)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.Customer_DGV_Menu)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel PanelCustomerInfo;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label CustomerOrderNWalletTitle;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label CustomerTitle;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label CustomerMenuTitle;
        private System.Windows.Forms.Label lblWalletBalance;
        private System.Windows.Forms.Label lblCustomerName_cus;
        private System.Windows.Forms.Label lblCustomerID_cus;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label CustomerDashboard;
        private System.Windows.Forms.TextBox txtWalletBalance;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.Button CustomerLogout_btn;
        private System.Windows.Forms.Button CustomerAccountUpdate_btn;
        private System.Windows.Forms.Button btnTopUp_Customer;
        private System.Windows.Forms.Label txtTopUpAmount_Customer;
        private System.Windows.Forms.Label lblCustomerMenuOrderID;
        private System.Windows.Forms.Label lblCustomerOrderQuantity;
        private System.Windows.Forms.Button btnCustomerMakeOrder;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.DataGridView Customer_DGV_Menu;
        private System.Windows.Forms.TextBox txtCustomerOrderQuantityValue;
        private System.Windows.Forms.Button btnCancelOrder;
        private System.Windows.Forms.Button btnViewStatus_Customer;
        private System.Windows.Forms.DataGridView Customer_VGD_OrderStatus;
        private System.Windows.Forms.Label lblCustomerBalance;
        private System.Windows.Forms.TextBox TxtTopUpAmountValue_Customer;
    }
}

