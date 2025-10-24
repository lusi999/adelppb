namespace adelppb
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lbusername = new Label();
            lbpassword = new Label();
            txtusername = new TextBox();
            txtpassword = new TextBox();
            btnlogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(12, 29);
            label1.Name = "label1";
            label1.Size = new Size(409, 26);
            label1.TabIndex = 0;
            label1.Text = "LOGIN FORM";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbusername
            // 
            lbusername.AutoSize = true;
            lbusername.Location = new Point(61, 86);
            lbusername.Name = "lbusername";
            lbusername.Size = new Size(59, 15);
            lbusername.TabIndex = 1;
            lbusername.Text = "username";
            // 
            // lbpassword
            // 
            lbpassword.AutoSize = true;
            lbpassword.Location = new Point(61, 153);
            lbpassword.Name = "lbpassword";
            lbpassword.Size = new Size(57, 15);
            lbpassword.TabIndex = 2;
            lbpassword.Text = "password";
            // 
            // txtusername
            // 
            txtusername.Location = new Point(61, 104);
            txtusername.Name = "txtusername";
            txtusername.Size = new Size(176, 23);
            txtusername.TabIndex = 3;
            // 
            // txtpassword
            // 
            txtpassword.Location = new Point(61, 171);
            txtpassword.Name = "txtpassword";
            txtpassword.Size = new Size(176, 23);
            txtpassword.TabIndex = 4;
            // 
            // btnlogin
            // 
            btnlogin.Location = new Point(61, 240);
            btnlogin.Name = "btnlogin";
            btnlogin.Size = new Size(75, 23);
            btnlogin.TabIndex = 5;
            btnlogin.Text = "LOGIN";
            btnlogin.UseVisualStyleBackColor = true;
            btnlogin.Click += btnlogin_Click_1;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 417);
            Controls.Add(btnlogin);
            Controls.Add(txtpassword);
            Controls.Add(txtusername);
            Controls.Add(lbpassword);
            Controls.Add(lbusername);
            Controls.Add(label1);
            Name = "LoginForm";
            Text = "Login Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lbusername;
        private Label lbpassword;
        private TextBox txtusername;
        private TextBox txtpassword;
        private Button btnlogin;
    }
}
