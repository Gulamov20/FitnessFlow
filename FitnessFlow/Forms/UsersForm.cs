using System;
using System.Data;
using System.Windows.Forms;
using FitnessFlow.Data;

namespace FitnessFlow.Forms
{
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var dt = new DataTable();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT u.Id, u.Login, u.FullName, r.Name as Role, u.IsActive, u.CreatedAt
                FROM Users u
                JOIN Roles r ON r.Id = u.RoleId
                ORDER BY u.Id";
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            dataGridView.DataSource = dt;
            dataGridView.Columns["Id"].Visible = false;
            dataGridView.Columns["Login"].HeaderText = "Логин";
            dataGridView.Columns["FullName"].HeaderText = "ФИО";
            dataGridView.Columns["Role"].HeaderText = "Роль";
            dataGridView.Columns["IsActive"].HeaderText = "Активен";
            dataGridView.Columns["CreatedAt"].HeaderText = "Дата создания";
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadUsers();

        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["Id"].Value);
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Users SET IsActive = 0 WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadUsers();
        }

        private void btnUnblock_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;
            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["Id"].Value);
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "UPDATE Users SET IsActive = 1 WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            LoadUsers();
        }
    }
}