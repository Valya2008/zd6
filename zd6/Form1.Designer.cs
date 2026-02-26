namespace zd6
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
            this.btnCountDuplicates = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listBoxResults = new System.Windows.Forms.ListBox();
            this.textBoxInput = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnCountDuplicates
            // 
            this.btnCountDuplicates.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.btnCountDuplicates.Location = new System.Drawing.Point(25, 76);
            this.btnCountDuplicates.Name = "btnCountDuplicates";
            this.btnCountDuplicates.Size = new System.Drawing.Size(295, 33);
            this.btnCountDuplicates.TabIndex = 0;
            this.btnCountDuplicates.Text = "Подсчитать дубликаты";
            this.btnCountDuplicates.UseVisualStyleBackColor = false;
            this.btnCountDuplicates.Click += new System.EventHandler(this.btnCountDuplicates_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.ForeColor = System.Drawing.Color.DarkOliveGreen;
            this.label1.Location = new System.Drawing.Point(22, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(122, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Введите 10 чисел";
            // 
            // listBoxResults
            // 
            this.listBoxResults.FormattingEnabled = true;
            this.listBoxResults.ItemHeight = 16;
            this.listBoxResults.Location = new System.Drawing.Point(25, 129);
            this.listBoxResults.Name = "listBoxResults";
            this.listBoxResults.Size = new System.Drawing.Size(295, 148);
            this.listBoxResults.TabIndex = 2;
            // 
            // textBoxInput
            // 
            this.textBoxInput.Location = new System.Drawing.Point(150, 37);
            this.textBoxInput.Name = "textBoxInput";
            this.textBoxInput.Size = new System.Drawing.Size(170, 22);
            this.textBoxInput.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::zd6.Properties.Resources.f24417e306275bfcbc04a1f432ee1997;
            this.ClientSize = new System.Drawing.Size(350, 289);
            this.Controls.Add(this.textBoxInput);
            this.Controls.Add(this.listBoxResults);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCountDuplicates);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCountDuplicates;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxResults;
        private System.Windows.Forms.TextBox textBoxInput;
    }
}

