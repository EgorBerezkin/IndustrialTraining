namespace Avtokombinat.RoutesForms
{
    partial class RouteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RouteForm));
            this.labelRoutes = new System.Windows.Forms.Label();
            this.dataGridViewRoutes = new System.Windows.Forms.DataGridView();
            this.buttonAddRoute = new System.Windows.Forms.Button();
            this.buttonEditRoute = new System.Windows.Forms.Button();
            this.buttonDeleteRoute = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewPoints = new System.Windows.Forms.DataGridView();
            this.labelPolosa = new System.Windows.Forms.Label();
            this.panelSearch = new System.Windows.Forms.Panel();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.labelSearch = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).BeginInit();
            this.panelSearch.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelRoutes
            // 
            this.labelRoutes.AutoSize = true;
            this.labelRoutes.Font = new System.Drawing.Font("Franklin Gothic Heavy", 25.8F, System.Drawing.FontStyle.Italic);
            this.labelRoutes.Location = new System.Drawing.Point(22, 19);
            this.labelRoutes.Name = "labelRoutes";
            this.labelRoutes.Size = new System.Drawing.Size(246, 50);
            this.labelRoutes.TabIndex = 0;
            this.labelRoutes.Text = "Маршруты";
            // 
            // dataGridViewRoutes
            // 
            this.dataGridViewRoutes.AllowUserToAddRows = false;
            this.dataGridViewRoutes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.dataGridViewRoutes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRoutes.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.dataGridViewRoutes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRoutes.Location = new System.Drawing.Point(31, 174);
            this.dataGridViewRoutes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewRoutes.MultiSelect = false;
            this.dataGridViewRoutes.Name = "dataGridViewRoutes";
            this.dataGridViewRoutes.ReadOnly = true;
            this.dataGridViewRoutes.RowHeadersWidth = 51;
            this.dataGridViewRoutes.RowTemplate.Height = 24;
            this.dataGridViewRoutes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRoutes.Size = new System.Drawing.Size(579, 599);
            this.dataGridViewRoutes.TabIndex = 1;
            this.dataGridViewRoutes.SelectionChanged += new System.EventHandler(this.dataGridViewRoutes_SelectionChanged);
            // 
            // buttonAddRoute
            // 
            this.buttonAddRoute.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.buttonAddRoute.Location = new System.Drawing.Point(31, 102);
            this.buttonAddRoute.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonAddRoute.Name = "buttonAddRoute";
            this.buttonAddRoute.Size = new System.Drawing.Size(189, 52);
            this.buttonAddRoute.TabIndex = 2;
            this.buttonAddRoute.Text = "Добавить";
            this.buttonAddRoute.UseVisualStyleBackColor = true;
            this.buttonAddRoute.Click += new System.EventHandler(this.buttonAddRoute_Click);
            // 
            // buttonEditRoute
            // 
            this.buttonEditRoute.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.buttonEditRoute.Location = new System.Drawing.Point(226, 102);
            this.buttonEditRoute.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonEditRoute.Name = "buttonEditRoute";
            this.buttonEditRoute.Size = new System.Drawing.Size(189, 52);
            this.buttonEditRoute.TabIndex = 3;
            this.buttonEditRoute.Text = "Изменить";
            this.buttonEditRoute.UseVisualStyleBackColor = true;
            this.buttonEditRoute.Click += new System.EventHandler(this.buttonEditRoute_Click);
            // 
            // buttonDeleteRoute
            // 
            this.buttonDeleteRoute.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.buttonDeleteRoute.Location = new System.Drawing.Point(421, 102);
            this.buttonDeleteRoute.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonDeleteRoute.Name = "buttonDeleteRoute";
            this.buttonDeleteRoute.Size = new System.Drawing.Size(189, 52);
            this.buttonDeleteRoute.TabIndex = 4;
            this.buttonDeleteRoute.Text = "Удалить";
            this.buttonDeleteRoute.UseVisualStyleBackColor = true;
            this.buttonDeleteRoute.Click += new System.EventHandler(this.buttonDeleteRoute_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Franklin Gothic Heavy", 25.8F, System.Drawing.FontStyle.Italic);
            this.label1.Location = new System.Drawing.Point(626, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(466, 50);
            this.label1.TabIndex = 5;
            this.label1.Text = "Остановки маршрута";
            // 
            // dataGridViewPoints
            // 
            this.dataGridViewPoints.AllowUserToAddRows = false;
            this.dataGridViewPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPoints.BackgroundColor = System.Drawing.Color.LightSlateGray;
            this.dataGridViewPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPoints.Location = new System.Drawing.Point(635, 174);
            this.dataGridViewPoints.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridViewPoints.MultiSelect = false;
            this.dataGridViewPoints.Name = "dataGridViewPoints";
            this.dataGridViewPoints.ReadOnly = true;
            this.dataGridViewPoints.RowHeadersWidth = 51;
            this.dataGridViewPoints.RowTemplate.Height = 24;
            this.dataGridViewPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPoints.Size = new System.Drawing.Size(579, 599);
            this.dataGridViewPoints.TabIndex = 6;
            // 
            // labelPolosa
            // 
            this.labelPolosa.AutoSize = true;
            this.labelPolosa.Font = new System.Drawing.Font("Franklin Gothic Heavy", 25.8F, System.Drawing.FontStyle.Italic);
            this.labelPolosa.Location = new System.Drawing.Point(12, 48);
            this.labelPolosa.Name = "labelPolosa";
            this.labelPolosa.Size = new System.Drawing.Size(1582, 50);
            this.labelPolosa.TabIndex = 11;
            this.labelPolosa.Text = "---------------------------------------------------------------------------------" +
    "-------------------------------------------------";
            // 
            // panelSearch
            // 
            this.panelSearch.BackColor = System.Drawing.Color.AntiqueWhite;
            this.panelSearch.Controls.Add(this.textBoxSearch);
            this.panelSearch.Controls.Add(this.labelSearch);
            this.panelSearch.Location = new System.Drawing.Point(632, 102);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(426, 52);
            this.panelSearch.TabIndex = 14;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.textBoxSearch.Location = new System.Drawing.Point(201, 9);
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(218, 34);
            this.textBoxSearch.TabIndex = 11;
            this.textBoxSearch.TextChanged += new System.EventHandler(this.textBoxSearch_TextChanged);
            // 
            // labelSearch
            // 
            this.labelSearch.AutoSize = true;
            this.labelSearch.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 13.8F);
            this.labelSearch.Location = new System.Drawing.Point(3, 12);
            this.labelSearch.Name = "labelSearch";
            this.labelSearch.Size = new System.Drawing.Size(238, 29);
            this.labelSearch.TabIndex = 0;
            this.labelSearch.Text = "Поиск по наименованию:";
            // 
            // RouteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(1226, 786);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.dataGridViewPoints);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonDeleteRoute);
            this.Controls.Add(this.buttonEditRoute);
            this.Controls.Add(this.buttonAddRoute);
            this.Controls.Add(this.dataGridViewRoutes);
            this.Controls.Add(this.labelRoutes);
            this.Controls.Add(this.labelPolosa);
            this.Font = new System.Drawing.Font("Franklin Gothic Medium Cond", 10.8F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "RouteForm";
            this.Text = "Вкладка \"Маршруты\"";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).EndInit();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelRoutes;
        private System.Windows.Forms.DataGridView dataGridViewRoutes;
        private System.Windows.Forms.Button buttonAddRoute;
        private System.Windows.Forms.Button buttonEditRoute;
        private System.Windows.Forms.Button buttonDeleteRoute;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridViewPoints;
        private System.Windows.Forms.Label labelPolosa;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Label labelSearch;
    }
}