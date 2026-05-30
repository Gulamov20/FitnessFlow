using System;
using System.Data;
using System.Windows.Forms;
using FitnessFlow.Data;

namespace FitnessFlow.Forms
{
    public partial class LoginAttemptsForm : Form
    {
        public LoginAttemptsForm()
        {
            InitializeComponent();
            LoadLogs();
        }

        private void LoadLogs()
        {
            var dt = new DataTable();
            using var connection = DbConnectionFactory.Create();
            connection.Open();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, UserLogin, IsSuccess, Message, CreatedAt
                FROM LoginAttempts
                ORDER BY CreatedAt DESC
                LIMIT 200";
            using var reader = cmd.ExecuteReader();
            dt.Load(reader);
            dataGridView.DataSource = dt;
            dataGridView.Columns["Id"].Visible = false;
            dataGridView.Columns["UserLogin"].HeaderText = "Логин";
            dataGridView.Columns["IsSuccess"].HeaderText = "Успех";
            dataGridView.Columns["Message"].HeaderText = "Сообщение";
            dataGridView.Columns["CreatedAt"].HeaderText = "Дата и время";
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadLogs();
    }
}