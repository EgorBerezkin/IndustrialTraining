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
            this.labelRoutes = new System.Windows.Forms.Label();
            this.dataGridViewRoutes = new System.Windows.Forms.DataGridView();
            this.buttonAddRoute = new System.Windows.Forms.Button();
            this.buttonEditRoute = new System.Windows.Forms.Button();
            this.buttonDeleteRoute = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewPoints = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoutes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).BeginInit();
            this.SuspendLayout();
            // 
            // labelRoutes
            // 
            this.labelRoutes.AutoSize = true;
            this.labelRoutes.Location = new System.Drawing.Point(34, 32);
            this.labelRoutes.Name = "labelRoutes";
            this.labelRoutes.Size = new System.Drawing.Size(75, 16);
            this.labelRoutes.TabIndex = 0;
            this.labelRoutes.Text = "Маршруты";
            // 
            // dataGridViewRoutes
            // 
            this.dataGridViewRoutes.AllowUserToAddRows = false;
            this.dataGridViewRoutes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRoutes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRoutes.Location = new System.Drawing.Point(37, 72);
            this.dataGridViewRoutes.MultiSelect = false;
            this.dataGridViewRoutes.Name = "dataGridViewRoutes";
            this.dataGridViewRoutes.ReadOnly = true;
            this.dataGridViewRoutes.RowHeadersWidth = 51;
            this.dataGridViewRoutes.RowTemplate.Height = 24;
            this.dataGridViewRoutes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRoutes.Size = new System.Drawing.Size(322, 219);
            this.dataGridViewRoutes.TabIndex = 1;
            this.dataGridViewRoutes.SelectionChanged += new System.EventHandler(this.dataGridViewRoutes_SelectionChanged);
            // 
            // buttonAddRoute
            // 
            this.buttonAddRoute.Location = new System.Drawing.Point(27, 315);
            this.buttonAddRoute.Name = "buttonAddRoute";
            this.buttonAddRoute.Size = new System.Drawing.Size(99, 46);
            this.buttonAddRoute.TabIndex = 2;
            this.buttonAddRoute.Text = "Добавить";
            this.buttonAddRoute.UseVisualStyleBackColor = true;
            this.buttonAddRoute.Click += new System.EventHandler(this.buttonAddRoute_Click);
            // 
            // buttonEditRoute
            // 
            this.buttonEditRoute.Location = new System.Drawing.Point(148, 315);
            this.buttonEditRoute.Name = "buttonEditRoute";
            this.buttonEditRoute.Size = new System.Drawing.Size(99, 46);
            this.buttonEditRoute.TabIndex = 3;
            this.buttonEditRoute.Text = "Изменить";
            this.buttonEditRoute.UseVisualStyleBackColor = true;
            this.buttonEditRoute.Click += new System.EventHandler(this.buttonEditRoute_Click);
            // 
            // buttonDeleteRoute
            // 
            this.buttonDeleteRoute.Location = new System.Drawing.Point(263, 315);
            this.buttonDeleteRoute.Name = "buttonDeleteRoute";
            this.buttonDeleteRoute.Size = new System.Drawing.Size(99, 46);
            this.buttonDeleteRoute.TabIndex = 4;
            this.buttonDeleteRoute.Text = "Удалить";
            this.buttonDeleteRoute.UseVisualStyleBackColor = true;
            this.buttonDeleteRoute.Click += new System.EventHandler(this.buttonDeleteRoute_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(403, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(146, 16);
            this.label1.TabIndex = 5;
            this.label1.Text = "Остановки маршрута";
            // 
            // dataGridViewPoints
            // 
            this.dataGridViewPoints.AllowUserToAddRows = false;
            this.dataGridViewPoints.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewPoints.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPoints.Location = new System.Drawing.Point(386, 72);
            this.dataGridViewPoints.MultiSelect = false;
            this.dataGridViewPoints.Name = "dataGridViewPoints";
            this.dataGridViewPoints.ReadOnly = true;
            this.dataGridViewPoints.RowHeadersWidth = 51;
            this.dataGridViewPoints.RowTemplate.Height = 24;
            this.dataGridViewPoints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewPoints.Size = new System.Drawing.Size(322, 219);
            this.dataGridViewPoints.TabIndex = 6;
            // 
            // RouteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(781, 373);
            this.Controls.Add(this.dataGridViewPoints);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonDeleteRoute);
            this.Controls.Add(this.buttonEditRoute);
            this.Controls.Add(this.buttonAddRoute);
            this.Controls.Add(this.dataGridViewRoutes);
            this.Controls.Add(this.labelRoutes);
            this.Name = "RouteForm";
            this.Text = "RouteForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRoutes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPoints)).EndInit();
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
    }
}