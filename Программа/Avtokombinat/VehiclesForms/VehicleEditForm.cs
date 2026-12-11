using System;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;

namespace Avtokombinat.VehiclesForms
{
    public partial class VehicleEditForm : Form
    {
        public Vehicle Vehicle { get; private set; }

        public VehicleEditForm(Vehicle vehicle = null)
        {
            InitializeComponent();

            if (vehicle == null)
            {
                Vehicle = new Vehicle();
                labelTitle.Text = "Добавление автотранспорта";
            }
            else
            {
                Vehicle = new Vehicle
                {
                    Id = vehicle.Id,
                    Brand = vehicle.Brand,
                    RegistrationNumber = vehicle.RegistrationNumber
                };
                textBoxBrand.Text = Vehicle.Brand;
                textBoxRegistrationNumber.Text = Vehicle.RegistrationNumber;
                labelTitle.Text = "Редактирование автотранспорта";
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxBrand.Text))
            {
                MessageBox.Show("Введите марку автотранспорта.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxRegistrationNumber.Text))
            {
                MessageBox.Show("Введите государственный номер.");
                return;
            }
            Vehicle.Brand = textBoxBrand.Text.Trim();
            Vehicle.RegistrationNumber = textBoxRegistrationNumber.Text.Trim().ToUpper();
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
