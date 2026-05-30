namespace FitnessFlow.Forms
{
    partial class AddEditMembershipForm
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
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDays = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            this.SuspendLayout();

            this.panelMain.BackColor = System.Drawing.Color.FromArgb(45, 45, 48);
            this.panelMain.Controls.Add(this.btnCancel);
            this.panelMain.Controls.Add(this.btnSave);
            this.panelMain.Controls.Add(this.chkActive);
            this.panelMain.Controls.Add(this.numPrice);
            this.panelMain.Controls.Add(this.numDays);
            this.panelMain.Controls.Add(this.txtName);
            this.panelMain.Controls.Add(this.lblPrice);
            this.panelMain.Controls.Add(this.lblDays);
            this.panelMain.Controls.Add(this.lblName);
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Location = new System.Drawing.Point(0, 0);
            this.panelMain.Size = new System.Drawing.Size(450, 320);
            this.panelMain.TabIndex = 0;

            this.lblName.AutoSize = true;
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(30, 30);
            this.lblName.Text = "Название:";
            this.txtName.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.ForeColor = System.Drawing.Color.White;
            this.txtName.Location = new System.Drawing.Point(150, 27);
            this.txtName.Size = new System.Drawing.Size(250, 27);

            this.lblDays.AutoSize = true;
            this.lblDays.ForeColor = System.Drawing.Color.White;
            this.lblDays.Location = new System.Drawing.Point(30, 70);
            this.lblDays.Text = "Срок (дней):";
            this.numDays.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.numDays.ForeColor = System.Drawing.Color.White;
            this.numDays.Location = new System.Drawing.Point(150, 67);
            this.numDays.Minimum = 1;
            this.numDays.Maximum = 3650;
            this.numDays.Size = new System.Drawing.Size(120, 27);

            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.White;
            this.lblPrice.Location = new System.Drawing.Point(30, 110);
            this.lblPrice.Text = "Цена (руб):";
            this.numPrice.BackColor = System.Drawing.Color.FromArgb(60, 60, 65);
            this.numPrice.ForeColor = System.Drawing.Color.White;
            this.numPrice.Location = new System.Drawing.Point(150, 107);
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Maximum = 1000000;
            this.numPrice.Size = new System.Drawing.Size(120, 27);

            this.chkActive.AutoSize = true;
            this.chkActive.ForeColor = System.Drawing.Color.White;
            this.chkActive.Location = new System.Drawing.Point(150, 150);
            this.chkActive.Text = "Активен";

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(150, 200);
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(80, 80, 90);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(280, 200);
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(32, 32, 32);
            this.ClientSize = new System.Drawing.Size(450, 320);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AddEditMembershipForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Абонемент";
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.Label lblName;
    }
}