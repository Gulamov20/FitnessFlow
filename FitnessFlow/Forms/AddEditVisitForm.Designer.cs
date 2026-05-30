namespace FitnessFlow.Forms
{
    partial class AddEditVisitForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelMain = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.chkValid = new System.Windows.Forms.CheckBox();
            this.txtExpiryDate = new System.Windows.Forms.TextBox();
            this.dtpVisitDate = new System.Windows.Forms.DateTimePicker();
            this.cmbMembership = new System.Windows.Forms.ComboBox();
            this.cmbClient = new System.Windows.Forms.ComboBox();
            this.lblExpiry = new System.Windows.Forms.Label();
            this.lblVisitDate = new System.Windows.Forms.Label();
            this.lblMembership = new System.Windows.Forms.Label();
            this.lblClient = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();

            this.panelMain.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelMain.Controls.Add(this.btnCancel);
            this.panelMain.Controls.Add(this.btnSave);
            this.panelMain.Controls.Add(this.chkValid);
            this.panelMain.Controls.Add(this.txtExpiryDate);
            this.panelMain.Controls.Add(this.dtpVisitDate);
            this.panelMain.Controls.Add(this.cmbMembership);
            this.panelMain.Controls.Add(this.cmbClient);
            this.panelMain.Controls.Add(this.lblExpiry);
            this.panelMain.Controls.Add(this.lblVisitDate);
            this.panelMain.Controls.Add(this.lblMembership);
            this.panelMain.Controls.Add(this.lblClient);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Size = new System.Drawing.Size(450, 350);

            this.lblClient.AutoSize = true;
            this.lblClient.ForeColor = System.Drawing.Color.White;
            this.lblClient.Location = new System.Drawing.Point(30, 30);
            this.lblClient.Text = "Клиент:";
            this.cmbClient.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClient.Location = new System.Drawing.Point(150, 27);
            this.cmbClient.Size = new System.Drawing.Size(250, 28);

            this.lblMembership.AutoSize = true;
            this.lblMembership.ForeColor = System.Drawing.Color.White;
            this.lblMembership.Location = new System.Drawing.Point(30, 70);
            this.lblMembership.Text = "Абонемент:";
            this.cmbMembership.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembership.Location = new System.Drawing.Point(150, 67);
            this.cmbMembership.Size = new System.Drawing.Size(250, 28);

            this.lblVisitDate.AutoSize = true;
            this.lblVisitDate.ForeColor = System.Drawing.Color.White;
            this.lblVisitDate.Location = new System.Drawing.Point(30, 110);
            this.lblVisitDate.Text = "Дата посещения:";
            this.dtpVisitDate.Location = new System.Drawing.Point(150, 107);
            this.dtpVisitDate.Size = new System.Drawing.Size(250, 27);
            this.dtpVisitDate.ValueChanged += new System.EventHandler(this.dtpVisitDate_ValueChanged);

            this.lblExpiry.AutoSize = true;
            this.lblExpiry.ForeColor = System.Drawing.Color.White;
            this.lblExpiry.Location = new System.Drawing.Point(30, 150);
            this.lblExpiry.Text = "Действителен до:";
            this.txtExpiryDate.ReadOnly = true;
            this.txtExpiryDate.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.txtExpiryDate.ForeColor = System.Drawing.Color.White;
            this.txtExpiryDate.Location = new System.Drawing.Point(150, 147);
            this.txtExpiryDate.Size = new System.Drawing.Size(250, 27);

            this.chkValid.AutoSize = true;
            this.chkValid.Enabled = false;
            this.chkValid.ForeColor = System.Drawing.Color.White;
            this.chkValid.Location = new System.Drawing.Point(150, 190);
            this.chkValid.Text = "Абонемент действителен";

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(150, 240);
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(80, 80, 90);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(280, 240);
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.ClientSize = new System.Drawing.Size(450, 350);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AddEditVisitForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Посещение";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkValid;
        private System.Windows.Forms.TextBox txtExpiryDate;
        private System.Windows.Forms.DateTimePicker dtpVisitDate;
        private System.Windows.Forms.ComboBox cmbMembership;
        private System.Windows.Forms.ComboBox cmbClient;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.Label lblVisitDate;
        private System.Windows.Forms.Label lblMembership;
        private System.Windows.Forms.Label lblClient;
    }
}