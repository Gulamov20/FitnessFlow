using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class AddEditClientForm : Form
    {
        private readonly Client _editing;
        private readonly ClientRepository _repo;

        public AddEditClientForm(Client? client)
        {
            InitializeComponent();
            _repo = new ClientRepository();
            _editing = client;
            if (client != null)
            {
                Text = "Редактирование клиента";
                txtFullName.Text = client.FullName;
                txtPhone.Text = client.Phone;
                txtEmail.Text = client.Email;
                dtpRegistration.Value = client.RegistrationDate;
                chkActive.Checked = client.IsActive;
            }
            else
            {
                Text = "Добавление клиента";
                dtpRegistration.Value = DateTime.Today;
                chkActive.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Введите телефон.");
                return;
            }

            var client = new Client
            {
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                RegistrationDate = dtpRegistration.Value,
                IsActive = chkActive.Checked
            };

            if (_editing == null)
                _repo.Add(client);
            else
            {
                client.Id = _editing.Id;
                _repo.Update(client);
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}