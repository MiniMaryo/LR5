namespace LR5
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.userControlName1 = new LR5.FolderforModel.UserControlName();
            this.userControlName2 = new LR5.FolderforModel.UserControlName();
            this.userControlName3 = new LR5.FolderforModel.UserControlName();
            this.userControlName4 = new LR5.FolderforModel.UserControlName();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(12, 142);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(44, 159);
            this.button1.TabIndex = 2;
            this.button1.Text = "<";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(752, 151);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(36, 159);
            this.button2.TabIndex = 3;
            this.button2.Text = ">";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // userControlName1
            // 
            this.userControlName1.Location = new System.Drawing.Point(120, 54);
            this.userControlName1.Name = "userControlName1";
            this.userControlName1.Size = new System.Drawing.Size(263, 313);
            this.userControlName1.TabIndex = 0;
            this.userControlName1.Load += new System.EventHandler(this.Form1_Load);
            // 
            // userControlName2
            // 
            this.userControlName2.Location = new System.Drawing.Point(418, 54);
            this.userControlName2.Name = "userControlName2";
            this.userControlName2.Size = new System.Drawing.Size(263, 313);
            this.userControlName2.TabIndex = 1;
            this.userControlName2.Load += new System.EventHandler(this.Form1_Load);
            // 
            // userControlName3
            // 
            this.userControlName3.Location = new System.Drawing.Point(123, 65);
            this.userControlName3.Name = "userControlName3";
            this.userControlName3.Size = new System.Drawing.Size(263, 313);
            this.userControlName3.TabIndex = 4;
            this.userControlName3.Load += new System.EventHandler(this.Form1_Load);
            // 
            // userControlName4
            // 
            this.userControlName4.Location = new System.Drawing.Point(430, 65);
            this.userControlName4.Name = "userControlName4";
            this.userControlName4.Size = new System.Drawing.Size(263, 313);
            this.userControlName4.TabIndex = 5;
            this.userControlName4.Load += new System.EventHandler(this.Form1_Load);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.userControlName4);
            this.Controls.Add(this.userControlName3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FolderforModel.UserControlName userControlName1;
        private FolderforModel.UserControlName userControlName2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private FolderforModel.UserControlName userControlName3;
        private FolderforModel.UserControlName userControlName4;
    }
}

