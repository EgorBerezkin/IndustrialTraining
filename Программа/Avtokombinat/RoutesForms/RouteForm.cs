using System;
using System.Linq;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat.RoutesForms
{
    public partial class RouteForm : Form
    {
        private RouteService routeService = new RouteService();
        private RoutePointService routePointService = new RoutePointService();

        private int selectedRouteId = 0;
        public RouteForm()
        {
            InitializeComponent();

            ConfigureGrids();
            LoadRoutes();
        }
        private void ConfigureGrids()
        {
            dataGridViewRoutes.ReadOnly = true;
            dataGridViewRoutes.AllowUserToAddRows = false;
            dataGridViewRoutes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRoutes.MultiSelect = false;
            dataGridViewRoutes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewPoints.ReadOnly = true;
            dataGridViewPoints.AllowUserToAddRows = false;
            dataGridViewPoints.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPoints.MultiSelect = false;
            dataGridViewPoints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Загрузка маршрутов
        private void LoadRoutes(int routeId = 0)
        {
            var routes = routeService.GetAllRoutes();
            string searchText = textBoxSearch.Text.Trim();

            if (!string.IsNullOrEmpty(searchText))
            {
                routes = routes.Where(r => (r.Name ?? "").IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            dataGridViewRoutes.DataSource = null;
            dataGridViewRoutes.DataSource = routes;

            if (dataGridViewRoutes.Columns["Id"] != null)
                dataGridViewRoutes.Columns["Id"].Visible = false;

            if (dataGridViewRoutes.Columns["Name"] != null)
                dataGridViewRoutes.Columns["Name"].HeaderText = "Название маршрута";

            if (dataGridViewRoutes.Rows.Count == 0)
            {
                selectedRouteId = 0;
                dataGridViewPoints.DataSource = null;
                return;
            }
            bool routeFound = false;

            foreach (DataGridViewRow row in dataGridViewRoutes.Rows)
            {
                Route route = row.DataBoundItem as Route;
                if (route != null && route.Id == routeId && routeId > 0)
                {
                    row.Selected = true;
                    dataGridViewRoutes.CurrentCell = row.Cells["Name"];
                    routeFound = true;
                    break;
                }
            }
            if (!routeFound)
            {
                dataGridViewRoutes.Rows[0].Selected = true;
                dataGridViewRoutes.CurrentCell = dataGridViewRoutes.Rows[0].Cells["Name"];
            }
            dataGridViewRoutes_SelectionChanged(null, null);
        }
        private void LoadPoints(int routeId)
        {
            dataGridViewPoints.DataSource = routePointService.GetPointsByRouteId(routeId);

            if (dataGridViewPoints.Columns["Id"] != null)
                dataGridViewPoints.Columns["Id"].Visible = false;

            if (dataGridViewPoints.Columns["RouteId"] != null)
                dataGridViewPoints.Columns["RouteId"].Visible = false;

            if (dataGridViewPoints.Columns["PointTypeId"] != null)
                dataGridViewPoints.Columns["PointTypeId"].Visible = false;

            if (dataGridViewPoints.Columns["CityName"] != null)
                dataGridViewPoints.Columns["CityName"].HeaderText = "Город";

            if (dataGridViewPoints.Columns["PointName"] != null)
                dataGridViewPoints.Columns["PointName"].HeaderText = "Название остановки";

            if (dataGridViewPoints.Columns["PointTypeName"] != null)
                dataGridViewPoints.Columns["PointTypeName"].HeaderText = "Тип точки";

            if (dataGridViewPoints.Columns["SequenceNumber"] != null)
                dataGridViewPoints.Columns["SequenceNumber"].HeaderText = "Порядок";
        }

        private void dataGridViewRoutes_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewRoutes.SelectedRows.Count == 0)
            {
                selectedRouteId = 0;
                dataGridViewPoints.DataSource = null;
                return;
            }
            Route selectedRoute = dataGridViewRoutes.SelectedRows[0].DataBoundItem as Route;
            if (selectedRoute == null)
                return;

            selectedRouteId = selectedRoute.Id;
            LoadPoints(selectedRouteId);
        }

        private void buttonAddRoute_Click(object sender, EventArgs e)
        {
            try
            {
                RouteEditForm form = new RouteEditForm();

                if (form.ShowDialog() == DialogResult.OK)
                {
                    int newRouteId = routeService.SaveRoute( form.RouteName, form.Points);
                    LoadRoutes(newRouteId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось добавить маршрут:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEditRoute_Click(object sender, EventArgs e)
        {
            if (selectedRouteId <= 0)
            {
                MessageBox.Show("Выберите маршрут для изменения.");
                return;
            }
            try
            {
                Route route = routeService.GetRouteById(selectedRouteId);
                if (route == null)
                {
                    MessageBox.Show("Маршрут не найден.");
                    LoadRoutes();
                    return;
                }
                var points = routePointService.GetPointsByRouteId(selectedRouteId);

                RouteEditForm form = new RouteEditForm();
                form.SetRoute(route.Name, points);

                if (form.ShowDialog() == DialogResult.OK)
                {
                    int updatedRouteId = routeService.SaveRoute(form.RouteName, form.Points, selectedRouteId);
                    LoadRoutes(updatedRouteId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось изменить маршрут:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDeleteRoute_Click(object sender, EventArgs e)
        {
            if (selectedRouteId <= 0)
            {
                MessageBox.Show("Выберите маршрут для удаления.");
                return;
            }
            DialogResult result = MessageBox.Show("Вы действительно хотите удалить выбранный маршрут?", "Удаление маршрута",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                routeService.DeleteRoute(selectedRouteId);
                MessageBox.Show("Маршрут успешно удалён.", "Удаление маршрута",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                selectedRouteId = 0;
                LoadRoutes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить маршрут:\n" + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRoutes(selectedRouteId);
        }
    }
}
