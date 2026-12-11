using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Avtokombinat.WorkShiftsForms;
using ClosedXML.Excel;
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

        private class DriverFilterItem
        {
            public int? DriverId { get; set; }
            public string FIO { get; set; }
        }

        public ScheduleForm()
        {
            InitializeComponent();
            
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

            LoadDriversToComboBox();
            LoadWeek();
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
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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
            selectedGrid = null;
        }
        // Загрузка смен конкретного дня
        private void LoadDay(DataGridView grid, DateTime date, List<WorkShift> shifts, List<Driver> drivers, List<Vehicle> vehicles, List<Route> routes)
        {
            var selectedDriverId = GetSelectedDriverId();
            var dayShifts = allShifts
                .Where(s => s.StartTime.Date == date.Date)
                .Where(s => !selectedDriverId.HasValue || s.DriverId == selectedDriverId.Value)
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
            if (grid.CurrentRow == null || grid.CurrentRow.Cells["Id"].Value == null)
            {
                selectedShiftId = null;
                return;
            }
            // Запоминаем ID выбранной смены
            selectedShiftId = Convert.ToInt32(grid.CurrentRow.Cells["Id"].Value);
            // Выделяем только выбранную строку
            grid.ClearSelection();
            grid.CurrentRow.Selected = true;
        }
        private void ExportToExcel()
        {
            try
            {
                // Получаем данные
                List<WorkShift> shifts = workShiftService.GetAllShifts();
                List<Driver> drivers = driverService.GetAllDrivers();
                List<Vehicle> vehicles = vehicleService.GetAllVehicles();
                List<Route> routes = routeService.GetAllRoutes();

                // Применяем фильтр по выбранному водителю
                if (comboBoxFilter.SelectedValue != null && comboBoxFilter.SelectedValue.ToString() != "0")
                {
                    int driverId = Convert.ToInt32(comboBoxFilter.SelectedValue);
                    shifts = shifts.Where(s => s.DriverId == driverId).ToList();
                }

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("График работы");
                    // Заголовок
                    worksheet.Cell(1, 1).Value = "График работы водителей";
                    worksheet.Range(1, 1, 1, 6).Merge();
                    worksheet.Cell(1, 1).Style.Font.Bold = true;
                    worksheet.Cell(1, 1).Style.Font.FontSize = 16;
                    worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    // Период недели
                    worksheet.Cell(2, 1).Value = "Период: " + weekStart.ToString("dd.MM.yyyy") + " — " + weekStart.AddDays(6).ToString("dd.MM.yyyy");
                    worksheet.Range(2, 1, 2, 6).Merge();
                    // Заголовки столбцов
                    string[] headers = { "День недели", "Водитель", "Автотранспорт", "Маршрут", "Начало смены", "Окончание смены" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cell(4, i + 1).Value = headers[i];
                    }
                    // Оформление заголовков
                    var headerRange = worksheet.Range(4, 1, 4, 6);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    // Заполнение данными
                    int row = 5;
                    for (int day = 0; day < 7; day++)
                    {
                        DateTime date = weekStart.AddDays(day);
                        var dayShifts = shifts
                            .Where(s => s.StartTime.Date == date.Date)
                            .OrderBy(s => s.StartTime)
                            .ToList();

                        int startRow = row;
                        int rowsCount = dayShifts.Count > 0 ? dayShifts.Count : 1;
                        foreach (WorkShift shift in dayShifts)
                        {
                            Driver driver = drivers.FirstOrDefault(d => d.Id == shift.DriverId);
                            Vehicle vehicle = vehicles.FirstOrDefault(v => v.Id == shift.VehicleId);
                            Route route = routes.FirstOrDefault(r => shift.RouteId.HasValue && r.Id == shift.RouteId.Value);

                            worksheet.Cell(row, 2).Value = driver != null ? driver.FIO : "Не найден";
                            worksheet.Cell(row, 3).Value = vehicle != null ? vehicle.Brand + " (" + vehicle.RegistrationNumber + ")" : "Не найден";
                            worksheet.Cell(row, 4).Value = route != null ? route.Name : "Не указан";
                            worksheet.Cell(row, 5).Value = shift.StartTime.ToString("HH:mm");
                            worksheet.Cell(row, 6).Value = shift.EndTime.ToString("HH:mm");
                            row++;
                        }
                        // Записываем название дня недели
                        worksheet.Cell(startRow, 1).Value = date.ToString("dddd");
                        // Объединяем ячейки, если смен больше одной
                        if (rowsCount > 1)
                        {
                            worksheet.Range(startRow, 1, startRow + rowsCount - 1, 1).Merge();
                        }
                        // Выравниваем название дня по центру
                        worksheet.Cell(startRow, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                        worksheet.Cell(startRow, 1).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                        // Для дня без смен переходим на следующую строку
                        if (dayShifts.Count == 0)
                        {
                            row++;
                        }
                    }
                    // Границы таблицы
                    if (row > 5)
                    {
                        var tableRange = worksheet.Range(4, 1, row - 1, 6);
                        tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    }
                    // Автоматическая ширина столбцов
                    worksheet.Columns().AdjustToContents();
                    // Сохранение файла
                    SaveFileDialog saveDialog = new SaveFileDialog();
                    saveDialog.Filter = "Excel файл (*.xlsx)|*.xlsx";
                    string driverName = "Все водители";
                    if (comboBoxFilter.SelectedValue != null && comboBoxFilter.SelectedValue.ToString() != "0")
                    {
                        Driver selectedDriver = drivers.FirstOrDefault(d => d.Id == Convert.ToInt32(comboBoxFilter.SelectedValue));
                        if (selectedDriver != null)
                            driverName = selectedDriver.FIO;
                    }
                    saveDialog.FileName = "График работы " + weekStart.ToString("dd.MM.yyyy") + ".xlsx";
                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        workbook.SaveAs(saveDialog.FileName);
                        MessageBox.Show("График успешно экспортирован в Excel!", "Экспорт",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка экспорта: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadDriversToComboBox()
        {
            var drivers = driverService.GetAllDrivers();
            var items = new List<DriverFilterItem>
            {
                new DriverFilterItem
                {
                    DriverId = null,
                    FIO = "Все водители"
                }
            };
            foreach (var driver in drivers)
            {
                items.Add(new DriverFilterItem
                {
                    DriverId = driver.Id,
                    FIO = driver.FIO
                });
            }
            comboBoxFilter.DataSource = items;
            comboBoxFilter.DisplayMember = "FIO";
            comboBoxFilter.ValueMember = "DriverId";
            comboBoxFilter.SelectedIndex = 0;
        }
        private int? GetSelectedDriverId()
        {
            if (comboBoxFilter.SelectedItem is DriverFilterItem item)
                return item.DriverId;
            return null;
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

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            ExportToExcel();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadWeek();
        }
    }
}
