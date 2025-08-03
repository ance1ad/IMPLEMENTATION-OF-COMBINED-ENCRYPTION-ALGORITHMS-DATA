namespace AES
{
    partial class Form1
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
            sourceTb = new TextBox();
            cipherTb = new TextBox();
            label2 = new Label();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            rbText = new RadioButton();
            rbNumbers = new RadioButton();
            label3 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label11 = new Label();
            pTb = new TextBox();
            qTb = new TextBox();
            nTb = new TextBox();
            openKeyTb = new TextBox();
            closeKeyTb = new TextBox();
            labo = new Label();
            pBitsTb = new TextBox();
            qBitsTb = new TextBox();
            keyBitsTb = new TextBox();
            pGenerate = new Button();
            button4 = new Button();
            button5 = new Button();
            fileBtn = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // sourceTb
            // 
            sourceTb.Font = new Font("Segoe UI", 18F);
            sourceTb.Location = new Point(188, 342);
            sourceTb.Margin = new Padding(4);
            sourceTb.Multiline = true;
            sourceTb.Name = "sourceTb";
            sourceTb.ScrollBars = ScrollBars.Vertical;
            sourceTb.Size = new Size(447, 533);
            sourceTb.TabIndex = 2;
            // 
            // cipherTb
            // 
            cipherTb.Font = new Font("Segoe UI", 18F);
            cipherTb.Location = new Point(901, 342);
            cipherTb.Margin = new Padding(4);
            cipherTb.Multiline = true;
            cipherTb.Name = "cipherTb";
            cipherTb.ScrollBars = ScrollBars.Vertical;
            cipherTb.Size = new Size(430, 533);
            cipherTb.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(295, 306);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(189, 32);
            label2.TabIndex = 4;
            label2.Text = "Исходный текст";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F);
            label4.Location = new Point(980, 306);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(263, 32);
            label4.TabIndex = 4;
            label4.Text = "Зашифрованный текст";
            // 
            // button1
            // 
            button1.BackColor = Color.SpringGreen;
            button1.Location = new Point(642, 531);
            button1.Name = "button1";
            button1.Size = new Size(118, 37);
            button1.TabIndex = 5;
            button1.Text = "Шифровать";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Lime;
            button2.Location = new Point(766, 531);
            button2.Name = "button2";
            button2.Size = new Size(128, 37);
            button2.TabIndex = 6;
            button2.Text = "Дешифровать";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // rbText
            // 
            rbText.AutoSize = true;
            rbText.Location = new Point(690, 441);
            rbText.Name = "rbText";
            rbText.Size = new Size(150, 25);
            rbText.TabIndex = 7;
            rbText.TabStop = true;
            rbText.Text = "Работа с текстом";
            rbText.UseVisualStyleBackColor = true;
            // 
            // rbNumbers
            // 
            rbNumbers.AutoSize = true;
            rbNumbers.Location = new Point(690, 472);
            rbNumbers.Name = "rbNumbers";
            rbNumbers.Size = new Size(154, 25);
            rbNumbers.TabIndex = 8;
            rbNumbers.TabStop = true;
            rbNumbers.Text = "Работа с числами";
            rbNumbers.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F);
            label3.Location = new Point(503, 28);
            label3.Name = "label3";
            label3.Size = new Size(25, 30);
            label3.TabIndex = 10;
            label3.Text = "p";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 15.75F);
            label6.Location = new Point(503, 69);
            label6.Name = "label6";
            label6.Size = new Size(25, 30);
            label6.TabIndex = 11;
            label6.Text = "q";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 15.75F);
            label7.Location = new Point(503, 106);
            label7.Name = "label7";
            label7.Size = new Size(25, 30);
            label7.TabIndex = 12;
            label7.Text = "n";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 15.75F);
            label8.Location = new Point(564, 144);
            label8.Name = "label8";
            label8.Size = new Size(167, 30);
            label8.TabIndex = 13;
            label8.Text = "Открытый ключ";
            label8.Click += label8_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 15.75F);
            label9.Location = new Point(567, 226);
            label9.Name = "label9";
            label9.Size = new Size(164, 30);
            label9.TabIndex = 14;
            label9.Text = "Закрытый ключ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15.75F);
            label11.Location = new Point(798, 26);
            label11.Name = "label11";
            label11.Size = new Size(57, 30);
            label11.TabIndex = 16;
            label11.Text = "байт";
            // 
            // pTb
            // 
            pTb.Font = new Font("Segoe UI", 15.75F);
            pTb.Location = new Point(534, 23);
            pTb.Name = "pTb";
            pTb.Size = new Size(239, 35);
            pTb.TabIndex = 21;
            // 
            // qTb
            // 
            qTb.Font = new Font("Segoe UI", 15.75F);
            qTb.Location = new Point(534, 61);
            qTb.Name = "qTb";
            qTb.Size = new Size(239, 35);
            qTb.TabIndex = 22;
            // 
            // nTb
            // 
            nTb.Font = new Font("Segoe UI", 15.75F);
            nTb.Location = new Point(534, 103);
            nTb.Name = "nTb";
            nTb.Size = new Size(239, 35);
            nTb.TabIndex = 21;
            // 
            // openKeyTb
            // 
            openKeyTb.Font = new Font("Segoe UI", 15.75F);
            openKeyTb.Location = new Point(530, 177);
            openKeyTb.Name = "openKeyTb";
            openKeyTb.Size = new Size(243, 35);
            openKeyTb.TabIndex = 22;
            // 
            // closeKeyTb
            // 
            closeKeyTb.Font = new Font("Segoe UI", 15.75F);
            closeKeyTb.Location = new Point(530, 259);
            closeKeyTb.Name = "closeKeyTb";
            closeKeyTb.Size = new Size(243, 35);
            closeKeyTb.TabIndex = 23;
            // 
            // labo
            // 
            labo.AutoSize = true;
            labo.Font = new Font("Segoe UI", 15.75F);
            labo.Location = new Point(837, 161);
            labo.Name = "labo";
            labo.Size = new Size(142, 30);
            labo.TabIndex = 16;
            labo.Text = "Байт на ключ";
            // 
            // pBitsTb
            // 
            pBitsTb.Font = new Font("Segoe UI", 15.75F);
            pBitsTb.Location = new Point(882, 23);
            pBitsTb.Name = "pBitsTb";
            pBitsTb.Size = new Size(62, 35);
            pBitsTb.TabIndex = 21;
            pBitsTb.TextChanged += textBox7_TextChanged;
            // 
            // qBitsTb
            // 
            qBitsTb.Font = new Font("Segoe UI", 15.75F);
            qBitsTb.Location = new Point(882, 61);
            qBitsTb.Name = "qBitsTb";
            qBitsTb.Size = new Size(62, 35);
            qBitsTb.TabIndex = 21;
            qBitsTb.TextChanged += textBox7_TextChanged;
            // 
            // keyBitsTb
            // 
            keyBitsTb.Font = new Font("Segoe UI", 15.75F);
            keyBitsTb.Location = new Point(981, 158);
            keyBitsTb.Name = "keyBitsTb";
            keyBitsTb.Size = new Size(62, 35);
            keyBitsTb.TabIndex = 21;
            keyBitsTb.TextChanged += textBox7_TextChanged;
            // 
            // pGenerate
            // 
            pGenerate.BackColor = Color.SpringGreen;
            pGenerate.Font = new Font("Segoe UI", 15.75F);
            pGenerate.Location = new Point(950, 23);
            pGenerate.Name = "pGenerate";
            pGenerate.Size = new Size(160, 35);
            pGenerate.TabIndex = 24;
            pGenerate.Text = "Генерировать";
            pGenerate.UseVisualStyleBackColor = false;
            pGenerate.Click += pGenerate_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.SpringGreen;
            button4.Font = new Font("Segoe UI", 15.75F);
            button4.Location = new Point(852, 194);
            button4.Name = "button4";
            button4.Size = new Size(163, 35);
            button4.TabIndex = 24;
            button4.Text = "Генерировать";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.SpringGreen;
            button5.Font = new Font("Segoe UI", 15.75F);
            button5.Location = new Point(950, 59);
            button5.Name = "button5";
            button5.Size = new Size(160, 40);
            button5.TabIndex = 24;
            button5.Text = "Генерировать";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // fileBtn
            // 
            fileBtn.Location = new Point(690, 636);
            fileBtn.Name = "fileBtn";
            fileBtn.Size = new Size(138, 36);
            fileBtn.TabIndex = 25;
            fileBtn.Text = "Загрузка в файл";
            fileBtn.UseVisualStyleBackColor = true;
            fileBtn.Click += fileBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F);
            label1.Location = new Point(798, 69);
            label1.Name = "label1";
            label1.Size = new Size(57, 30);
            label1.TabIndex = 16;
            label1.Text = "байт";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1593, 1163);
            Controls.Add(fileBtn);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(pGenerate);
            Controls.Add(closeKeyTb);
            Controls.Add(openKeyTb);
            Controls.Add(nTb);
            Controls.Add(qTb);
            Controls.Add(keyBitsTb);
            Controls.Add(qBitsTb);
            Controls.Add(pBitsTb);
            Controls.Add(pTb);
            Controls.Add(labo);
            Controls.Add(label1);
            Controls.Add(label11);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label3);
            Controls.Add(rbNumbers);
            Controls.Add(rbText);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(cipherTb);
            Controls.Add(sourceTb);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "AES-128";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox sourceTb;
        private TextBox cipherTb;
        private Label label2;
        private Label label4;
        private Button button1;
        private Button button2;
        private RadioButton rbText;
        private RadioButton rbNumbers;
        private Label label3;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label11;
        private TextBox pTb;
        private TextBox qTb;
        private TextBox nTb;
        private TextBox openKeyTb;
        private TextBox closeKeyTb;
        private Label labo;
        private TextBox pBitsTb;
        private TextBox qBitsTb;
        private TextBox keyBitsTb;
        private Button pGenerate;
        private Button button4;
        private Button button5;
        private Button fileBtn;
        private Label label1;
    }
}
