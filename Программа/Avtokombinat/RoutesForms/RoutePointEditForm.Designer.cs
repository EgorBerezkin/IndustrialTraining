namespace Avtokombinat.RoutesForms
{
    partial class RoutePointEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RoutePointEditForm));
            this.labelCity = new System.Windows.Forms.Label();
            this.labelPointName = new System.Windows.Forms.Label();
            this.labelPointType = new System.Windows.Forms.Label();
            this.textBoxCity = new System.Windows.Forms.TextBox();
            this.textBoxPointName = new System.Windows.Forms.TextBox();
            this.comboBoxPointType = new System.Windows.Forms.ComboBox();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelPolosa = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Location = new System.Drawing.Point(15, 72);
            this.labelCity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelCity.Name = "labelCity";
            this.labelCity.Size = new System.Drawing.Size(170, 29);
            this.labelCity.TabIndex = 0;
            this.labelCity.Text = "Название города:";
            // 
            // labelPointName
            // 
            this.labelPointName.AutoSize = true;
            this.labelPointName.Location = new System.Drawing.Point(15, 118);
            this.labelPointName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPointName.Name = "labelPointName";
            this.labelPointName.Size = new System.Drawing.Size(201, 29);
            this.labelPointName.TabIndex = 1;
            this.labelPointName.Text = "Название остановки:";
            // 
            // labelPointType
            // 
            this.labelPointType.AutoSize = true;
            this.labelPointType.Location = new System.Drawing.Point(15, 163);
            this.labelPointType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPointType.Name = "labelPointType";
            this.labelPointType.Size = new System.Drawing.Size(101, 29);
            this.labelPointType.TabIndex = 2;
            this.labelPointType.Text = "Тип точки:";
            // 
            // textBoxCity
            // 
            this.textBoxCity.Location = new System.Drawing.Point(179, 72);
            this.textBoxCity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxCity.Name = "textBoxCity";
            this.textBoxCity.Size = new System.Drawing.Size(264, 34);
            this.textBoxCity.TabIndex = 3;
            // 
            // textBoxPointName
            // 
            this.textBoxPointName.Location = new System.Drawing.Point(179, 118);
            this.textBoxPointName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.textBoxPointName.Name = "textBoxPointName";
            this.textBoxPointName.Size = new System.Drawing.Size(264, 34);
            this.textBoxPointName.TabIndex = 4;
            // 
            // comboBoxPointType
            // 
            this.comboBoxPointType.FormattingEnabled = true;
            this.comboBoxPointType.Location = new System.Drawing.Point(179, 162);
            this.comboBoxPointType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBoxPointType.Name = "comboBoxPointType";
            this.comboBoxPointType.Size = new System.Drawing.Size(264, 37);
            this.comboBoxPointType.TabIndex = 5;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(315, 215);
            this.buttonCancel.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(128, 42);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(179, 215);
            this.buttonSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(128, 42);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Franklin Gothic Heavy", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(13, 9);
            this.labelTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(171, 38);
            this.labelTitle.TabIndex = 8;
            this.labelTitle.Text = "Остановка";
            // 
            // labelPolosa
            // 
            this.labelPolosa.AutoSize = true;
            this.labelPolosa.Font = new System.Drawing.Font("Franklin Gothic Heavy", 18F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPolosa.Location = new System.Drawing.Point(13, 34);
            this.labelPolosa.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPolosa.Name = "labelPolosa";
            this.labelPolosa.Size = new System.Drawing.Size(505, 38);
            this.labelPolosa.TabIndex = 9;
            this.labelPolosa.Text = "-------------------------------------------------------------";
            // 
            // RoutePointEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(456, 271);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.comboBoxPointType);
            this.Controls.Add(this.textBoxPointName);
            this.Controls.Add(this.textBoxCity);
            this.Controls.Add(this.labelPointType);
            this.Controls.Add(this.labelPointName);
            this.Controls.Add(this.labelCity);
            this.Controls.Add(this.labelPolosa);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "RoutePointEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "МУП \"Автокомбинат\"";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCity;
        private System.Windows.Forms.Label labelPointName;
        private System.Windows.Forms.Label labelPointType;
        private System.Windows.Forms.TextBox textBoxCity;
        private System.Windows.Forms.TextBox textBoxPointName;
        private System.Windows.Forms.ComboBox comboBoxPointType;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelPolosa;
    }
}