namespace application_Login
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_n = new System.Windows.Forms.TextBox();
            this.txt_p = new System.Windows.Forms.TextBox();
            this.but_login = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.checklogin = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(207, 142);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Username";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(207, 197);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Password";
            // 
            // txt_n
            // 
            this.txt_n.Location = new System.Drawing.Point(308, 139);
            this.txt_n.Name = "txt_n";
            this.txt_n.Size = new System.Drawing.Size(177, 24);
            this.txt_n.TabIndex = 2;
            // 
            // txt_p
            // 
            this.txt_p.Location = new System.Drawing.Point(308, 197);
            this.txt_p.Name = "txt_p";
            this.txt_p.Size = new System.Drawing.Size(177, 24);
            this.txt_p.TabIndex = 3;
            // 
            // but_login
            // 
            this.but_login.Location = new System.Drawing.Point(308, 294);
            this.but_login.Name = "but_login";
            this.but_login.Size = new System.Drawing.Size(123, 45);
            this.but_login.TabIndex = 4;
            this.but_login.Text = "LOGIN";
            this.but_login.UseVisualStyleBackColor = true;
            this.but_login.Click += new System.EventHandler(this.but_login_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(300, 34);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(187, 48);
            this.label3.TabIndex = 5;
            this.label3.Text = "Facebook";
            // 
            // checklogin
            // 
            this.checklogin.AutoSize = true;
            this.checklogin.Font = new System.Drawing.Font("Tahoma", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checklogin.Location = new System.Drawing.Point(329, 247);
            this.checklogin.Name = "checklogin";
            this.checklogin.Size = new System.Drawing.Size(164, 20);
            this.checklogin.TabIndex = 6;
            this.checklogin.Text = "Forget the password";
            this.checklogin.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.checklogin);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.but_login);
            this.Controls.Add(this.txt_p);
            this.Controls.Add(this.txt_n);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Login";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_n;
        private System.Windows.Forms.TextBox txt_p;
        private System.Windows.Forms.Button but_login;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox checklogin;
    }
}

