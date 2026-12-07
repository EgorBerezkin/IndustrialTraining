namespace Avtokombinat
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
            this.panelMenu = new System.Windows.Forms.Panel();
            this.buttonSchedule = new System.Windows.Forms.Button();
            this.buttonShifts = new System.Windows.Forms.Button();
            this.buttonVehicles = new System.Windows.Forms.Button();
            this.buttonDrivers = new System.Windows.Forms.Button();
            this.buttonHome = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.buttonRoutes = new System.Windows.Forms.Button();
            this.panelMenu.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panelMenu.Controls.Add(this.buttonRoutes);
            this.panelMenu.Controls.Add(this.buttonSchedule);
            this.panelMenu.Controls.Add(this.buttonShifts);
            this.panelMenu.Controls.Add(this.buttonVehicles);
            this.panelMenu.Controls.Add(this.buttonDrivers);
            this.panelMenu.Controls.Add(this.buttonHome);
            this.panelMenu.Location = new System.Drawing.Point(13, 69);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(203, 443);
            this.panelMenu.TabIndex = 0;
            // 
            // buttonSchedule
            // 
            this.buttonSchedule.Location = new System.Drawing.Point(14, 369);
            this.buttonSchedule.Name = "buttonSchedule";
            this.buttonSchedule.Size = new System.Drawing.Size(167, 59);
            this.buttonSchedule.TabIndex = 4;
            this.buttonSchedule.Text = "График работы";
            this.buttonSchedule.UseVisualStyleBackColor = true;
            // 
            // buttonShifts
            // 
            this.buttonShifts.Location = new System.Drawing.Point(14, 304);
            this.buttonShifts.Name = "buttonShifts";
            this.buttonShifts.Size = new System.Drawing.Size(167, 59);
            this.buttonShifts.TabIndex = 3;
            this.buttonShifts.Text = "Рабочие смены";
            this.buttonShifts.UseVisualStyleBackColor = true;
            // 
            // buttonVehicles
            // 
            this.buttonVehicles.Location = new System.Drawing.Point(14, 150);
            this.buttonVehicles.Name = "buttonVehicles";
            this.buttonVehicles.Size = new System.Drawing.Size(167, 59);
            this.buttonVehicles.TabIndex = 2;
            this.buttonVehicles.Text = "Автомобили";
            this.buttonVehicles.UseVisualStyleBackColor = true;
            // 
            // buttonDrivers
            // 
            this.buttonDrivers.Location = new System.Drawing.Point(14, 85);
            this.buttonDrivers.Name = "buttonDrivers";
            this.buttonDrivers.Size = new System.Drawing.Size(167, 59);
            this.buttonDrivers.TabIndex = 1;
            this.buttonDrivers.Text = "Водители";
            this.buttonDrivers.UseVisualStyleBackColor = true;
            // 
            // buttonHome
            // 
            this.buttonHome.Location = new System.Drawing.Point(14, 20);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(167, 59);
            this.buttonHome.TabIndex = 0;
            this.buttonHome.Text = "Главная";
            this.buttonHome.UseVisualStyleBackColor = true;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.panelContent.Controls.Add(this.labelDescription);
            this.panelContent.Controls.Add(this.labelWelcome);
            this.panelContent.Location = new System.Drawing.Point(232, 69);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(811, 443);
            this.panelContent.TabIndex = 1;
            // 
            // labelDescription
            // 
            this.labelDescription.Location = new System.Drawing.Point(94, 209);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(316, 59);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "Программа автоматизации составления графика работы водителей";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelWelcome
            // 
            this.labelWelcome.Location = new System.Drawing.Point(112, 171);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(270, 38);
            this.labelWelcome.TabIndex = 0;
            this.labelWelcome.Text = "Добро пожаловать в Автокомбинат!";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonRoutes
            // 
            this.buttonRoutes.Location = new System.Drawing.Point(14, 215);
            this.buttonRoutes.Name = "buttonRoutes";
            this.buttonRoutes.Size = new System.Drawing.Size(167, 59);
            this.buttonRoutes.TabIndex = 5;
            this.buttonRoutes.Text = "Маршруты";
            this.buttonRoutes.UseVisualStyleBackColor = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1078, 565);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelMenu);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.panelMenu.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button buttonVehicles;
        private System.Windows.Forms.Button buttonDrivers;
        private System.Windows.Forms.Button buttonHome;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Button buttonSchedule;
        private System.Windows.Forms.Button buttonShifts;
        private System.Windows.Forms.Label labelDescription;
        private System.Windows.Forms.Label labelWelcome;
        private System.Windows.Forms.Button buttonRoutes;
    }
}

