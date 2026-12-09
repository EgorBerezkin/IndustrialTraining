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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RouteEditForm));
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.dataGridViewPoints = new System.Windows.Forms.DataGridView();
            this.buttonAddPoint = new System.Windows.Forms.Button();
            this.buttonDeletePoint = new System.Windows.Forms.Button();
            this.buttonEditPoint = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelPolosa = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(15, 72);
            this.labelName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(197, 29);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Название маршрута:";
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(184, 69);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(488, 34);
            this.textBoxName.TabIndex = 1;
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(240, 484);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(212, 52);
            this.buttonSave.TabIndex = 2;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(460, 484);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(212, 52);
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
            this.dataGridViewPoints.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.dataGridViewPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPoints.Location = new System.Drawing.Point(20, 175);
            this.dataGridViewPoints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dataGridViewPoints.MultiSelect = false;
            this.dataGridViewPoints.Name = "dataGridViewPoints";
            this.dataGridViewPoints.RowHeadersWidth = 51;
            this.dataGridViewPoints.RowTemplate.Height = 24;
            this.dataGridViewPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPoints.Size = new System.Drawing.Size(652, 299);
            this.dataGridViewPoints.TabIndex = 4;
            // 
            // buttonAddPoint
            // 
            this.buttonAddPoint.Location = new System.Drawing.Point(20, 113);
            this.buttonAddPoint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonAddPoint.Name = "buttonAddPoint";
            this.buttonAddPoint.Size = new System.Drawing.Size(212, 52);
            this.buttonAddPoint.TabIndex = 5;
            this.buttonAddPoint.Text = "Добавить остановку";
            this.buttonAddPoint.UseVisualStyleBackColor = true;
            this.buttonAddPoint.Click += new System.EventHandler(this.buttonAddPoint_Click);
            // 
            // buttonDeletePoint
            // 
            this.buttonDeletePoint.Location = new System.Drawing.Point(460, 113);
            this.buttonDeletePoint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonDeletePoint.Name = "buttonDeletePoint";
            this.buttonDeletePoint.Size = new System.Drawing.Size(212, 52);
            this.buttonDeletePoint.TabIndex = 6;
            this.buttonDeletePoint.Text = "Удалить остановку";
            this.buttonDeletePoint.UseVisualStyleBackColor = true;
            this.buttonDeletePoint.Click += new System.EventHandler(this.buttonDeletePoint_Click);
            // 
            // buttonEditPoint
            // 
            this.buttonEditPoint.Location = new System.Drawing.Point(240, 113);
            this.buttonEditPoint.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonEditPoint.Name = "buttonEditPoint";
            this.buttonEditPoint.Size = new System.Drawing.Size(212, 52);
            this.buttonEditPoint.TabIndex = 7;
            this.buttonEditPoint.Text = "Изменить остановку";
            this.buttonEditPoint.UseVisualStyleBackColor = true;
            this.buttonEditPoint.Click += new System.EventHandler(this.buttonEditPoint_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Franklin Gothic Heavy", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(13, 9);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(175, 38);
            this.labelTitle.TabIndex = 8;
            this.labelTitle.Text = "Маршруты";
            // 
            // labelPolosa
            // 
            this.labelPolosa.AutoSize = true;
            this.labelPolosa.Font = new System.Drawing.Font("Franklin Gothic Heavy", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPolosa.Location = new System.Drawing.Point(13, 34);
            this.labelPolosa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPolosa.Name = "labelPolosa";
            this.labelPolosa.Size = new System.Drawing.Size(769, 38);
            this.labelPolosa.TabIndex = 9;
            this.labelPolosa.Text = "---------------------------------------------------------------------------------" +
    "-------------";
            // 
            // RouteEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(691, 552);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonEditPoint);
            this.Controls.Add(this.buttonDeletePoint);
            this.Controls.Add(this.buttonAddPoint);
            this.Controls.Add(this.dataGridViewPoints);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this.labelPolosa);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "RouteEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "МУП \"Автокомбинат\"";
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
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelPolosa;
    }
}