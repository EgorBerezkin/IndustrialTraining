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
            this.labelCity = new System.Windows.Forms.Label();
            this.labelPointName = new System.Windows.Forms.Label();
            this.labelPointType = new System.Windows.Forms.Label();
            this.textBoxCity = new System.Windows.Forms.TextBox();
            this.textBoxPointName = new System.Windows.Forms.TextBox();
            this.comboBoxPointType = new System.Windows.Forms.ComboBox();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelCity
            // 
            this.labelCity.AutoSize = true;
            this.labelCity.Location = new System.Drawing.Point(24, 33);
            this.labelCity.Name = "labelCity";
            this.labelCity.Size = new System.Drawing.Size(46, 16);
            this.labelCity.TabIndex = 0;
            this.labelCity.Text = "Город";
            // 
            // labelPointName
            // 
            this.labelPointName.AutoSize = true;
            this.labelPointName.Location = new System.Drawing.Point(24, 78);
            this.labelPointName.Name = "labelPointName";
            this.labelPointName.Size = new System.Drawing.Size(145, 16);
            this.labelPointName.TabIndex = 1;
            this.labelPointName.Text = "Название остановки";
            // 
            // labelPointType
            // 
            this.labelPointType.AutoSize = true;
            this.labelPointType.Location = new System.Drawing.Point(24, 124);
            this.labelPointType.Name = "labelPointType";
            this.labelPointType.Size = new System.Drawing.Size(73, 16);
            this.labelPointType.TabIndex = 2;
            this.labelPointType.Text = "Тип точки";
            // 
            // textBoxCity
            // 
            this.textBoxCity.Location = new System.Drawing.Point(172, 33);
            this.textBoxCity.Name = "textBoxCity";
            this.textBoxCity.Size = new System.Drawing.Size(172, 22);
            this.textBoxCity.TabIndex = 3;
            // 
            // textBoxPointName
            // 
            this.textBoxPointName.Location = new System.Drawing.Point(172, 78);
            this.textBoxPointName.Name = "textBoxPointName";
            this.textBoxPointName.Size = new System.Drawing.Size(172, 22);
            this.textBoxPointName.TabIndex = 4;
            // 
            // comboBoxPointType
            // 
            this.comboBoxPointType.FormattingEnabled = true;
            this.comboBoxPointType.Location = new System.Drawing.Point(172, 116);
            this.comboBoxPointType.Name = "comboBoxPointType";
            this.comboBoxPointType.Size = new System.Drawing.Size(172, 24);
            this.comboBoxPointType.TabIndex = 5;
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(247, 157);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(97, 31);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(134, 157);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(97, 31);
            this.buttonSave.TabIndex = 7;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // RoutePointEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(669, 450);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.comboBoxPointType);
            this.Controls.Add(this.textBoxPointName);
            this.Controls.Add(this.textBoxCity);
            this.Controls.Add(this.labelPointType);
            this.Controls.Add(this.labelPointName);
            this.Controls.Add(this.labelCity);
            this.Name = "RoutePointEditForm";
            this.Text = "RoutePointEditForm";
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
    }
}