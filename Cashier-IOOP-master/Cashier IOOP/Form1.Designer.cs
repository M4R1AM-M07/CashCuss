namespace Cashier_IOOP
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
            this.lblCustomerID = new System.Windows.Forms.Label();
            this.lblOrderID = new System.Windows.Forms.Label();
            this.lblCustomerName = new System.Windows.Forms.Label();
            this.lblWalletBalance = new System.Windows.Forms.Label();
            this.lblOrderTotal = new System.Windows.Forms.Label();
            this.lblOrderStatus = new System.Windows.Forms.Label();
            this.txtCustomerID = new System.Windows.Forms.TextBox();
            this.txtOrderID = new System.Windows.Forms.TextBox();
            this.lblCustomerNameVale = new System.Windows.Forms.Label();
            this.lblWalletBalanceValue = new System.Windows.Forms.Label();
            this.lblOrderTotalValue = new System.Windows.Forms.Label();
            this.lblOrderStatusValue = new System.Windows.Forms.Label();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.CashierSystemTitle = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblCashierPanelWalletStation = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblCashierWSMonth = new System.Windows.Forms.Label();
            this.lblCashierWSYear = new System.Windows.Forms.Label();
            this.txtReportCustomerID = new System.Windows.Forms.TextBox();
            this.txtMonth_Cashier = new System.Windows.Forms.TextBox();
            this.txtYear_Cashier = new System.Windows.Forms.TextBox();
            this.btnSearchReport = new System.Windows.Forms.Button();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.lblReportWS_Cashier = new System.Windows.Forms.Label();
            this.btnLogOut_Cashier = new System.Windows.Forms.Button();
            this.btnUpdateProfile_Cashier = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCustomerID
            // 
            this.lblCustomerID.AutoSize = true;
            this.lblCustomerID.Location = new System.Drawing.Point(121, 282);
            this.lblCustomerID.Name = "lblCustomerID";
            this.lblCustomerID.Size = new System.Drawing.Size(136, 25);
            this.lblCustomerID.TabIndex = 0;
            this.lblCustomerID.Text = "Customer ID:";
            // 
            // lblOrderID
            // 
            this.lblOrderID.AutoSize = true;
            this.lblOrderID.Location = new System.Drawing.Point(121, 359);
            this.lblOrderID.Name = "lblOrderID";
            this.lblOrderID.Size = new System.Drawing.Size(98, 25);
            this.lblOrderID.TabIndex = 1;
            this.lblOrderID.Text = "Order ID:";
            // 
            // lblCustomerName
            // 
            this.lblCustomerName.AutoSize = true;
            this.lblCustomerName.Location = new System.Drawing.Point(121, 548);
            this.lblCustomerName.Name = "lblCustomerName";
            this.lblCustomerName.Size = new System.Drawing.Size(172, 25);
            this.lblCustomerName.TabIndex = 2;
            this.lblCustomerName.Text = "Customer Name:";
            // 
            // lblWalletBalance
            // 
            this.lblWalletBalance.AutoSize = true;
            this.lblWalletBalance.Location = new System.Drawing.Point(121, 592);
            this.lblWalletBalance.Name = "lblWalletBalance";
            this.lblWalletBalance.Size = new System.Drawing.Size(162, 25);
            this.lblWalletBalance.TabIndex = 3;
            this.lblWalletBalance.Text = "Wallet Balance:";
            // 
            // lblOrderTotal
            // 
            this.lblOrderTotal.AutoSize = true;
            this.lblOrderTotal.Location = new System.Drawing.Point(123, 635);
            this.lblOrderTotal.Name = "lblOrderTotal";
            this.lblOrderTotal.Size = new System.Drawing.Size(126, 25);
            this.lblOrderTotal.TabIndex = 4;
            this.lblOrderTotal.Text = "Order Total:";
            // 
            // lblOrderStatus
            // 
            this.lblOrderStatus.AutoSize = true;
            this.lblOrderStatus.Location = new System.Drawing.Point(123, 685);
            this.lblOrderStatus.Name = "lblOrderStatus";
            this.lblOrderStatus.Size = new System.Drawing.Size(139, 25);
            this.lblOrderStatus.TabIndex = 5;
            this.lblOrderStatus.Text = "Order Status:";
            this.lblOrderStatus.Click += new System.EventHandler(this.lblOrderStatus_Click);
            // 
            // txtCustomerID
            // 
            this.txtCustomerID.Location = new System.Drawing.Point(305, 282);
            this.txtCustomerID.Name = "txtCustomerID";
            this.txtCustomerID.Size = new System.Drawing.Size(211, 31);
            this.txtCustomerID.TabIndex = 6;
            // 
            // txtOrderID
            // 
            this.txtOrderID.Location = new System.Drawing.Point(303, 359);
            this.txtOrderID.Name = "txtOrderID";
            this.txtOrderID.Size = new System.Drawing.Size(211, 31);
            this.txtOrderID.TabIndex = 7;
            // 
            // lblCustomerNameVale
            // 
            this.lblCustomerNameVale.AutoSize = true;
            this.lblCustomerNameVale.Location = new System.Drawing.Point(300, 548);
            this.lblCustomerNameVale.Name = "lblCustomerNameVale";
            this.lblCustomerNameVale.Size = new System.Drawing.Size(70, 25);
            this.lblCustomerNameVale.TabIndex = 8;
            this.lblCustomerNameVale.Text = "label1";
            // 
            // lblWalletBalanceValue
            // 
            this.lblWalletBalanceValue.AutoSize = true;
            this.lblWalletBalanceValue.Location = new System.Drawing.Point(298, 592);
            this.lblWalletBalanceValue.Name = "lblWalletBalanceValue";
            this.lblWalletBalanceValue.Size = new System.Drawing.Size(70, 25);
            this.lblWalletBalanceValue.TabIndex = 9;
            this.lblWalletBalanceValue.Text = "label2";
            // 
            // lblOrderTotalValue
            // 
            this.lblOrderTotalValue.AutoSize = true;
            this.lblOrderTotalValue.Location = new System.Drawing.Point(298, 635);
            this.lblOrderTotalValue.Name = "lblOrderTotalValue";
            this.lblOrderTotalValue.Size = new System.Drawing.Size(70, 25);
            this.lblOrderTotalValue.TabIndex = 10;
            this.lblOrderTotalValue.Text = "label3";
            // 
            // lblOrderStatusValue
            // 
            this.lblOrderStatusValue.AutoSize = true;
            this.lblOrderStatusValue.Location = new System.Drawing.Point(298, 685);
            this.lblOrderStatusValue.Name = "lblOrderStatusValue";
            this.lblOrderStatusValue.Size = new System.Drawing.Size(70, 25);
            this.lblOrderStatusValue.TabIndex = 11;
            this.lblOrderStatusValue.Text = "label4";
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.Location = new System.Drawing.Point(453, 839);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(267, 105);
            this.btnProcessPayment.TabIndex = 12;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = true;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.Location = new System.Drawing.Point(454, 979);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(266, 103);
            this.btnPrintReceipt.TabIndex = 13;
            this.btnPrintReceipt.Text = "Print Receipt";
            this.btnPrintReceipt.UseVisualStyleBackColor = true;
            // 
            // CashierSystemTitle
            // 
            this.CashierSystemTitle.AutoSize = true;
            this.CashierSystemTitle.Location = new System.Drawing.Point(1002, 74);
            this.CashierSystemTitle.Name = "CashierSystemTitle";
            this.CashierSystemTitle.Size = new System.Drawing.Size(265, 25);
            this.CashierSystemTitle.TabIndex = 14;
            this.CashierSystemTitle.Text = "Resturant - Cashier Panel ";
            this.CashierSystemTitle.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.CashierSystemTitle.Click += new System.EventHandler(this.CashierSystemTitle_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnUpdateProfile_Cashier);
            this.panel1.Controls.Add(this.btnLogOut_Cashier);
            this.panel1.Controls.Add(this.CashierSystemTitle);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(2448, 203);
            this.panel1.TabIndex = 15;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblReportWS_Cashier);
            this.panel2.Controls.Add(this.dgvTransactions);
            this.panel2.Controls.Add(this.btnSearchReport);
            this.panel2.Controls.Add(this.txtYear_Cashier);
            this.panel2.Controls.Add(this.txtMonth_Cashier);
            this.panel2.Controls.Add(this.txtReportCustomerID);
            this.panel2.Controls.Add(this.lblCashierWSYear);
            this.panel2.Controls.Add(this.lblCashierWSMonth);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lblCashierPanelWalletStation);
            this.panel2.Location = new System.Drawing.Point(1134, 202);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1173, 1064);
            this.panel2.TabIndex = 16;
            // 
            // lblCashierPanelWalletStation
            // 
            this.lblCashierPanelWalletStation.AutoSize = true;
            this.lblCashierPanelWalletStation.Location = new System.Drawing.Point(46, 62);
            this.lblCashierPanelWalletStation.Name = "lblCashierPanelWalletStation";
            this.lblCashierPanelWalletStation.Size = new System.Drawing.Size(142, 25);
            this.lblCashierPanelWalletStation.TabIndex = 0;
            this.lblCashierPanelWalletStation.Text = "Wallet Report";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Customer ID:";
            // 
            // lblCashierWSMonth
            // 
            this.lblCashierWSMonth.AutoSize = true;
            this.lblCashierWSMonth.Location = new System.Drawing.Point(43, 230);
            this.lblCashierWSMonth.Name = "lblCashierWSMonth";
            this.lblCashierWSMonth.Size = new System.Drawing.Size(78, 25);
            this.lblCashierWSMonth.TabIndex = 2;
            this.lblCashierWSMonth.Text = "Month:";
            // 
            // lblCashierWSYear
            // 
            this.lblCashierWSYear.AutoSize = true;
            this.lblCashierWSYear.Location = new System.Drawing.Point(43, 288);
            this.lblCashierWSYear.Name = "lblCashierWSYear";
            this.lblCashierWSYear.Size = new System.Drawing.Size(64, 25);
            this.lblCashierWSYear.TabIndex = 3;
            this.lblCashierWSYear.Text = "Year:";
            // 
            // txtReportCustomerID
            // 
            this.txtReportCustomerID.Location = new System.Drawing.Point(197, 170);
            this.txtReportCustomerID.Name = "txtReportCustomerID";
            this.txtReportCustomerID.Size = new System.Drawing.Size(300, 31);
            this.txtReportCustomerID.TabIndex = 4;
            // 
            // txtMonth_Cashier
            // 
            this.txtMonth_Cashier.Location = new System.Drawing.Point(197, 230);
            this.txtMonth_Cashier.Name = "txtMonth_Cashier";
            this.txtMonth_Cashier.Size = new System.Drawing.Size(299, 31);
            this.txtMonth_Cashier.TabIndex = 5;
            // 
            // txtYear_Cashier
            // 
            this.txtYear_Cashier.Location = new System.Drawing.Point(197, 288);
            this.txtYear_Cashier.Name = "txtYear_Cashier";
            this.txtYear_Cashier.Size = new System.Drawing.Size(298, 31);
            this.txtYear_Cashier.TabIndex = 6;
            // 
            // btnSearchReport
            // 
            this.btnSearchReport.Location = new System.Drawing.Point(357, 390);
            this.btnSearchReport.Name = "btnSearchReport";
            this.btnSearchReport.Size = new System.Drawing.Size(474, 123);
            this.btnSearchReport.TabIndex = 7;
            this.btnSearchReport.Text = "Report";
            this.btnSearchReport.UseVisualStyleBackColor = true;
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new System.Drawing.Point(70, 602);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.RowHeadersWidth = 82;
            this.dgvTransactions.RowTemplate.Height = 33;
            this.dgvTransactions.Size = new System.Drawing.Size(1001, 307);
            this.dgvTransactions.TabIndex = 8;
            // 
            // lblReportWS_Cashier
            // 
            this.lblReportWS_Cashier.AutoSize = true;
            this.lblReportWS_Cashier.Location = new System.Drawing.Point(86, 541);
            this.lblReportWS_Cashier.Name = "lblReportWS_Cashier";
            this.lblReportWS_Cashier.Size = new System.Drawing.Size(136, 25);
            this.lblReportWS_Cashier.TabIndex = 9;
            this.lblReportWS_Cashier.Text = "Report Table";
            // 
            // btnLogOut_Cashier
            // 
            this.btnLogOut_Cashier.Location = new System.Drawing.Point(2018, 121);
            this.btnLogOut_Cashier.Name = "btnLogOut_Cashier";
            this.btnLogOut_Cashier.Size = new System.Drawing.Size(187, 49);
            this.btnLogOut_Cashier.TabIndex = 15;
            this.btnLogOut_Cashier.Text = "Log Out";
            this.btnLogOut_Cashier.UseVisualStyleBackColor = true;
            // 
            // btnUpdateProfile_Cashier
            // 
            this.btnUpdateProfile_Cashier.Location = new System.Drawing.Point(2018, 35);
            this.btnUpdateProfile_Cashier.Name = "btnUpdateProfile_Cashier";
            this.btnUpdateProfile_Cashier.Size = new System.Drawing.Size(187, 49);
            this.btnUpdateProfile_Cashier.TabIndex = 16;
            this.btnUpdateProfile_Cashier.Text = "Update Profile";
            this.btnUpdateProfile_Cashier.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2267, 1264);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnPrintReceipt);
            this.Controls.Add(this.btnProcessPayment);
            this.Controls.Add(this.lblOrderStatusValue);
            this.Controls.Add(this.lblOrderTotalValue);
            this.Controls.Add(this.lblWalletBalanceValue);
            this.Controls.Add(this.lblCustomerNameVale);
            this.Controls.Add(this.txtOrderID);
            this.Controls.Add(this.txtCustomerID);
            this.Controls.Add(this.lblOrderStatus);
            this.Controls.Add(this.lblOrderTotal);
            this.Controls.Add(this.lblWalletBalance);
            this.Controls.Add(this.lblCustomerName);
            this.Controls.Add(this.lblOrderID);
            this.Controls.Add(this.lblCustomerID);
            this.Name = "Form1";
            this.Text = "Form1";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCustomerID;
        private System.Windows.Forms.Label lblOrderID;
        private System.Windows.Forms.Label lblCustomerName;
        private System.Windows.Forms.Label lblWalletBalance;
        private System.Windows.Forms.Label lblOrderTotal;
        private System.Windows.Forms.Label lblOrderStatus;
        private System.Windows.Forms.TextBox txtCustomerID;
        private System.Windows.Forms.TextBox txtOrderID;
        private System.Windows.Forms.Label lblCustomerNameVale;
        private System.Windows.Forms.Label lblWalletBalanceValue;
        private System.Windows.Forms.Label lblOrderTotalValue;
        private System.Windows.Forms.Label lblOrderStatusValue;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Label CashierSystemTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtMonth_Cashier;
        private System.Windows.Forms.TextBox txtReportCustomerID;
        private System.Windows.Forms.Label lblCashierWSYear;
        private System.Windows.Forms.Label lblCashierWSMonth;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblCashierPanelWalletStation;
        private System.Windows.Forms.TextBox txtYear_Cashier;
        private System.Windows.Forms.Button btnUpdateProfile_Cashier;
        private System.Windows.Forms.Button btnLogOut_Cashier;
        private System.Windows.Forms.Label lblReportWS_Cashier;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.Button btnSearchReport;
    }
}

