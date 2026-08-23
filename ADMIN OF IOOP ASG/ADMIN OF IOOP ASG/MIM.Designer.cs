namespace ADMIN_OF_IOOP_ASG
{
    partial class MIM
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
            this.lstMenu = new System.Windows.Forms.ListBox();
            this.btnMenuAdd = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lstIngredients = new System.Windows.Forms.ListBox();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtMenuId = new System.Windows.Forms.TextBox();
            this.txtMenu = new System.Windows.Forms.TextBox();
            this.btnMenuRemove = new System.Windows.Forms.Button();
            this.btnIngredientAdd = new System.Windows.Forms.Button();
            this.btnIngredientRemove = new System.Windows.Forms.Button();
            this.lblIngredientId = new System.Windows.Forms.Label();
            this.lblMenu = new System.Windows.Forms.Label();
            this.txtIngredientId = new System.Windows.Forms.TextBox();
            this.txtIngredient = new System.Windows.Forms.TextBox();
            this.cbMode = new System.Windows.Forms.CheckBox();
            this.lblMenuId = new System.Windows.Forms.Label();
            this.cbMI = new System.Windows.Forms.CheckBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblIngredient = new System.Windows.Forms.Label();
            this.lblCategory = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lstMenu
            // 
            this.lstMenu.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstMenu.FormattingEnabled = true;
            this.lstMenu.ItemHeight = 24;
            this.lstMenu.Location = new System.Drawing.Point(37, 242);
            this.lstMenu.Name = "lstMenu";
            this.lstMenu.Size = new System.Drawing.Size(1035, 220);
            this.lstMenu.TabIndex = 0;
            this.lstMenu.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // btnMenuAdd
            // 
            this.btnMenuAdd.Font = new System.Drawing.Font("Comic Sans MS", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuAdd.Location = new System.Drawing.Point(1078, 266);
            this.btnMenuAdd.Name = "btnMenuAdd";
            this.btnMenuAdd.Size = new System.Drawing.Size(111, 40);
            this.btnMenuAdd.TabIndex = 2;
            this.btnMenuAdd.Text = "Add";
            this.btnMenuAdd.UseVisualStyleBackColor = true;
            this.btnMenuAdd.Click += new System.EventHandler(this.btnMenuAdd_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Comic Sans MS", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(271, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(720, 60);
            this.label1.TabIndex = 3;
            this.label1.Text = "Menu / Ingredients Management";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lstIngredients
            // 
            this.lstIngredients.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstIngredients.FormattingEnabled = true;
            this.lstIngredients.ItemHeight = 24;
            this.lstIngredients.Location = new System.Drawing.Point(37, 469);
            this.lstIngredients.Name = "lstIngredients";
            this.lstIngredients.Size = new System.Drawing.Size(1035, 220);
            this.lstIngredients.TabIndex = 4;
            // 
            // cmbCategory
            // 
            this.cmbCategory.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Items.AddRange(new object[] {
            "Breakfast",
            "Lunch",
            "Dinner",
            "Snacks",
            "Drinks"});
            this.cmbCategory.Location = new System.Drawing.Point(950, 127);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(222, 41);
            this.cmbCategory.TabIndex = 5;
            this.cmbCategory.SelectedIndexChanged += new System.EventHandler(this.cmbCategory_SelectedIndexChanged);
            // 
            // txtMenuId
            // 
            this.txtMenuId.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenuId.Location = new System.Drawing.Point(176, 94);
            this.txtMenuId.Name = "txtMenuId";
            this.txtMenuId.Size = new System.Drawing.Size(222, 41);
            this.txtMenuId.TabIndex = 6;
            // 
            // txtMenu
            // 
            this.txtMenu.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMenu.Location = new System.Drawing.Point(606, 91);
            this.txtMenu.Name = "txtMenu";
            this.txtMenu.Size = new System.Drawing.Size(222, 41);
            this.txtMenu.TabIndex = 9;
            // 
            // btnMenuRemove
            // 
            this.btnMenuRemove.Font = new System.Drawing.Font("Comic Sans MS", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMenuRemove.Location = new System.Drawing.Point(1078, 380);
            this.btnMenuRemove.Name = "btnMenuRemove";
            this.btnMenuRemove.Size = new System.Drawing.Size(111, 40);
            this.btnMenuRemove.TabIndex = 10;
            this.btnMenuRemove.Text = "Remove";
            this.btnMenuRemove.UseVisualStyleBackColor = true;
            this.btnMenuRemove.Click += new System.EventHandler(this.btnMenuRemove_Click);
            // 
            // btnIngredientAdd
            // 
            this.btnIngredientAdd.Font = new System.Drawing.Font("Comic Sans MS", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngredientAdd.Location = new System.Drawing.Point(1078, 510);
            this.btnIngredientAdd.Name = "btnIngredientAdd";
            this.btnIngredientAdd.Size = new System.Drawing.Size(111, 40);
            this.btnIngredientAdd.TabIndex = 11;
            this.btnIngredientAdd.Text = "Add";
            this.btnIngredientAdd.UseVisualStyleBackColor = true;
            this.btnIngredientAdd.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnIngredientRemove
            // 
            this.btnIngredientRemove.Font = new System.Drawing.Font("Comic Sans MS", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIngredientRemove.Location = new System.Drawing.Point(1078, 604);
            this.btnIngredientRemove.Name = "btnIngredientRemove";
            this.btnIngredientRemove.Size = new System.Drawing.Size(111, 40);
            this.btnIngredientRemove.TabIndex = 12;
            this.btnIngredientRemove.Text = "Remove";
            this.btnIngredientRemove.UseVisualStyleBackColor = true;
            this.btnIngredientRemove.Click += new System.EventHandler(this.btnIngredientRemove_Click);
            // 
            // lblIngredientId
            // 
            this.lblIngredientId.AutoSize = true;
            this.lblIngredientId.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngredientId.Location = new System.Drawing.Point(37, 156);
            this.lblIngredientId.Name = "lblIngredientId";
            this.lblIngredientId.Size = new System.Drawing.Size(133, 24);
            this.lblIngredientId.TabIndex = 13;
            this.lblIngredientId.Text = "Ingredient ID:";
            this.lblIngredientId.Click += new System.EventHandler(this.label2_Click);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.Location = new System.Drawing.Point(443, 101);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(121, 24);
            this.lblMenu.TabIndex = 14;
            this.lblMenu.Text = "Dishes Name:";
            // 
            // txtIngredientId
            // 
            this.txtIngredientId.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngredientId.Location = new System.Drawing.Point(176, 146);
            this.txtIngredientId.Name = "txtIngredientId";
            this.txtIngredientId.Size = new System.Drawing.Size(222, 41);
            this.txtIngredientId.TabIndex = 15;
            // 
            // txtIngredient
            // 
            this.txtIngredient.Font = new System.Drawing.Font("Comic Sans MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIngredient.Location = new System.Drawing.Point(606, 143);
            this.txtIngredient.Name = "txtIngredient";
            this.txtIngredient.Size = new System.Drawing.Size(222, 41);
            this.txtIngredient.TabIndex = 16;
            // 
            // cbMode
            // 
            this.cbMode.AutoSize = true;
            this.cbMode.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMode.Location = new System.Drawing.Point(934, 212);
            this.cbMode.Name = "cbMode";
            this.cbMode.Size = new System.Drawing.Size(151, 28);
            this.cbMode.TabIndex = 18;
            this.cbMode.Text = "Remove Mode";
            this.cbMode.UseVisualStyleBackColor = true;
            this.cbMode.CheckedChanged += new System.EventHandler(this.chkRemoveMode_CheckedChanged);
            // 
            // lblMenuId
            // 
            this.lblMenuId.AutoSize = true;
            this.lblMenuId.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenuId.Location = new System.Drawing.Point(37, 105);
            this.lblMenuId.Name = "lblMenuId";
            this.lblMenuId.Size = new System.Drawing.Size(97, 24);
            this.lblMenuId.TabIndex = 19;
            this.lblMenuId.Text = "Dishes ID:";
            // 
            // cbMI
            // 
            this.cbMI.AutoSize = true;
            this.cbMI.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbMI.Location = new System.Drawing.Point(37, 211);
            this.cbMI.Name = "cbMI";
            this.cbMI.Size = new System.Drawing.Size(189, 28);
            this.cbMI.TabIndex = 20;
            this.cbMI.Text = "Menu/Ingredients";
            this.cbMI.UseVisualStyleBackColor = true;
            this.cbMI.CheckedChanged += new System.EventHandler(this.chkMenuIngredients_CheckedChanged);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(488, 213);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(61, 24);
            this.lblResult.TabIndex = 21;
            this.lblResult.Text = "label5";
            // 
            // lblIngredient
            // 
            this.lblIngredient.AutoSize = true;
            this.lblIngredient.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblIngredient.Location = new System.Drawing.Point(443, 153);
            this.lblIngredient.Name = "lblIngredient";
            this.lblIngredient.Size = new System.Drawing.Size(157, 24);
            this.lblIngredient.TabIndex = 22;
            this.lblIngredient.Text = "Ingredient Name:";
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Comic Sans MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.Location = new System.Drawing.Point(946, 95);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(134, 24);
            this.lblCategory.TabIndex = 23;
            this.lblCategory.Text = "Menu Category";
            // 
            // MIM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1222, 705);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.lblIngredient);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.cbMI);
            this.Controls.Add(this.lblMenuId);
            this.Controls.Add(this.cbMode);
            this.Controls.Add(this.txtIngredient);
            this.Controls.Add(this.txtIngredientId);
            this.Controls.Add(this.lblMenu);
            this.Controls.Add(this.lblIngredientId);
            this.Controls.Add(this.btnIngredientRemove);
            this.Controls.Add(this.btnIngredientAdd);
            this.Controls.Add(this.btnMenuRemove);
            this.Controls.Add(this.txtMenu);
            this.Controls.Add(this.txtMenuId);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.lstIngredients);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnMenuAdd);
            this.Controls.Add(this.lstMenu);
            this.Name = "MIM";
            this.Text = "Menu / Ingredients Management";
            this.Load += new System.EventHandler(this.MIM_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lstMenu;
        private System.Windows.Forms.Button btnMenuAdd;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstIngredients;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtMenuId;
        private System.Windows.Forms.TextBox txtMenu;
        private System.Windows.Forms.Button btnMenuRemove;
        private System.Windows.Forms.Button btnIngredientAdd;
        private System.Windows.Forms.Button btnIngredientRemove;
        private System.Windows.Forms.Label lblIngredientId;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.TextBox txtIngredientId;
        private System.Windows.Forms.TextBox txtIngredient;
        private System.Windows.Forms.CheckBox cbMode;
        private System.Windows.Forms.Label lblMenuId;
        private System.Windows.Forms.CheckBox cbMI;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblIngredient;
        private System.Windows.Forms.Label lblCategory;
    }
}