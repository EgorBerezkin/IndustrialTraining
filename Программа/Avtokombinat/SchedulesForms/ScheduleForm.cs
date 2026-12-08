using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Avtokombinat.WorkShiftsForms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat
{
    public partial class ScheduleForm : Form
    {
        private WorkShiftService workShiftService = new WorkShiftService();
        private List<WorkShift> allShifts = new List<WorkShift>();
        private DriverService driverService = new DriverService();
        private VehicleService vehicleService = new VehicleService();
        private RouteService routeService = new RouteService();
        private DateTime weekStart;
        private int? selectedShiftId = null;
        private DataGridView selectedGrid = null;

        public ScheduleForm()
        {
            InitializeComponent();
            LoadWeek();

            dataGridViewMonday.CellClick += (s, e) => SelectShift(dataGridViewMonday);
            dataGridViewTuesday.CellClick += (s, e) => SelectShift(dataGridViewTuesday);
            dataGridViewWednesday.CellClick += (s, e) => SelectShift(dataGridViewWednesday);
            dataGridViewThursday.CellClick += (s, e) => SelectShift(dataGridViewThursday);
            dataGridViewFriday.CellClick += (s, e) => SelectShift(dataGridViewFriday);
            dataGridViewSaturday.CellClick += (s, e) => SelectShift(dataGridViewSaturday);
            dataGridViewSunday.CellClick += (s, e) => SelectShift(dataGridViewSunday);

            // Определяем понедельник текущей недели
            weekStart = GetMonday(DateTime.Today);
            // Настраиваем таблицы
            ConfigureGrid(dataGridViewMonday);
            ConfigureGrid(dataGridViewTuesday);
            ConfigureGrid(dataGridViewWednesday);
            ConfigureGrid(dataGridViewThursday);
            ConfigureGrid(dataGridViewFriday);
            ConfigureGrid(dataGridViewSaturday);
            ConfigureGrid(dataGridViewSunday);
        }

        // Получение даты понедельника
        private DateTime GetMonday(DateTime date)
        {
            int difference = ((int)date.DayOfWeek + 6) % 7;
            return date.Date.AddDays(-difference);
        }
        // Настройка таблиц
        private void ConfigureGrid(DataGridView grid)
        {
            grid.AutoGenerateColumns = true;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.DefaultCellStyle.SelectionBackColor = Color.Yellow;
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
        // Загрузка всей недели
        private void LoadWeek()
        {
            try
            {
                DateTime weekEnd = weekStart.AddDays(6);
                labelWeekRange.Text = weekStart.ToString("dd.MM.yyyy") + " — " + weekEnd.ToString("dd.MM.yyyy");

                // Получаем все рабочие смены
                allShifts = workShiftService.GetAllShifts();
                List<WorkShift> shifts = allShifts;
                // Получаем водителей, автомобили и маршруты
                List<Driver> drivers = driverService.GetAllDrivers();
                List<Vehicle> vehicles = vehicleService.GetAllVehicles();
                List<Route> routes = routeService.GetAllRoutes();

                // Загружаем каждый день недели
                LoadDay(dataGridViewMonday, weekStart, shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewTuesday, weekStart.AddDays(1), shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewWednesday, weekStart.AddDays(2), shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewThursday, weekStart.AddDays(3), shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewFriday, weekStart.AddDays(4), shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewSaturday, weekStart.AddDays(5), shifts, drivers, vehicles, routes);
                LoadDay(dataGridViewSunday, weekStart.AddDays(6), shifts, drivers, vehicles, routes);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки графика: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            selectedShiftId = null;
 
        }

        // Загрузка смен конкретного дня
        private void LoadDay(DataGridView grid, DateTime date, List<WorkShift> shifts, List<Driver> drivers, List<Vehicle> vehicles, List<Route> routes)
        {
            var dayShifts = shifts
                .Where(s => s.StartTime.Date == date.Date)
                .OrderBy(s => s.StartTime)
                .Select(s =>
                {
                    Driver driver = drivers.FirstOrDefault(d => d.Id == s.DriverId);
                    Vehicle vehicle = vehicles.FirstOrDefault(v => v.Id == s.VehicleId);
                    Route route = routes.FirstOrDefault(r => s.RouteId.HasValue && r.Id == s.RouteId.Value);
                    return new
                    {
                        Id = s.Id,
                        Водитель = driver != null ? driver.FIO : "Не найден",
                        Автомобиль = vehicle != null ? vehicle.Brand + " (" + vehicle.RegistrationNumber + ")" : "Не найден",
                        Маршрут = route != null ? route.Name : "Не указан",
                        Начало = s.StartTime.ToString("HH:mm"),
                        Окончание = s.EndTime.ToString("HH:mm")
                    };
                }).ToList();
            grid.DataSource = dayShifts;
            grid.Columns["Id"].Visible = false;
        }
        // Выбор смены в любой таблице
        private void SelectShift(DataGridView grid)
        {
            // Снимаем выделение с предыдущей таблицы
            if (selectedGrid != null && selectedGrid != grid)
            {
                selectedGrid.ClearSelection();
            }

            // Запоминаем текущую таблицу
            selectedGrid = grid;

            if (grid.CurrentRow == null ||
                grid.CurrentRow.Cells["Id"].Value == null)
            {
                selectedShiftId = null;
                return;
            }

            // Запоминаем ID выбранной смены
            selectedShiftId = Convert.ToInt32(
                grid.CurrentRow.Cells["Id"].Value);

            // Выделяем только выбранную строку
            grid.ClearSelection();
            grid.CurrentRow.Selected = true;
        }

        private void buttonPreviousWeek_Click(object sender, EventArgs e)
        {
            weekStart = weekStart.AddDays(-7);
            LoadWeek();
        }

        private void buttonNextWeek_Click(object sender, EventArgs e)
        {
            weekStart = weekStart.AddDays(7);
            LoadWeek();
        }

        private void buttonAddShift_Click(object sender, EventArgs e)
        {
            using (WorkShiftEditForm form = new WorkShiftEditForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadWeek();
                }
            }
        }

        private void buttonEditShift_Click(object sender, EventArgs e)
        {
            if (selectedShiftId == null)
            {
                MessageBox.Show("Сначала выберите рабочую смену в одной из таблиц.");
                return;
            }
            WorkShift selectedShift = allShifts.FirstOrDefault(s => s.Id == selectedShiftId.Value);
            if (selectedShift == null)
            {
                MessageBox.Show("Рабочая смена не найдена.");
                return;
            }
            using (WorkShiftEditForm form = new WorkShiftEditForm(selectedShift))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    selectedShiftId = null;
                    LoadWeek();
                    selectedShiftId = null;
                    selectedGrid = null;
                }
            }
        }

        private void buttonDeleteShift_Click(object sender, EventArgs e)
        {
            // Проверяем, выбрана ли смена
            if (selectedShiftId == null)
            {
                MessageBox.Show("Выберите рабочую смену в одной из таблиц.");
                return;
            }
            // Получаем именно ту смену, которую выбрали
            WorkShift selectedShift = allShifts.FirstOrDefault(s => s.Id == selectedShiftId.Value);
            if (selectedShift == null)
            {
                MessageBox.Show("Рабочая смена не найдена.");
                return;
            }

            DialogResult result = MessageBox.Show("Вы действительно хотите удалить выбранную рабочую смену?", "Удаление смены",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    workShiftService.DeleteShift(selectedShift.Id);
                    MessageBox.Show("Рабочая смена успешно удалена.");
                    selectedShiftId = null;
                    LoadWeek();
                    selectedShiftId = null;
                    selectedGrid = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления смены: " + ex.Message, "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
