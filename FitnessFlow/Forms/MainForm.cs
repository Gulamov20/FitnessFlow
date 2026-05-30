using System;
using System.Windows.Forms;
using FitnessFlow.Models;
using FitnessFlow.Data;

namespace FitnessFlow.Forms
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly ClientRepository _clientRepo;
        private readonly MembershipRepository _membershipRepo;
        private readonly VisitRepository _visitRepo;

        public MainForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
            _clientRepo = new ClientRepository();
            _membershipRepo = new MembershipRepository();
            _visitRepo = new VisitRepository();

            lblUserInfo.Text = $"{_currentUser.FullName} ({_currentUser.RoleName})";
            lblGreeting.Text = $"Добро пожаловать, {_currentUser.FullName}!";
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss");
            ConfigureMenuByRole();
            LoadStatistics();
        }

        private void ConfigureMenuByRole()
        {
            bool isAdmin = _currentUser.RoleName == "admin";
            adminMenu.Visible = isAdmin;
        }

        private void LoadStatistics()
        {
            try
            {
                var clients = _clientRepo.GetAll("");
                var memberships = _membershipRepo.GetAll(false);
                var visits = _visitRepo.GetAll(null, null);

                lblClientsCount.Text = clients.Count.ToString();
                lblMembershipsCount.Text = memberships.Count.ToString();
                lblVisitsCount.Text = visits.Count.ToString();
            }
            catch
            {
                lblClientsCount.Text = "0";
                lblMembershipsCount.Text = "0";
                lblVisitsCount.Text = "0";
            }
        }

        private void clientsMenuItem_Click(object sender, EventArgs e)
        {
            new ClientsForm(_currentUser).ShowDialog();
            LoadStatistics();
        }

        private void membershipsMenuItem_Click(object sender, EventArgs e)
        {
            new MembershipsForm(_currentUser).ShowDialog();
            LoadStatistics();
        }

        private void visitsMenuItem_Click(object sender, EventArgs e)
        {
            new VisitsForm(_currentUser).ShowDialog();
            LoadStatistics();
        }

        private void usersMenuItem_Click(object sender, EventArgs e)
        {
            new UsersForm().ShowDialog();
        }

        private void loginAttemptsMenuItem_Click(object sender, EventArgs e)
        {
            new LoginAttemptsForm().ShowDialog();
        }

        private void logoutMenuItem_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            Close();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }
    }
}