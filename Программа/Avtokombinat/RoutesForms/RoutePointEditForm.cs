using System;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;
using LibraryAvtokombinat.Services;

namespace Avtokombinat.RoutesForms
{
    public partial class RoutePointEditForm : Form
    {
        public RoutePoint Point { get; private set; }
        private PointTypeService pointTypeService = new PointTypeService();
        public RoutePointEditForm()
        {
            InitializeComponent();
            LoadPointTypes();
            labelTitle.Text = "Добавление остановки";
        }
        // Загрузка типов точек из базы данных
        private void LoadPointTypes()
        {
            comboBoxPointType.DataSource = pointTypeService.GetAllPointTypes();
            comboBoxPointType.DisplayMember = "Name";
            comboBoxPointType.ValueMember = "Id";
        }

        // Загрузка данных существующей остановки
        public void SetPoint(RoutePoint point)
        {
            Point = point;
            textBoxCity.Text = point.CityName;
            textBoxPointName.Text = point.PointName;
            comboBoxPointType.SelectedValue = point.PointTypeId;

            labelTitle.Text = "Редактирование остановки";
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxCity.Text))
            {
                MessageBox.Show("Введите название города.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBoxPointName.Text))
            {
                MessageBox.Show("Введите название остановки.");
                return;
            }
            if (comboBoxPointType.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип точки.");
                return;
            }

            if (Point == null)
                Point = new RoutePoint();

            Point.CityName = textBoxCity.Text.Trim();
            Point.PointName = textBoxPointName.Text.Trim();
            Point.PointTypeId = Convert.ToInt32(comboBoxPointType.SelectedValue);
            Point.PointTypeName = comboBoxPointType.Text;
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
