namespace Avtokombinat.RoutesForms
{
    partial class RouteEditForm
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
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.dataGridViewPoints = new System.Windows.Forms.DataGridView();
            this.buttonAddPoint = new System.Windows.Forms.Button();
            this.buttonDeletePoint = new System.Windows.Forms.Button();
            this.buttonEditPoint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(25, 40);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(141, 16);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Название маршрута";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(172, 40);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(151, 22);
            this.textBoxName.TabIndex = 1;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(151, 343);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(96, 39);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(264, 343);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(87, 39);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // dataGridViewPoints
            // 
            this.dataGridViewPoints.AllowUserToAddRows = false;
            this.dataGridViewPoints.AllowUserToDeleteRows = false;
            this.dataGridViewPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPoints.Location = new System.Drawing.Point(28, 87);
            this.dataGridViewPoints.MultiSelect = false;
            this.dataGridViewPoints.Name = "dataGridViewPoints";
            this.dataGridViewPoints.RowHeadersWidth = 51;
            this.dataGridViewPoints.RowTemplate.Height = 24;
            this.dataGridViewPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPoints.Size = new System.Drawing.Size(295, 165);
            this.dataGridViewPoints.TabIndex = 4;
            // 
            // buttonAddPoint
            // 
            this.buttonAddPoint.Location = new System.Drawing.Point(137, 270);
            this.buttonAddPoint.Name = "buttonAddPoint";
            this.buttonAddPoint.Size = new System.Drawing.Size(110, 41);
            this.buttonAddPoint.TabIndex = 5;
            this.buttonAddPoint.Text = "Добавить остановку";
            this.buttonAddPoint.UseVisualStyleBackColor = true;
            this.buttonAddPoint.Click += new System.EventHandler(this.buttonAddPoint_Click);
            // 
            // buttonDeletePoint
            // 
            this.buttonDeletePoint.Location = new System.Drawing.Point(369, 270);
            this.buttonDeletePoint.Name = "buttonDeletePoint";
            this.buttonDeletePoint.Size = new System.Drawing.Size(95, 41);
            this.buttonDeletePoint.TabIndex = 6;
            this.buttonDeletePoint.Text = "Удалить остановку";
            this.buttonDeletePoint.UseVisualStyleBackColor = true;
            this.buttonDeletePoint.Click += new System.EventHandler(this.buttonDeletePoint_Click);
            // 
            // buttonEditPoint
            // 
            this.buttonEditPoint.Location = new System.Drawing.Point(253, 270);
            this.buttonEditPoint.Name = "buttonEditPoint";
            this.buttonEditPoint.Size = new System.Drawing.Size(110, 41);
            this.buttonEditPoint.TabIndex = 7;
            this.buttonEditPoint.Text = "Изменить остановку";
            this.buttonEditPoint.UseVisualStyleBackColor = true;
            this.buttonEditPoint.Click += new System.EventHandler(this.buttonEditPoint_Click);
            // 
            // RouteEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(676, 450);
            this.Controls.Add(this.buttonEditPoint);
            this.Controls.Add(this.buttonDeletePoint);
            this.Controls.Add(this.buttonAddPoint);
            this.Controls.Add(this.dataGridViewPoints);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Name = "RouteEditForm";
            this.Text = "RouteEditForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.DataGridView dataGridViewPoints;
        private System.Windows.Forms.Button buttonAddPoint;
        private System.Windows.Forms.Button buttonDeletePoint;
        private System.Windows.Forms.Button buttonEditPoint;
    }
}