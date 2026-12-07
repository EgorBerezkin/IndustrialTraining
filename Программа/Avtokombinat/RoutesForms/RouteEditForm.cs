using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;

namespace Avtokombinat.RoutesForms
{
    public partial class RouteEditForm : Form
    {
        private BindingList<RoutePoint> points = new BindingList<RoutePoint>();
        public string RouteName { get { return textBoxName.Text.Trim(); } }
        public List<RoutePoint> Points { get { return new List<RoutePoint>(points); } }

        public RouteEditForm()
        {
            InitializeComponent();
            InitializePointsGrid();

            dataGridViewPoints.DataSource = points;
        }

        // Настройка таблицы остановок
        private void InitializePointsGrid()
        {
            dataGridViewPoints.AutoGenerateColumns = false;
            dataGridViewPoints.AllowUserToAddRows = false;
            dataGridViewPoints.AllowUserToDeleteRows = false;
            dataGridViewPoints.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPoints.MultiSelect = false;
            dataGridViewPoints.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPoints.Columns.Clear();

            dataGridViewPoints.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "SequenceNumber",
                    HeaderText = "№",
                    DataPropertyName = "SequenceNumber",
                    ReadOnly = true
                });

            dataGridViewPoints.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "CityName",
                    HeaderText = "Город",
                    DataPropertyName = "CityName",
                    ReadOnly = true
                });

            dataGridViewPoints.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PointName",
                    HeaderText = "Название остановки",
                    DataPropertyName = "PointName",
                    ReadOnly = true
                });

            dataGridViewPoints.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "PointTypeName",
                    HeaderText = "Тип точки",
                    DataPropertyName = "PointTypeName",
                    ReadOnly = true
                });
        }

        // Загрузка существующего маршрута для редактирования
        public void SetRoute(string routeName, List<RoutePoint> routePoints)
        {
            textBoxName.Text = routeName;
            points.Clear();
            foreach (RoutePoint point in routePoints)
            {
                points.Add(CopyPoint(point));
            }
            RenumberPoints();
        }

        // Создание копии остановки
        private RoutePoint CopyPoint(RoutePoint point)
        {
            return new RoutePoint
            {
                Id = point.Id,
                RouteId = point.RouteId,
                CityName = point.CityName,
                PointName = point.PointName,
                PointTypeId = point.PointTypeId,
                PointTypeName = point.PointTypeName,
                SequenceNumber = point.SequenceNumber
            };
        }

        private void buttonAddPoint_Click(object sender, EventArgs e)
        {
            RoutePointEditForm form = new RoutePointEditForm();
            if (form.ShowDialog() == DialogResult.OK)
            {
                RoutePoint point = form.Point;
                point.SequenceNumber = points.Count + 1;
                points.Add(point);
            }
        }

        private void buttonEditPoint_Click(object sender, EventArgs e)
        {
            if (dataGridViewPoints.CurrentRow == null)
            {
                MessageBox.Show("Выберите остановку для изменения.");
                return;
            }

            RoutePoint selectedPoint = dataGridViewPoints.CurrentRow.DataBoundItem as RoutePoint;
            if (selectedPoint == null)
                return;

            RoutePoint editedPoint = CopyPoint(selectedPoint);
            RoutePointEditForm form = new RoutePointEditForm();
            form.SetPoint(editedPoint);

            if (form.ShowDialog() == DialogResult.OK)
            {
                selectedPoint.CityName = editedPoint.CityName;
                selectedPoint.PointName = editedPoint.PointName;
                selectedPoint.PointTypeId = editedPoint.PointTypeId;
                selectedPoint.PointTypeName = editedPoint.PointTypeName;

                dataGridViewPoints.Refresh();
            }
        }

        private void buttonDeletePoint_Click(object sender, EventArgs e)
        {
            if (dataGridViewPoints.CurrentRow == null)
            {
                MessageBox.Show("Выберите остановку для удаления.");
                return;
            }

            RoutePoint selectedPoint = dataGridViewPoints.CurrentRow.DataBoundItem as RoutePoint;
            if (selectedPoint == null)
                return;

            DialogResult result = MessageBox.Show("Удалить выбранную остановку?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                points.Remove(selectedPoint);
                RenumberPoints();
            }
        }
        // Перенумерация остановок после удаления
        private void RenumberPoints()
        {
            for (int i = 0; i < points.Count; i++)
            {
                points[i].SequenceNumber = i + 1;
            }
            dataGridViewPoints.Refresh();
        }
        // Проверка маршрута перед сохранением
        private bool ValidateRoute()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите название маршрута.");
                return false;
            }

            if (points.Count < 2)
            {
                MessageBox.Show("Маршрут должен содержать минимум две остановки.");
                return false;
            }

            if (points[0].PointTypeName != "Начальная")
            {
                MessageBox.Show("Первая остановка должна иметь тип «Начальная».");
                return false;
            }

            if (points[points.Count - 1].PointTypeName != "Конечная")
            {
                MessageBox.Show("Последняя остановка должна иметь тип «Конечная».");
                return false;
            }

            for (int i = 1; i < points.Count - 1; i++)
            {
                if (points[i].PointTypeName != "Промежуточная")
                {
                    MessageBox.Show("Между начальной и конечной остановками " + "должны находиться только промежуточные точки.");
                    return false;
                }
            }
            return true;
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (!ValidateRoute())
                return;

            RenumberPoints();
            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
