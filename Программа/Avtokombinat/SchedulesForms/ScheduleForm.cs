using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class ScheduleForm : Form
    {
        private ScheduleService scheduleService = new ScheduleService();
        private DriverService driverService = new DriverService();
        private VehicleService vehicleService = new VehicleService();
        private RouteService routeService = new RouteService();

        public ScheduleForm()
        {
            InitializeComponent();

            LoadSchedule();
        }

        private void LoadSchedule()
        {
            try
            {
                var drivers = driverService.GetAllDrivers();
                var vehicles = vehicleService.GetAllVehicles();

                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки графика: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonShow_Click(object sender, EventArgs e)
        {
            LoadSchedule();
        }
    }
}
