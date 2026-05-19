namespace WinFormsApp1
{
    partial class Giris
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
            label2 = new Label();
            label3 = new Label();
            IDtext = new TextBox();
            Parolatext = new TextBox();
            button1 = new Button();
            button2 = new Button();
            label4 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter", 20F, FontStyle.Bold);
            label1.Location = new Point(175, 17);
            label1.Name = "label1";
            label1.Size = new Size(551, 49);
            label1.TabIndex = 0;
            label1.Text = "Araba Kiralama Yönetim Sistemi";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Inter Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(140, 116);
            label2.Name = "label2";
            label2.Size = new Size(128, 28);
            label2.TabIndex = 1;
            label2.Text = "Kullanıcı Adı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Inter Medium", 12F, FontStyle.Bold);
            label3.Location = new Point(196, 169);
            label3.Name = "label3";
            label3.Size = new Size(72, 28);
            label3.TabIndex = 2;
            label3.Text = "Parola";
            // 
            // IDtext
            // 
            IDtext.Location = new Point(288, 116);
            IDtext.Name = "IDtext";
            IDtext.Size = new Size(363, 27);
            IDtext.TabIndex = 3;
            IDtext.TextChanged += IDtext_TextChanged;
            // 
            // Parolatext
            // 
            Parolatext.Location = new Point(288, 169);
            Parolatext.Name = "Parolatext";
            Parolatext.Size = new Size(363, 27);
            Parolatext.TabIndex = 4;
            Parolatext.TextChanged += Parolatext_TextChanged;
            // 
            // button1
            // 
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            button1.Font = new Font("Public Sans", 12F, FontStyle.Bold);
            button1.Location = new Point(404, 291);
            button1.Name = "button1";
            button1.RightToLeft = RightToLeft.Yes;
            button1.Size = new Size(120, 37);
            button1.TabIndex = 5;
            button1.Text = "Giriş";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            button2.Font = new Font("Public Sans", 12F, FontStyle.Bold);
            button2.Location = new Point(358, 352);
            button2.Name = "button2";
            button2.RightToLeft = RightToLeft.Yes;
            button2.Size = new Size(223, 57);
            button2.TabIndex = 6;
            button2.Text = "Kullanıcı Oluştur";
            button2.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkRed;
            label4.Location = new Point(436, 239);
            label4.Name = "label4";
            label4.Size = new Size(53, 23);
            label4.TabIndex = 7;
            label4.Text = "label4";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Giris
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 462);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(Parolatext);
            Controls.Add(IDtext);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Giris";
            Text = "Giriş";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox IDtext;
        private TextBox Parolatext;
        private Button button1;
        private Button button2;
        private Label label4;
    }
}
