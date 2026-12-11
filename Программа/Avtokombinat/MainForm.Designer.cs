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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.panelMenu = new System.Windows.Forms.Panel();
            this.buttonSchedule = new System.Windows.Forms.Button();
            this.buttonHome = new System.Windows.Forms.Button();
            this.buttonShifts = new System.Windows.Forms.Button();
            this.buttonRoutes = new System.Windows.Forms.Button();
            this.buttonDrivers = new System.Windows.Forms.Button();
            this.buttonVehicles = new System.Windows.Forms.Button();
            this.panelContent = new System.Windows.Forms.Panel();
            this.labelDescription = new System.Windows.Forms.Label();
            this.labelDescription1 = new System.Windows.Forms.Label();
            this.labelWelcome = new System.Windows.Forms.Label();
            this.labelDescription2 = new System.Windows.Forms.Label();
            this.labelDescription3 = new System.Windows.Forms.Label();
            this.panelTitle = new System.Windows.Forms.Panel();
            this.pictureBoxTitle = new System.Windows.Forms.PictureBox();
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelTitleOpisanie = new System.Windows.Forms.Label();
            this.panelMenu.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTitle)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.panelMenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.panelMenu.Controls.Add(this.buttonSchedule);
            this.panelMenu.Controls.Add(this.buttonHome);
            this.panelMenu.Controls.Add(this.buttonShifts);
            this.panelMenu.Controls.Add(this.buttonRoutes);
            this.panelMenu.Controls.Add(this.buttonDrivers);
            this.panelMenu.Controls.Add(this.buttonVehicles);
            this.panelMenu.Location = new System.Drawing.Point(-4, 0);
            this.panelMenu.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(219, 975);
            this.panelMenu.TabIndex = 0;
            // 
            // buttonSchedule
            // 
            this.buttonSchedule.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSchedule.Location = new System.Drawing.Point(16, 626);
            this.buttonSchedule.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonSchedule.Name = "buttonSchedule";
            this.buttonSchedule.Size = new System.Drawing.Size(189, 86);
            this.buttonSchedule.TabIndex = 4;
            this.buttonSchedule.Text = "График работы";
            this.buttonSchedule.UseVisualStyleBackColor = true;
            // 
            // buttonHome
            // 
            this.buttonHome.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonHome.Location = new System.Drawing.Point(16, 156);
            this.buttonHome.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonHome.Name = "buttonHome";
            this.buttonHome.Size = new System.Drawing.Size(189, 86);
            this.buttonHome.TabIndex = 0;
            this.buttonHome.Text = "Главная";
            this.buttonHome.UseVisualStyleBackColor = true;
            // 
            // buttonShifts
            // 
            this.buttonShifts.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonShifts.Location = new System.Drawing.Point(16, 532);
            this.buttonShifts.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonShifts.Name = "buttonShifts";
            this.buttonShifts.Size = new System.Drawing.Size(189, 86);
            this.buttonShifts.TabIndex = 3;
            this.buttonShifts.Text = "Рабочие смены";
            this.buttonShifts.UseVisualStyleBackColor = true;
            // 
            // buttonRoutes
            // 
            this.buttonRoutes.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonRoutes.Location = new System.Drawing.Point(16, 438);
            this.buttonRoutes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonRoutes.Name = "buttonRoutes";
            this.buttonRoutes.Size = new System.Drawing.Size(189, 86);
            this.buttonRoutes.TabIndex = 5;
            this.buttonRoutes.Text = "Маршруты";
            this.buttonRoutes.UseVisualStyleBackColor = true;
            // 
            // buttonDrivers
            // 
            this.buttonDrivers.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDrivers.Location = new System.Drawing.Point(16, 250);
            this.buttonDrivers.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonDrivers.Name = "buttonDrivers";
            this.buttonDrivers.Size = new System.Drawing.Size(189, 86);
            this.buttonDrivers.TabIndex = 1;
            this.buttonDrivers.Text = "Водители";
            this.buttonDrivers.UseVisualStyleBackColor = true;
            // 
            // buttonVehicles
            // 
            this.buttonVehicles.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonVehicles.Location = new System.Drawing.Point(16, 344);
            this.buttonVehicles.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonVehicles.Name = "buttonVehicles";
            this.buttonVehicles.Size = new System.Drawing.Size(189, 86);
            this.buttonVehicles.TabIndex = 2;
            this.buttonVehicles.Text = "Автотранспорт";
            this.buttonVehicles.UseVisualStyleBackColor = true;
            // 
            // panelContent
            // 
            this.panelContent.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelContent.BackColor = System.Drawing.Color.FloralWhite;
            this.panelContent.Controls.Add(this.labelDescription);
            this.panelContent.Controls.Add(this.labelDescription1);
            this.panelContent.Controls.Add(this.labelWelcome);
            this.panelContent.Controls.Add(this.labelDescription2);
            this.panelContent.Controls.Add(this.labelDescription3);
            this.panelContent.Location = new System.Drawing.Point(207, 138);
            this.panelContent.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1244, 833);
            this.panelContent.TabIndex = 1;
            // 
            // labelDescription
            // 
            this.labelDescription.Location = new System.Drawing.Point(334, 261);
            this.labelDescription.Name = "labelDescription";
            this.labelDescription.Size = new System.Drawing.Size(689, 62);
            this.labelDescription.TabIndex = 1;
            this.labelDescription.Text = "Перевозка пассажиров автобусами малой, средней и большой вместимости (транспортом" +
    " общего пользования) по городским,  пригородным  маршрутам. ";
            this.labelDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDescription1
            // 
            this.labelDescription1.Location = new System.Drawing.Point(334, 303);
            this.labelDescription1.Name = "labelDescription1";
            this.labelDescription1.Size = new System.Drawing.Size(689, 74);
            this.labelDescription1.TabIndex = 2;
            this.labelDescription1.Text = resources.GetString("labelDescription1.Text");
            this.labelDescription1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelWelcome
            // 
            this.labelWelcome.Font = new System.Drawing.Font("Franklin Gothic Heavy", 25.8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelWelcome.Location = new System.Drawing.Point(329, 159);
            this.labelWelcome.Name = "labelWelcome";
            this.labelWelcome.Size = new System.Drawing.Size(699, 102);
            this.labelWelcome.TabIndex = 0;
            this.labelWelcome.Text = "Добро пожаловать в Автокомбинат!";
            this.labelWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDescription2
            // 
            this.labelDescription2.Location = new System.Drawing.Point(334, 368);
            this.labelDescription2.Name = "labelDescription2";
            this.labelDescription2.Size = new System.Drawing.Size(689, 54);
            this.labelDescription2.TabIndex = 3;
            this.labelDescription2.Text = "Рекламная деятельность (предоставление бортов автобуса под наклейку рекламы заказ" +
    "чика, рекламные баннеры в салоне автобуса)";
            this.labelDescription2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelDescription3
            // 
            this.labelDescription3.Location = new System.Drawing.Point(339, 413);
            this.labelDescription3.Name = "labelDescription3";
            this.labelDescription3.Size = new System.Drawing.Size(689, 31);
            this.labelDescription3.TabIndex = 4;
            this.labelDescription3.Text = "Услуги по предрейсовому и послерейсовому медицинскому осмотру. ";
            this.labelDescription3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelTitle
            // 
            this.panelTitle.BackColor = System.Drawing.Color.LightSlateGray;
            this.panelTitle.Controls.Add(this.pictureBoxTitle);
            this.panelTitle.Controls.Add(this.labelTitle);
            this.panelTitle.Controls.Add(this.labelTitleOpisanie);
            this.panelTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitle.Location = new System.Drawing.Point(0, 0);
            this.panelTitle.Name = "panelTitle";
            this.panelTitle.Size = new System.Drawing.Size(1451, 139);
            this.panelTitle.TabIndex = 2;
            // 
            // pictureBoxTitle
            // 
            this.pictureBoxTitle.Image = global::Avtokombinat.Properties.Resources.avtobus;
            this.pictureBoxTitle.Location = new System.Drawing.Point(4, 3);
            this.pictureBoxTitle.Name = "pictureBoxTitle";
            this.pictureBoxTitle.Size = new System.Drawing.Size(212, 136);
            this.pictureBoxTitle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxTitle.TabIndex = 1;
            this.pictureBoxTitle.TabStop = false;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Franklin Gothic Heavy", 28.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(218, 24);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(497, 54);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "МУП \"Автокомбинат\"";
            // 
            // labelTitleOpisanie
            // 
            this.labelTitleOpisanie.AutoSize = true;
            this.labelTitleOpisanie.Font = new System.Drawing.Font("Franklin Gothic Heavy", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitleOpisanie.Location = new System.Drawing.Point(384, 67);
            this.labelTitleOpisanie.Name = "labelTitleOpisanie";
            this.labelTitleOpisanie.Size = new System.Drawing.Size(143, 47);
            this.labelTitleOpisanie.TabIndex = 2;
            this.labelTitleOpisanie.Text = "(ПАТП)";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1451, 971);
            this.Controls.Add(this.panelTitle);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.panelContent);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "MainForm";
            this.Text = "МУП \"Автокомбинат\"";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelMenu.ResumeLayout(false);
            this.panelContent.ResumeLayout(false);
            this.panelTitle.ResumeLayout(false);
            this.panelTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxTitle)).EndInit();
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
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.PictureBox pictureBoxTitle;
        private System.Windows.Forms.Label labelTitleOpisanie;
        private System.Windows.Forms.Label labelDescription2;
        private System.Windows.Forms.Label labelDescription1;
        private System.Windows.Forms.Label labelDescription3;
    }
}

