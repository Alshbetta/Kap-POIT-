namespace Лаба_5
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
            buttonChooseNum = new Button();
            buttonChooseTime = new Button();
            buttonTimeTask = new Button();
            buttonStart = new Button();
            buttonStop = new Button();
            buttonAddTask = new Button();
            trackBar1 = new TrackBar();
            label1 = new Label();
            buttonNum = new Button();
            textTime = new TextBox();
            buttonTime = new Button();
            comboBox = new ComboBox();
            textTimeTask = new TextBox();
            buttonTimeOk = new Button();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            SuspendLayout();
            // 
            // buttonChooseNum
            // 
            buttonChooseNum.BackColor = Color.LightBlue;
            buttonChooseNum.FlatStyle = FlatStyle.Popup;
            buttonChooseNum.Location = new Point(587, 39);
            buttonChooseNum.Name = "buttonChooseNum";
            buttonChooseNum.Size = new Size(181, 59);
            buttonChooseNum.TabIndex = 0;
            buttonChooseNum.Text = "Выбрать количества заданий в очереди\r\n";
            buttonChooseNum.UseVisualStyleBackColor = false;
            buttonChooseNum.Click += button1_Click;
            // 
            // buttonChooseTime
            // 
            buttonChooseTime.BackColor = Color.LightBlue;
            buttonChooseTime.FlatStyle = FlatStyle.Popup;
            buttonChooseTime.Location = new Point(587, 104);
            buttonChooseTime.Name = "buttonChooseTime";
            buttonChooseTime.Size = new Size(181, 63);
            buttonChooseTime.TabIndex = 1;
            buttonChooseTime.Text = "Выбрать размера кванта времени";
            buttonChooseTime.UseVisualStyleBackColor = false;
            buttonChooseTime.Click += button2_Click;
            // 
            // buttonTimeTask
            // 
            buttonTimeTask.BackColor = Color.LightBlue;
            buttonTimeTask.FlatStyle = FlatStyle.Popup;
            buttonTimeTask.Location = new Point(587, 173);
            buttonTimeTask.Name = "buttonTimeTask";
            buttonTimeTask.Size = new Size(181, 73);
            buttonTimeTask.TabIndex = 2;
            buttonTimeTask.Text = "Назначить времени выполнения для задания\r\n\r\n";
            buttonTimeTask.UseVisualStyleBackColor = false;
            buttonTimeTask.Click += button3_Click;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.Lime;
            buttonStart.FlatStyle = FlatStyle.Popup;
            buttonStart.Location = new Point(587, 320);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(81, 45);
            buttonStart.TabIndex = 3;
            buttonStart.Text = "Старт";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += buttonStart_Click;
            // 
            // buttonStop
            // 
            buttonStop.BackColor = Color.Red;
            buttonStop.FlatStyle = FlatStyle.Popup;
            buttonStop.Location = new Point(689, 320);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(79, 45);
            buttonStop.TabIndex = 4;
            buttonStop.Text = "Стоп";
            buttonStop.UseVisualStyleBackColor = false;
            buttonStop.Click += button5_Click;
            // 
            // buttonAddTask
            // 
            buttonAddTask.BackColor = Color.LightBlue;
            buttonAddTask.FlatStyle = FlatStyle.Popup;
            buttonAddTask.Location = new Point(587, 252);
            buttonAddTask.Name = "buttonAddTask";
            buttonAddTask.Size = new Size(181, 62);
            buttonAddTask.TabIndex = 5;
            buttonAddTask.Text = "Добавить новое задание";
            buttonAddTask.UseVisualStyleBackColor = false;
            buttonAddTask.Click += buttonAddTask_Click;
            // 
            // trackBar1
            // 
            trackBar1.BackColor = SystemColors.ControlDark;
            trackBar1.Location = new Point(436, 39);
            trackBar1.Minimum = 2;
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(130, 56);
            trackBar1.TabIndex = 6;
            trackBar1.Value = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(436, 16);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 7;
            // 
            // buttonNum
            // 
            buttonNum.BackColor = Color.LightBlue;
            buttonNum.FlatStyle = FlatStyle.Popup;
            buttonNum.Location = new Point(390, 39);
            buttonNum.Name = "buttonNum";
            buttonNum.Size = new Size(40, 28);
            buttonNum.TabIndex = 8;
            buttonNum.Text = "Ок";
            buttonNum.UseVisualStyleBackColor = false;
            buttonNum.Click += button7_Click;
            // 
            // textTime
            // 
            textTime.Location = new Point(436, 122);
            textTime.Name = "textTime";
            textTime.Size = new Size(130, 27);
            textTime.TabIndex = 9;
            // 
            // buttonTime
            // 
            buttonTime.BackColor = Color.LightBlue;
            buttonTime.FlatStyle = FlatStyle.Popup;
            buttonTime.Location = new Point(390, 122);
            buttonTime.Name = "buttonTime";
            buttonTime.Size = new Size(40, 28);
            buttonTime.TabIndex = 10;
            buttonTime.Text = "Ок";
            buttonTime.UseVisualStyleBackColor = false;
            buttonTime.Click += buttonTime_Click;
            // 
            // comboBox
            // 
            comboBox.FormattingEnabled = true;
            comboBox.Location = new Point(425, 197);
            comboBox.Name = "comboBox";
            comboBox.Size = new Size(98, 28);
            comboBox.TabIndex = 11;
            comboBox.SelectedIndexChanged += comboBox_SelectedIndexChanged;
            // 
            // textTimeTask
            // 
            textTimeTask.Location = new Point(529, 197);
            textTimeTask.Name = "textTimeTask";
            textTimeTask.Size = new Size(37, 27);
            textTimeTask.TabIndex = 12;
            // 
            // buttonTimeOk
            // 
            buttonTimeOk.BackColor = Color.LightBlue;
            buttonTimeOk.FlatStyle = FlatStyle.Popup;
            buttonTimeOk.Location = new Point(379, 197);
            buttonTimeOk.Name = "buttonTimeOk";
            buttonTimeOk.Size = new Size(40, 28);
            buttonTimeOk.TabIndex = 13;
            buttonTimeOk.Text = "Ок";
            buttonTimeOk.UseVisualStyleBackColor = false;
            buttonTimeOk.Click += buttonTimeOk_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(800, 468);
            Controls.Add(buttonTimeOk);
            Controls.Add(textTimeTask);
            Controls.Add(comboBox);
            Controls.Add(buttonTime);
            Controls.Add(textTime);
            Controls.Add(buttonNum);
            Controls.Add(label1);
            Controls.Add(trackBar1);
            Controls.Add(buttonAddTask);
            Controls.Add(buttonStop);
            Controls.Add(buttonStart);
            Controls.Add(buttonTimeTask);
            Controls.Add(buttonChooseTime);
            Controls.Add(buttonChooseNum);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonChooseNum;
        private Button buttonChooseTime;
        private Button buttonTimeTask;
        private Button buttonStart;
        private Button buttonStop;
        private Button buttonAddTask;
        internal protected TrackBar trackBar1;
        private Label label1;
        private Button buttonNum;
        private TextBox textTime;
        private Button buttonTime;
        private ComboBox comboBox;
        private TextBox textTimeTask;
        private Button buttonTimeOk;
    }
}