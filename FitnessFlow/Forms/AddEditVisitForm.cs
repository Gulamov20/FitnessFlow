using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class AddEditVisitForm : Form
    {
        private readonly Visit? _editing;
        private readonly VisitRepository _visitRepo;
        private readonly ClientRepository _clientRepo;
        private readonly MembershipRepository _membershipRepo;
        private List<Client> _clients;
        private List<Membership> _memberships;

        public AddEditVisitForm(Visit? visit)
        {
            InitializeComponent();
            _visitRepo = new VisitRepository();
            _clientRepo = new ClientRepository();
            _membershipRepo = new MembershipRepository();

            LoadComboBoxes();
            _editing = visit;
            if (visit != null)
            {
                Text = "Редактирование посещения";
                cmbClient.SelectedValue = visit.ClientId;
                cmbMembership.SelectedValue = visit.MembershipId;
                dtpVisitDate.Value = visit.VisitDate;
                txtExpiryDate.Text = visit.ExpiryDate?.ToShortDateString() ?? "";
                chkValid.Checked = visit.IsValid;
                cmbClient.Enabled = false;
                cmbMembership.Enabled = false;
            }
            else
            {
                Text = "Добавление посещения";
                dtpVisitDate.Value = DateTime.Today;
                cmbMembership.SelectedIndexChanged += CmbMembership_SelectedIndexChanged;
                UpdateExpiryAndValidity();
            }
        }

        private void LoadComboBoxes()
        {
            _clients = _clientRepo.GetAll("");
            _memberships = _membershipRepo.GetAll(onlyActive: true);

            cmbClient.DataSource = _clients;
            cmbClient.DisplayMember = "FullName";
            cmbClient.ValueMember = "Id";

            cmbMembership.DataSource = _memberships;
            cmbMembership.DisplayMember = "Name";
            cmbMembership.ValueMember = "Id";
        }

        private void CmbMembership_SelectedIndexChanged(object? sender, EventArgs e) => UpdateExpiryAndValidity();
        private void dtpVisitDate_ValueChanged(object sender, EventArgs e) => UpdateExpiryAndValidity();

        private void UpdateExpiryAndValidity()
        {
            if (cmbMembership.SelectedItem is Membership membership)
            {
                DateTime expiry = dtpVisitDate.Value.AddDays(membership.DurationDays);
                txtExpiryDate.Text = expiry.ToShortDateString();
                chkValid.Checked = expiry >= dtpVisitDate.Value;
            }
            else
            {
                txtExpiryDate.Text = "";
                chkValid.Checked = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedItem == null || cmbMembership.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента и абонемент.");
                return;
            }

            var membership = (Membership)cmbMembership.SelectedItem;
            DateTime visitDate = dtpVisitDate.Value;
            DateTime expiryDate = visitDate.AddDays(membership.DurationDays);
            bool isValid = expiryDate >= visitDate;

            if (!isValid)
            {
                MessageBox.Show("Абонемент недействителен на выбранную дату!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var visit = new Visit
            {
                ClientId = (int)cmbClient.SelectedValue,
                MembershipId = (int)cmbMembership.SelectedValue,
                VisitDate = visitDate,
                ExpiryDate = expiryDate,
                IsValid = isValid
            };

            if (_editing == null)
                _visitRepo.Add(visit);
            else
            {
                MessageBox.Show("Редактирование не поддерживается. Удалите и добавьте заново.", "Предупреждение");
                return;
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