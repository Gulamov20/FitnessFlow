using System;
using System.Windows.Forms;
using FitnessFlow.Data;
using FitnessFlow.Models;

namespace FitnessFlow.Forms
{
    public partial class AddEditMembershipForm : Form
    {
        private readonly Membership _editing;
        private readonly MembershipRepository _repo;

        public AddEditMembershipForm(Membership? membership)
        {
            InitializeComponent();
            _repo = new MembershipRepository();
            _editing = membership;
            if (membership != null)
            {
                Text = "Редактирование абонемента";
                txtName.Text = membership.Name;
                numDays.Value = membership.DurationDays;
                numPrice.Value = membership.Price;
                chkActive.Checked = membership.IsActive;
            }
            else
            {
                Text = "Добавление абонемента";
                chkActive.Checked = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название.");
                return;
            }
            if (numDays.Value <= 0)
            {
                MessageBox.Show("Срок должен быть больше 0.");
                return;
            }

            var item = new Membership
            {
                Name = txtName.Text.Trim(),
                DurationDays = (int)numDays.Value,
                Price = numPrice.Value,
                IsActive = chkActive.Checked
            };

            if (_editing == null)
                _repo.Add(item);
            else
            {
                item.Id = _editing.Id;
                _repo.Update(item);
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