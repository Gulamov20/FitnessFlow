using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class MembershipsForm : Form
    {
        private readonly MembershipRepository _repo;
        private readonly User _currentUser;
        private bool _canEdit => _currentUser.RoleName == "admin" || _currentUser.RoleName == "operator";

        public MembershipsForm(User currentUser)
        {
            InitializeComponent();
            _repo = new MembershipRepository();
            _currentUser = currentUser;
            if (!_canEdit)
            {
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
            }
            LoadData();
        }

        private void LoadData()
        {
            var list = _repo.Search(txtSearch.Text.Trim());
            dataGridView.DataSource = list;
            dataGridView.Columns["Id"].Visible = false;
            dataGridView.Columns["Name"].HeaderText = "Название";
            dataGridView.Columns["DurationDays"].HeaderText = "Срок (дней)";
            dataGridView.Columns["Price"].HeaderText = "Цена (руб)";
            dataGridView.Columns["IsActive"].HeaderText = "Активен";
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadData();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var form = new AddEditMembershipForm(null);
            if (form.ShowDialog() == DialogResult.OK) LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is Membership selected)
            {
                var form = new AddEditMembershipForm(selected);
                if (form.ShowDialog() == DialogResult.OK) LoadData();
            }
            else MessageBox.Show("Выберите абонемент.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow?.DataBoundItem is Membership selected)
            {
                if (MessageBox.Show($"Удалить абонемент {selected.Name}?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _repo.Delete(selected.Id);
                    LoadData();
                }
            }
            else MessageBox.Show("Выберите абонемент.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}