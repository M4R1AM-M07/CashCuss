namespace ADMIN_OF_IOOP_ASG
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
            this.btnUpdateOwn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.btnManagement = new System.Windows.Forms.Button();
            this.btnMapping = new System.Windows.Forms.Button();
            this.btnUpdateUser = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUpdateOwn
            // 
            this.btnUpdateOwn.Font = new System.Drawing.Font("Comic Sans MS", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateOwn.Location = new System.Drawing.Point(151, 237);
            this.btnUpdateOwn.Name = "btnUpdateOwn";
            this.btnUpdateOwn.Size = new System.Drawing.Size(235, 57);
            this.btnUpdateOwn.TabIndex = 4;
            this.btnUpdateOwn.Text = "Update Own Profile";
            this.btnUpdateOwn.UseVisualStyleBackColor = true;
            this.btnUpdateOwn.Click += new System.EventHandler(this.btnUpdateOwn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Comic Sans MS", 26F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(233, 74);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(537, 72);
            this.label4.TabIndex = 9;
            this.label4.Text = "ADMIN FUNCTION";
            // 
            // btnManagement
            // 
            this.btnManagement.Font = new System.Drawing.Font("Comic Sans MS", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManagement.Location = new System.Drawing.Point(504, 393);
            this.btnManagement.Name = "btnManagement";
            this.btnManagement.Size = new System.Drawing.Size(404, 57);
            this.btnManagement.TabIndex = 11;
            this.btnManagement.Text = "Menu / Ingredients Management";
            this.btnManagement.UseVisualStyleBackColor = true;
            this.btnManagement.Click += new System.EventHandler(this.btnManagement_Click);
            // 
            // btnMapping
            // 
            this.btnMapping.Font = new System.Drawing.Font("Comic Sans MS", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMapping.Location = new System.Drawing.Point(64, 393);
            this.btnMapping.Name = "btnMapping";
            this.btnMapping.Size = new System.Drawing.Size(404, 57);
            this.btnMapping.TabIndex = 12;
            this.btnMapping.Text = "Ingredients To Menu Mapping";
            this.btnMapping.UseVisualStyleBackColor = true;
            this.btnMapping.Click += new System.EventHandler(this.btnMapping_Click);
            // 
            // btnUpdateUser
            // 
            this.btnUpdateUser.Font = new System.Drawing.Font("Comic Sans MS", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateUser.Location = new System.Drawing.Point(590, 237);
            this.btnUpdateUser.Name = "btnUpdateUser";
            this.btnUpdateUser.Size = new System.Drawing.Size(235, 57);
            this.btnUpdateUser.TabIndex = 13;
            this.btnUpdateUser.Text = "Update User Profile";
            this.btnUpdateUser.UseVisualStyleBackColor = true;
            this.btnUpdateUser.Click += new System.EventHandler(this.btnUpdateUser_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 656);
            this.Controls.Add(this.btnUpdateUser);
            this.Controls.Add(this.btnMapping);
            this.Controls.Add(this.btnManagement);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnUpdateOwn);
            this.Name = "Form1";
            this.Text = "User Management";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnUpdateOwn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnManagement;
        private System.Windows.Forms.Button btnMapping;
        private System.Windows.Forms.Button btnUpdateUser;
    }
}

