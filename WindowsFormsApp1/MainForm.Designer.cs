namespace WindowsFormsApp1
{
    partial class MainForm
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
            this.pictureBoxPlot = new System.Windows.Forms.PictureBox();
            this.txtExpression = new System.Windows.Forms.TextBox();
            this.btnPlot = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.chkGrid = new System.Windows.Forms.CheckBox();
            this.chkAxes = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlot)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBoxPlot
            // 
            this.pictureBoxPlot.BackColor = System.Drawing.Color.White;
            this.pictureBoxPlot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPlot.Location = new System.Drawing.Point(0, 34);
            this.pictureBoxPlot.Name = "pictureBoxPlot";
            this.pictureBoxPlot.Size = new System.Drawing.Size(986, 592);
            this.pictureBoxPlot.TabIndex = 0;
            this.pictureBoxPlot.TabStop = false;
            // 
            // txtExpression
            // 
            this.txtExpression.Location = new System.Drawing.Point(0, 7);
            this.txtExpression.Name = "txtExpression";
            this.txtExpression.Size = new System.Drawing.Size(164, 20);
            this.txtExpression.TabIndex = 1;
            this.txtExpression.Text = "1/x";
            this.txtExpression.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnPlot
            // 
            this.btnPlot.Location = new System.Drawing.Point(170, 7);
            this.btnPlot.Name = "btnPlot";
            this.btnPlot.Size = new System.Drawing.Size(75, 23);
            this.btnPlot.TabIndex = 2;
            this.btnPlot.Text = "Построить";
            this.btnPlot.UseVisualStyleBackColor = true;
            this.btnPlot.Click += new System.EventHandler(this.btnPlot_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(252, 7);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // chkGrid
            // 
            this.chkGrid.AutoSize = true;
            this.chkGrid.Location = new System.Drawing.Point(333, 11);
            this.chkGrid.Name = "chkGrid";
            this.chkGrid.Size = new System.Drawing.Size(56, 17);
            this.chkGrid.TabIndex = 4;
            this.chkGrid.Text = "Сетка";
            this.chkGrid.UseVisualStyleBackColor = true;
            // 
            // chkAxes
            // 
            this.chkAxes.AutoSize = true;
            this.chkAxes.Location = new System.Drawing.Point(395, 11);
            this.chkAxes.Name = "chkAxes";
            this.chkAxes.Size = new System.Drawing.Size(46, 17);
            this.chkAxes.TabIndex = 5;
            this.chkAxes.Text = "Оси";
            this.chkAxes.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(982, 623);
            this.Controls.Add(this.chkAxes);
            this.Controls.Add(this.chkGrid);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnPlot);
            this.Controls.Add(this.txtExpression);
            this.Controls.Add(this.pictureBoxPlot);
            this.Name = "MainForm";
            this.Text = "Рисование функций";
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPlot)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxPlot;
        private System.Windows.Forms.TextBox txtExpression;
        private System.Windows.Forms.Button btnPlot;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkGrid;
        private System.Windows.Forms.CheckBox chkAxes;
    }
}

