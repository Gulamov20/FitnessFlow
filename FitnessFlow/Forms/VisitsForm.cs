using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class VisitsForm : Form
    {
        private readonly VisitRepository _repo;
        private readonly User _currentUser;
        private bool _canEdit => _currentUser.RoleName == "admin" || _currentUser.RoleName == "operator";

        public VisitsForm(User currentUser)
        {
            InitializeComponent();
            _repo = new VisitRepository();
            _currentUser = currentUser;
            if (!_canEdit)
            {
                btnAdd.Visible = false;
                btnDelete.Visible = false;
            }
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            LoadData();
        }

        private void LoadData()
        {
            DateTime? from = chkFilter.Checked ? dtpFrom.Value : (DateTime?)null;
            DateTime? to = chkFilter.Checked ? dtpTo.Value : (DateTime?)null;
            var list = _repo.GetAll(from, to);
            dataGridView.DataSource = list;
            dataGridView.Columns["Id"].Visible = false;
            dataGridView.Columns["ClientId"].Visible = false;
            dataGridView.Columns["MembershipId"].Visible = false;
            dataGridView.Columns["ClientName"].HeaderText = "Клиент";
            dataGridView.Columns["MembershipName"].HeaderText = "Абонемент";
            dataGridView.Columns["VisitDate"].HeaderText = "Дата посещения";
            dataGridView.Columns["ExpiryDate"].HeaderText = "Действителен до";
            dataGridView.Columns["IsValid"].HeaderText = "Действителен";
        }

        private void btnFilter_Click(object sender, EventArgs e) => LoadData();
        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddEditVisitForm(null);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is Visit selected)
            {
                if (MessageBox.Show("Удалить посещение?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(selected.Id);
                    LoadData();
                }
            }
            else MessageBox.Show("Выберите запись.", "Ошибка");
        }
    }
}