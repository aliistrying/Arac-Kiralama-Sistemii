namespace WinFormsApp1
{
    partial class Form3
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
            Parolatext = new TextBox();
            IDtext = new TextBox();
            label3 = new Label();
            label2 = new Label();
            YParolatext = new TextBox();
            label1 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // Parolatext
            // 
            Parolatext.Location = new Point(305, 218);
            Parolatext.Name = "Parolatext";
            Parolatext.Size = new Size(363, 27);
            Parolatext.TabIndex = 8;
            // 
            // IDtext
            // 
            IDtext.Location = new Point(305, 122);
            IDtext.Name = "IDtext";
            IDtext.Size = new Size(363, 27);
            IDtext.TabIndex = 7;
            IDtext.TextChanged += IDtext_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Inter Medium", 12F, FontStyle.Bold);
            label3.Location = new Point(208, 217);
            label3.Name = "label3";
            label3.Size = new Size(72, 28);
            label3.TabIndex = 6;
            label3.Text = "Parola";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Inter Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(152, 120);
            label2.Name = "label2";
            label2.Size = new Size(128, 28);
            label2.TabIndex = 5;
            label2.Text = "Kullanıcı Adı";
            // 
            // YParolatext
            // 
            YParolatext.Location = new Point(305, 269);
            YParolatext.Name = "YParolatext";
            YParolatext.Size = new Size(363, 27);
            YParolatext.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Inter Medium", 12F, FontStyle.Bold);
            label1.Location = new Point(126, 268);
            label1.Name = "label1";
            label1.Size = new Size(154, 28);
            label1.TabIndex = 9;
            label1.Text = "Yeniden Parola";
            label1.TextAlign = ContentAlignment.TopRight;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(305, 67);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(363, 27);
            textBox2.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Inter Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(242, 66);
            label4.Name = "label4";
            label4.Size = new Size(38, 28);
            label4.TabIndex = 11;
            label4.Text = "Ad";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label5.ForeColor = Color.DarkRed;
            label5.Location = new Point(392, 165);
            label5.Name = "label5";
            label5.Size = new Size(187, 20);
            label5.TabIndex = 13;
            label5.Text = "Bu kullanıcı adı kullanımda.";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label6.ForeColor = Color.DarkRed;
            label6.Location = new Point(416, 316);
            label6.Name = "label6";
            label6.Size = new Size(144, 20);
            label6.TabIndex = 14;
            label6.Text = "Parolalar eşleşmiyor!";
            // 
            // button2
            // 
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 255, 192);
            button2.Font = new Font("Public Sans", 12F, FontStyle.Bold);
            button2.Location = new Point(416, 366);
            button2.Name = "button2";
            button2.RightToLeft = RightToLeft.Yes;
            button2.Size = new Size(120, 37);
            button2.TabIndex = 16;
            button2.Text = "Oluştur";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 463);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(YParolatext);
            Controls.Add(label1);
            Controls.Add(Parolatext);
            Controls.Add(IDtext);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Form3";
            Text = "Kullanıcı Oluştur";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Parolatext;
        private TextBox IDtext;
        private Label label3;
        private Label label2;
        private TextBox YParolatext;
        private Label label1;
        private TextBox textBox2;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button2;
    }
}