namespace Lab9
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
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            radioButton3 = new RadioButton();
            checkBoxFile = new CheckBox();
            label1 = new Label();
            textBoxGrade = new TextBox();
            labelResult = new Label();
            buttonCheck = new Button();
            SuspendLayout();
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(219, 60);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(114, 24);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "Математика";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(219, 90);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(76, 24);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "Фізика";
            radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new Point(219, 120);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new Size(142, 24);
            radioButton3.TabIndex = 2;
            radioButton3.TabStop = true;
            radioButton3.Text = "Програмування";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // checkBoxFile
            // 
            checkBoxFile.AutoSize = true;
            checkBoxFile.Location = new Point(219, 150);
            checkBoxFile.Name = "checkBoxFile";
            checkBoxFile.Size = new Size(157, 24);
            checkBoxFile.TabIndex = 3;
            checkBoxFile.Text = "Зчитувати з файлу";
            checkBoxFile.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(219, 245);
            label1.Name = "label1";
            label1.Size = new Size(57, 20);
            label1.TabIndex = 4;
            label1.Text = "Оцінка";
            // 
            // textBoxGrade
            // 
            textBoxGrade.Location = new Point(219, 180);
            textBoxGrade.Name = "textBoxGrade";
            textBoxGrade.Size = new Size(125, 27);
            textBoxGrade.TabIndex = 5;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(282, 245);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(49, 20);
            labelResult.TabIndex = 6;
            labelResult.Text = "          ";
            // 
            // buttonCheck
            // 
            buttonCheck.Location = new Point(219, 213);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(104, 29);
            buttonCheck.TabIndex = 7;
            buttonCheck.Text = "Перевірити";
            buttonCheck.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonCheck);
            Controls.Add(labelResult);
            Controls.Add(textBoxGrade);
            Controls.Add(label1);
            Controls.Add(checkBoxFile);
            Controls.Add(radioButton3);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
            this.buttonCheck.Click += new System.EventHandler(this.buttonCheck_Click);
        }
        
        #endregion

        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton3;
        private CheckBox checkBoxFile;
        private Label label1;
        private TextBox textBoxGrade;
        private Label labelResult;
        private Button buttonCheck;
    }
}
