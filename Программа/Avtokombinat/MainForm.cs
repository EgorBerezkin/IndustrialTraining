using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Avtokombinat.DriversForms;
using Avtokombinat.RoutesForms;
using LibraryAvtokombinat;

namespace Avtokombinat
{
    public partial class MainForm : Form
    {
        private Form activeForm = null;

        public MainForm()
        {
            InitializeComponent();

            buttonHome.Click += (s, e) => ShowHome();
            buttonDrivers.Click += (s, e) => OpenForm(new DriverForm());
            buttonVehicles.Click += (s, e) => OpenForm(new VehicleForm());
            buttonShifts.Click += (s, e) => OpenForm(new WorkShiftForm());
            buttonSchedule.Click += (s, e) => OpenForm(new ScheduleForm());
            buttonRoutes.Click += (s, e) => OpenForm(new RouteForm());
        }

        // Открытие формы внутри рабочей панели
        private void OpenForm(Form form)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }
            activeForm = form;

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelContent.Controls.Clear();
            panelContent.Controls.Add(form);

            form.Show();
        }
        private void ShowHome()
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }
            panelContent.Controls.Clear();

            panelContent.Controls.Add(labelWelcome);
            panelContent.Controls.Add(labelDescription);
            panelContent.Controls.Add(labelDescription1);
            panelContent.Controls.Add(labelDescription2);
            panelContent.Controls.Add(labelDescription3);
        }
    }
}
