using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class ClientsForm : Form
    {
        private readonly ClientRepository _repo;
        private readonly User _currentUser;
        private bool _canEdit => _currentUser.RoleName == "admin" || _currentUser.RoleName == "operator";

        public ClientsForm(User currentUser)
        {
            InitializeComponent();
            _repo = new ClientRepository();
            _currentUser = currentUser;
            if (!_canEdit)
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
            LoadClients();
        }

        private void LoadClients()
        {
            var list = _repo.GetAll(txtSearch.Text.Trim());
            dataGridView.DataSource = list;
            dataGridView.Columns["Id"].Visible = false;
            dataGridView.Columns["FullName"].HeaderText = "ФИО";
            dataGridView.Columns["Phone"].HeaderText = "Телефон";
            dataGridView.Columns["Email"].HeaderText = "Email";
            dataGridView.Columns["RegistrationDate"].HeaderText = "Дата регистрации";
            dataGridView.Columns["IsActive"].HeaderText = "Активен";
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadClients();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddEditClientForm(null);
            if (form.ShowDialog() == DialogResult.OK) LoadClients();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is Client selected)
            {
                var form = new AddEditClientForm(selected);
                if (form.ShowDialog() == DialogResult.OK) LoadClients();
            }
            else MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is Client selected)
            {
                if (MessageBox.Show($"Удалить клиента {selected.FullName}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(selected.Id);
                    LoadClients();
                }
            }
            else MessageBox.Show("Выберите клиента.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}