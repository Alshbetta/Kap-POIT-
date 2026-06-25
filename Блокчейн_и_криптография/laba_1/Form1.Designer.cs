namespace laba_1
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
            label1 = new Label();
            listOfSizes = new ComboBox();
            label2 = new Label();
            textFoHash = new TextBox();
            textResult = new TextBox();
            label3 = new Label();
            buttonHashing = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.White;
            label1.Location = new Point(33, 150);
            label1.Name = "label1";
            label1.Size = new Size(264, 20);
            label1.TabIndex = 0;
            label1.Text = "Выберите подходящий размер хэша";
            // 
            // listOfSizes
            // 
            listOfSizes.DropDownStyle = ComboBoxStyle.DropDownList;
            listOfSizes.FormattingEnabled = true;
            listOfSizes.Location = new Point(319, 150);
            listOfSizes.Name = "listOfSizes";
            listOfSizes.Size = new Size(151, 28);
            listOfSizes.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.White;
            label2.Location = new Point(33, 9);
            label2.Name = "label2";
            label2.Size = new Size(306, 20);
            label2.TabIndex = 2;
            label2.Text = "Введите текст, который хотите хэшировать";
            // 
            // textFoHash
            // 
            textFoHash.Location = new Point(33, 32);
            textFoHash.Multiline = true;
            textFoHash.Name = "textFoHash";
            textFoHash.Size = new Size(755, 95);
            textFoHash.TabIndex = 3;
            // 
            // textResult
            // 
            textResult.Location = new Point(33, 288);
            textResult.Multiline = true;
            textResult.Name = "textResult";
            textResult.Size = new Size(755, 131);
            textResult.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.White;
            label3.Location = new Point(33, 247);
            label3.Name = "label3";
            label3.Size = new Size(177, 20);
            label3.TabIndex = 5;
            label3.Text = "Результат хэширования:";
            label3.Click += label3_Click;
            // 
            // buttonHashing
            // 
            buttonHashing.Location = new Point(500, 133);
            buttonHashing.Name = "buttonHashing";
            buttonHashing.Size = new Size(140, 54);
            buttonHashing.TabIndex = 6;
            buttonHashing.Text = "Вычислить хэш";
            buttonHashing.UseVisualStyleBackColor = true;
            buttonHashing.Click += buttonHashing_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonHashing);
            Controls.Add(label3);
            Controls.Add(textResult);
            Controls.Add(textFoHash);
            Controls.Add(label2);
            Controls.Add(listOfSizes);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Калькулятор";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox listOfSizes;
        private Label label2;
        private TextBox textFoHash;
        private TextBox textResult;
        private Label label3;
        private Button buttonHashing;
    }
}