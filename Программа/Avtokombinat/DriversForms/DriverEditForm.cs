using System;
using System.Windows.Forms;
using LibraryAvtokombinat.Models;

namespace Avtokombinat.DriversForms
{
    public partial class DriverEditForm : Form
    {
        public Driver Driver { get; private set; }

        public DriverEditForm(Driver driver = null)
        {
            InitializeComponent();

            if (driver == null)
            {
                Driver = new Driver();
                labelTitle.Text = "Добавление водителя";
            }
            else
            {
                Driver = new Driver
                {
                    Id = driver.Id,
                    FIO = driver.FIO,
                    Phone = driver.Phone
                };
                textBoxFullName.Text = Driver.FIO;
                maskedTextBoxPhone.Text = Driver.Phone;

                labelTitle.Text = "Редактирование водителя";
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxFullName.Text))
            {
                MessageBox.Show("Введите ФИО водителя.");
                return;
            }
            if (string.IsNullOrWhiteSpace(maskedTextBoxPhone.Text))
            {
                MessageBox.Show("Введите номер телефона.");
                return;
            }

            Driver.FIO = textBoxFullName.Text.Trim();
            Driver.Phone = maskedTextBoxPhone.Text.Trim();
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
