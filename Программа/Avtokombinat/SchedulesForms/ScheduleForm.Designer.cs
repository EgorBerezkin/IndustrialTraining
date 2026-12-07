namespace Avtokombinat
{
    partial class ScheduleForm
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
            this.labelTitle = new System.Windows.Forms.Label();
            this.panelWeekNavigation = new System.Windows.Forms.Panel();
            this.buttonPreviousWeek = new System.Windows.Forms.Button();
            this.labelWeekRange = new System.Windows.Forms.Label();
            this.buttonNextWeek = new System.Windows.Forms.Button();
            this.panelFlowLayoutDays = new System.Windows.Forms.Panel();
            this.panelMonday = new System.Windows.Forms.Panel();
            this.panelTuesday = new System.Windows.Forms.Panel();
            this.panelWednesday = new System.Windows.Forms.Panel();
            this.panelThursday = new System.Windows.Forms.Panel();
            this.panelFirsday = new System.Windows.Forms.Panel();
            this.panelSaturday = new System.Windows.Forms.Panel();
            this.panelSunday = new System.Windows.Forms.Panel();
            this.labelMonday = new System.Windows.Forms.Label();
            this.labelTuesday = new System.Windows.Forms.Label();
            this.labelWednesday = new System.Windows.Forms.Label();
            this.labelThursday = new System.Windows.Forms.Label();
            this.labelFriday = new System.Windows.Forms.Label();
            this.labelSaturday = new System.Windows.Forms.Label();
            this.labelSunday = new System.Windows.Forms.Label();
            this.dataGridViewMonday = new System.Windows.Forms.DataGridView();
            this.dataGridViewTuesday = new System.Windows.Forms.DataGridView();
            this.dataGridViewWednesday = new System.Windows.Forms.DataGridView();
            this.dataGridViewThursday = new System.Windows.Forms.DataGridView();
            this.dataGridViewFriday = new System.Windows.Forms.DataGridView();
            this.dataGridViewSaturday = new System.Windows.Forms.DataGridView();
            this.dataGridViewSunday = new System.Windows.Forms.DataGridView();
            this.panelWeekNavigation.SuspendLayout();
            this.panelFlowLayoutDays.SuspendLayout();
            this.panelMonday.SuspendLayout();
            this.panelTuesday.SuspendLayout();
            this.panelWednesday.SuspendLayout();
            this.panelThursday.SuspendLayout();
            this.panelFirsday.SuspendLayout();
            this.panelSaturday.SuspendLayout();
            this.panelSunday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMonday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTuesday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWednesday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThursday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFriday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSaturday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSunday)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.Location = new System.Drawing.Point(142, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(320, 29);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "График работы водителей";
            // 
            // panelWeekNavigation
            // 
            this.panelWeekNavigation.BackColor = System.Drawing.Color.Snow;
            this.panelWeekNavigation.Controls.Add(this.buttonNextWeek);
            this.panelWeekNavigation.Controls.Add(this.labelWeekRange);
            this.panelWeekNavigation.Controls.Add(this.buttonPreviousWeek);
            this.panelWeekNavigation.Controls.Add(this.labelTitle);
            this.panelWeekNavigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelWeekNavigation.Location = new System.Drawing.Point(0, 0);
            this.panelWeekNavigation.Name = "panelWeekNavigation";
            this.panelWeekNavigation.Size = new System.Drawing.Size(740, 186);
            this.panelWeekNavigation.TabIndex = 1;
            // 
            // buttonPreviousWeek
            // 
            this.buttonPreviousWeek.Location = new System.Drawing.Point(21, 84);
            this.buttonPreviousWeek.Name = "buttonPreviousWeek";
            this.buttonPreviousWeek.Size = new System.Drawing.Size(115, 42);
            this.buttonPreviousWeek.TabIndex = 1;
            this.buttonPreviousWeek.Text = "<---";
            this.buttonPreviousWeek.UseVisualStyleBackColor = true;
            // 
            // labelWeekRange
            // 
            this.labelWeekRange.AutoSize = true;
            this.labelWeekRange.Location = new System.Drawing.Point(71, 56);
            this.labelWeekRange.Name = "labelWeekRange";
            this.labelWeekRange.Size = new System.Drawing.Size(123, 16);
            this.labelWeekRange.TabIndex = 2;
            this.labelWeekRange.Text = "Диапазон недели";
            this.labelWeekRange.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // buttonNextWeek
            // 
            this.buttonNextWeek.Location = new System.Drawing.Point(147, 84);
            this.buttonNextWeek.Name = "buttonNextWeek";
            this.buttonNextWeek.Size = new System.Drawing.Size(115, 42);
            this.buttonNextWeek.TabIndex = 3;
            this.buttonNextWeek.Text = "--->";
            this.buttonNextWeek.UseVisualStyleBackColor = true;
            // 
            // panelFlowLayoutDays
            // 
            this.panelFlowLayoutDays.AutoScroll = true;
            this.panelFlowLayoutDays.BackColor = System.Drawing.Color.PapayaWhip;
            this.panelFlowLayoutDays.Controls.Add(this.panelSunday);
            this.panelFlowLayoutDays.Controls.Add(this.panelSaturday);
            this.panelFlowLayoutDays.Controls.Add(this.panelFirsday);
            this.panelFlowLayoutDays.Controls.Add(this.panelThursday);
            this.panelFlowLayoutDays.Controls.Add(this.panelWednesday);
            this.panelFlowLayoutDays.Controls.Add(this.panelTuesday);
            this.panelFlowLayoutDays.Controls.Add(this.panelMonday);
            this.panelFlowLayoutDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelFlowLayoutDays.Location = new System.Drawing.Point(0, 186);
            this.panelFlowLayoutDays.Name = "panelFlowLayoutDays";
            this.panelFlowLayoutDays.Size = new System.Drawing.Size(740, 715);
            this.panelFlowLayoutDays.TabIndex = 2;
            // 
            // panelMonday
            // 
            this.panelMonday.BackColor = System.Drawing.Color.Orange;
            this.panelMonday.Controls.Add(this.dataGridViewMonday);
            this.panelMonday.Controls.Add(this.labelMonday);
            this.panelMonday.Location = new System.Drawing.Point(21, 26);
            this.panelMonday.Name = "panelMonday";
            this.panelMonday.Size = new System.Drawing.Size(321, 144);
            this.panelMonday.TabIndex = 0;
            // 
            // panelTuesday
            // 
            this.panelTuesday.BackColor = System.Drawing.Color.Orange;
            this.panelTuesday.Controls.Add(this.dataGridViewTuesday);
            this.panelTuesday.Controls.Add(this.labelTuesday);
            this.panelTuesday.Location = new System.Drawing.Point(21, 199);
            this.panelTuesday.Name = "panelTuesday";
            this.panelTuesday.Size = new System.Drawing.Size(321, 144);
            this.panelTuesday.TabIndex = 1;
            // 
            // panelWednesday
            // 
            this.panelWednesday.BackColor = System.Drawing.Color.Orange;
            this.panelWednesday.Controls.Add(this.dataGridViewWednesday);
            this.panelWednesday.Controls.Add(this.labelWednesday);
            this.panelWednesday.Location = new System.Drawing.Point(21, 371);
            this.panelWednesday.Name = "panelWednesday";
            this.panelWednesday.Size = new System.Drawing.Size(321, 144);
            this.panelWednesday.TabIndex = 2;
            // 
            // panelThursday
            // 
            this.panelThursday.BackColor = System.Drawing.Color.Orange;
            this.panelThursday.Controls.Add(this.dataGridViewThursday);
            this.panelThursday.Controls.Add(this.labelThursday);
            this.panelThursday.Location = new System.Drawing.Point(385, 26);
            this.panelThursday.Name = "panelThursday";
            this.panelThursday.Size = new System.Drawing.Size(321, 144);
            this.panelThursday.TabIndex = 3;
            // 
            // panelFirsday
            // 
            this.panelFirsday.BackColor = System.Drawing.Color.Orange;
            this.panelFirsday.Controls.Add(this.dataGridViewFriday);
            this.panelFirsday.Controls.Add(this.labelFriday);
            this.panelFirsday.Location = new System.Drawing.Point(385, 199);
            this.panelFirsday.Name = "panelFirsday";
            this.panelFirsday.Size = new System.Drawing.Size(321, 144);
            this.panelFirsday.TabIndex = 4;
            // 
            // panelSaturday
            // 
            this.panelSaturday.BackColor = System.Drawing.Color.Orange;
            this.panelSaturday.Controls.Add(this.dataGridViewSaturday);
            this.panelSaturday.Controls.Add(this.labelSaturday);
            this.panelSaturday.Location = new System.Drawing.Point(385, 371);
            this.panelSaturday.Name = "panelSaturday";
            this.panelSaturday.Size = new System.Drawing.Size(321, 144);
            this.panelSaturday.TabIndex = 5;
            // 
            // panelSunday
            // 
            this.panelSunday.BackColor = System.Drawing.Color.Orange;
            this.panelSunday.Controls.Add(this.dataGridViewSunday);
            this.panelSunday.Controls.Add(this.labelSunday);
            this.panelSunday.Location = new System.Drawing.Point(385, 541);
            this.panelSunday.Name = "panelSunday";
            this.panelSunday.Size = new System.Drawing.Size(321, 144);
            this.panelSunday.TabIndex = 6;
            // 
            // labelMonday
            // 
            this.labelMonday.AutoSize = true;
            this.labelMonday.Location = new System.Drawing.Point(10, 12);
            this.labelMonday.Name = "labelMonday";
            this.labelMonday.Size = new System.Drawing.Size(95, 16);
            this.labelMonday.TabIndex = 0;
            this.labelMonday.Text = "Понедельник";
            // 
            // labelTuesday
            // 
            this.labelTuesday.AutoSize = true;
            this.labelTuesday.Location = new System.Drawing.Point(10, 12);
            this.labelTuesday.Name = "labelTuesday";
            this.labelTuesday.Size = new System.Drawing.Size(62, 16);
            this.labelTuesday.TabIndex = 1;
            this.labelTuesday.Text = "Вторник";
            // 
            // labelWednesday
            // 
            this.labelWednesday.AutoSize = true;
            this.labelWednesday.Location = new System.Drawing.Point(10, 15);
            this.labelWednesday.Name = "labelWednesday";
            this.labelWednesday.Size = new System.Drawing.Size(48, 16);
            this.labelWednesday.TabIndex = 2;
            this.labelWednesday.Text = "Среда";
            // 
            // labelThursday
            // 
            this.labelThursday.AutoSize = true;
            this.labelThursday.Location = new System.Drawing.Point(12, 12);
            this.labelThursday.Name = "labelThursday";
            this.labelThursday.Size = new System.Drawing.Size(61, 16);
            this.labelThursday.TabIndex = 3;
            this.labelThursday.Text = "Четверг";
            // 
            // labelFriday
            // 
            this.labelFriday.AutoSize = true;
            this.labelFriday.Location = new System.Drawing.Point(12, 12);
            this.labelFriday.Name = "labelFriday";
            this.labelFriday.Size = new System.Drawing.Size(63, 16);
            this.labelFriday.TabIndex = 4;
            this.labelFriday.Text = "Пятница";
            // 
            // labelSaturday
            // 
            this.labelSaturday.AutoSize = true;
            this.labelSaturday.Location = new System.Drawing.Point(12, 15);
            this.labelSaturday.Name = "labelSaturday";
            this.labelSaturday.Size = new System.Drawing.Size(63, 16);
            this.labelSaturday.TabIndex = 5;
            this.labelSaturday.Text = "Суббота";
            // 
            // labelSunday
            // 
            this.labelSunday.AutoSize = true;
            this.labelSunday.Location = new System.Drawing.Point(12, 19);
            this.labelSunday.Name = "labelSunday";
            this.labelSunday.Size = new System.Drawing.Size(92, 16);
            this.labelSunday.TabIndex = 6;
            this.labelSunday.Text = "Воскресенье";
            // 
            // dataGridViewMonday
            // 
            this.dataGridViewMonday.AllowUserToAddRows = false;
            this.dataGridViewMonday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewMonday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewMonday.Location = new System.Drawing.Point(13, 32);
            this.dataGridViewMonday.Name = "dataGridViewMonday";
            this.dataGridViewMonday.ReadOnly = true;
            this.dataGridViewMonday.RowHeadersVisible = false;
            this.dataGridViewMonday.RowHeadersWidth = 51;
            this.dataGridViewMonday.RowTemplate.Height = 24;
            this.dataGridViewMonday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewMonday.TabIndex = 1;
            // 
            // dataGridViewTuesday
            // 
            this.dataGridViewTuesday.AllowUserToAddRows = false;
            this.dataGridViewTuesday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewTuesday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTuesday.Location = new System.Drawing.Point(13, 31);
            this.dataGridViewTuesday.Name = "dataGridViewTuesday";
            this.dataGridViewTuesday.ReadOnly = true;
            this.dataGridViewTuesday.RowHeadersVisible = false;
            this.dataGridViewTuesday.RowHeadersWidth = 51;
            this.dataGridViewTuesday.RowTemplate.Height = 24;
            this.dataGridViewTuesday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewTuesday.TabIndex = 2;
            // 
            // dataGridViewWednesday
            // 
            this.dataGridViewWednesday.AllowUserToAddRows = false;
            this.dataGridViewWednesday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewWednesday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewWednesday.Location = new System.Drawing.Point(13, 34);
            this.dataGridViewWednesday.Name = "dataGridViewWednesday";
            this.dataGridViewWednesday.ReadOnly = true;
            this.dataGridViewWednesday.RowHeadersVisible = false;
            this.dataGridViewWednesday.RowHeadersWidth = 51;
            this.dataGridViewWednesday.RowTemplate.Height = 24;
            this.dataGridViewWednesday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewWednesday.TabIndex = 3;
            // 
            // dataGridViewThursday
            // 
            this.dataGridViewThursday.AllowUserToAddRows = false;
            this.dataGridViewThursday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewThursday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewThursday.Location = new System.Drawing.Point(15, 31);
            this.dataGridViewThursday.Name = "dataGridViewThursday";
            this.dataGridViewThursday.ReadOnly = true;
            this.dataGridViewThursday.RowHeadersVisible = false;
            this.dataGridViewThursday.RowHeadersWidth = 51;
            this.dataGridViewThursday.RowTemplate.Height = 24;
            this.dataGridViewThursday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewThursday.TabIndex = 4;
            // 
            // dataGridViewFriday
            // 
            this.dataGridViewFriday.AllowUserToAddRows = false;
            this.dataGridViewFriday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewFriday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFriday.Location = new System.Drawing.Point(15, 31);
            this.dataGridViewFriday.Name = "dataGridViewFriday";
            this.dataGridViewFriday.ReadOnly = true;
            this.dataGridViewFriday.RowHeadersVisible = false;
            this.dataGridViewFriday.RowHeadersWidth = 51;
            this.dataGridViewFriday.RowTemplate.Height = 24;
            this.dataGridViewFriday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewFriday.TabIndex = 5;
            // 
            // dataGridViewSaturday
            // 
            this.dataGridViewSaturday.AllowUserToAddRows = false;
            this.dataGridViewSaturday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSaturday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSaturday.Location = new System.Drawing.Point(15, 34);
            this.dataGridViewSaturday.Name = "dataGridViewSaturday";
            this.dataGridViewSaturday.ReadOnly = true;
            this.dataGridViewSaturday.RowHeadersVisible = false;
            this.dataGridViewSaturday.RowHeadersWidth = 51;
            this.dataGridViewSaturday.RowTemplate.Height = 24;
            this.dataGridViewSaturday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewSaturday.TabIndex = 6;
            // 
            // dataGridViewSunday
            // 
            this.dataGridViewSunday.AllowUserToAddRows = false;
            this.dataGridViewSunday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewSunday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewSunday.Location = new System.Drawing.Point(15, 38);
            this.dataGridViewSunday.Name = "dataGridViewSunday";
            this.dataGridViewSunday.ReadOnly = true;
            this.dataGridViewSunday.RowHeadersVisible = false;
            this.dataGridViewSunday.RowHeadersWidth = 51;
            this.dataGridViewSunday.RowTemplate.Height = 24;
            this.dataGridViewSunday.Size = new System.Drawing.Size(295, 98);
            this.dataGridViewSunday.TabIndex = 7;
            // 
            // ScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSalmon;
            this.ClientSize = new System.Drawing.Size(740, 901);
            this.Controls.Add(this.panelFlowLayoutDays);
            this.Controls.Add(this.panelWeekNavigation);
            this.Name = "ScheduleForm";
            this.Text = "ScheduleForm";
            this.panelWeekNavigation.ResumeLayout(false);
            this.panelWeekNavigation.PerformLayout();
            this.panelFlowLayoutDays.ResumeLayout(false);
            this.panelMonday.ResumeLayout(false);
            this.panelMonday.PerformLayout();
            this.panelTuesday.ResumeLayout(false);
            this.panelTuesday.PerformLayout();
            this.panelWednesday.ResumeLayout(false);
            this.panelWednesday.PerformLayout();
            this.panelThursday.ResumeLayout(false);
            this.panelThursday.PerformLayout();
            this.panelFirsday.ResumeLayout(false);
            this.panelFirsday.PerformLayout();
            this.panelSaturday.ResumeLayout(false);
            this.panelSaturday.PerformLayout();
            this.panelSunday.ResumeLayout(false);
            this.panelSunday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewMonday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTuesday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewWednesday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewThursday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFriday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSaturday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewSunday)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelWeekNavigation;
        private System.Windows.Forms.Label labelWeekRange;
        private System.Windows.Forms.Button buttonPreviousWeek;
        private System.Windows.Forms.Button buttonNextWeek;
        private System.Windows.Forms.Panel panelFlowLayoutDays;
        private System.Windows.Forms.Panel panelSunday;
        private System.Windows.Forms.Panel panelSaturday;
        private System.Windows.Forms.Panel panelFirsday;
        private System.Windows.Forms.Panel panelThursday;
        private System.Windows.Forms.Panel panelWednesday;
        private System.Windows.Forms.Panel panelTuesday;
        private System.Windows.Forms.Panel panelMonday;
        private System.Windows.Forms.Label labelSunday;
        private System.Windows.Forms.Label labelSaturday;
        private System.Windows.Forms.Label labelFriday;
        private System.Windows.Forms.Label labelThursday;
        private System.Windows.Forms.Label labelWednesday;
        private System.Windows.Forms.Label labelTuesday;
        private System.Windows.Forms.DataGridView dataGridViewMonday;
        private System.Windows.Forms.Label labelMonday;
        private System.Windows.Forms.DataGridView dataGridViewSunday;
        private System.Windows.Forms.DataGridView dataGridViewSaturday;
        private System.Windows.Forms.DataGridView dataGridViewFriday;
        private System.Windows.Forms.DataGridView dataGridViewThursday;
        private System.Windows.Forms.DataGridView dataGridViewWednesday;
        private System.Windows.Forms.DataGridView dataGridViewTuesday;
    }
}