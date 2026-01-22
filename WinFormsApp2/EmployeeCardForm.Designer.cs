namespace WinFormsApp2
{
    partial class EmployeeCardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.ComboBox cbEmployee;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.PictureBox picPhoto;
        private System.Windows.Forms.Button btnLoadPhoto;

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabChildren;
        private System.Windows.Forms.TabPage tabAwards;
        private System.Windows.Forms.TabPage tabStatuses;
        private System.Windows.Forms.TabPage tabPositions;
        private System.Windows.Forms.TabPage tabExperience;

        private System.Windows.Forms.DataGridView dgvChildren;
        private System.Windows.Forms.DataGridView dgvAwards;
        private System.Windows.Forms.DataGridView dgvStatuses;
        private System.Windows.Forms.DataGridView dgvPositions;
        private System.Windows.Forms.DataGridView dgvExperience;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.cbEmployee = new System.Windows.Forms.ComboBox();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.picPhoto = new System.Windows.Forms.PictureBox();
            this.btnLoadPhoto = new System.Windows.Forms.Button();

            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabChildren = new System.Windows.Forms.TabPage();
            this.tabAwards = new System.Windows.Forms.TabPage();
            this.tabStatuses = new System.Windows.Forms.TabPage();
            this.tabPositions = new System.Windows.Forms.TabPage();
            this.tabExperience = new System.Windows.Forms.TabPage();

            this.dgvChildren = new System.Windows.Forms.DataGridView();
            this.dgvAwards = new System.Windows.Forms.DataGridView();
            this.dgvStatuses = new System.Windows.Forms.DataGridView();
            this.dgvPositions = new System.Windows.Forms.DataGridView();
            this.dgvExperience = new System.Windows.Forms.DataGridView();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).BeginInit();

            this.tabControl.SuspendLayout();
            this.tabChildren.SuspendLayout();
            this.tabAwards.SuspendLayout();
            this.tabStatuses.SuspendLayout();
            this.tabPositions.SuspendLayout();
            this.tabExperience.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAwards)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExperience)).BeginInit();

            this.SuspendLayout();

            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnLoadPhoto);
            this.panelTop.Controls.Add(this.picPhoto);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.cbEmployee);
            this.panelTop.Controls.Add(this.lblEmployee);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(1200, 120);
            this.panelTop.TabIndex = 0;

            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(13, 20);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(86, 16);
            this.lblEmployee.TabIndex = 0;
            this.lblEmployee.Text = "Сотрудник:";

            // 
            // cbEmployee
            // 
            this.cbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmployee.FormattingEnabled = true;
            this.cbEmployee.Location = new System.Drawing.Point(105, 17);
            this.cbEmployee.Name = "cbEmployee";
            this.cbEmployee.Size = new System.Drawing.Size(350, 24);
            this.cbEmployee.TabIndex = 1;
            this.cbEmployee.SelectedIndexChanged += new System.EventHandler(this.cbEmployee_SelectedIndexChanged);

            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(470, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(140, 30);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // picPhoto
            // 
            this.picPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPhoto.Location = new System.Drawing.Point(650, 10);
            this.picPhoto.Name = "picPhoto";
            this.picPhoto.Size = new System.Drawing.Size(90, 90);
            this.picPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPhoto.TabIndex = 3;
            this.picPhoto.TabStop = false;

            // 
            // btnLoadPhoto
            // 
            this.btnLoadPhoto.Location = new System.Drawing.Point(750, 35);
            this.btnLoadPhoto.Name = "btnLoadPhoto";
            this.btnLoadPhoto.Size = new System.Drawing.Size(170, 35);
            this.btnLoadPhoto.TabIndex = 4;
            this.btnLoadPhoto.Text = "Загрузить фото";
            this.btnLoadPhoto.UseVisualStyleBackColor = true;
            this.btnLoadPhoto.Click += new System.EventHandler(this.btnLoadPhoto_Click);

            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabChildren);
            this.tabControl.Controls.Add(this.tabAwards);
            this.tabControl.Controls.Add(this.tabStatuses);
            this.tabControl.Controls.Add(this.tabPositions);
            this.tabControl.Controls.Add(this.tabExperience);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 120);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1200, 580);
            this.tabControl.TabIndex = 1;

            // 
            // tabChildren
            // 
            this.tabChildren.Controls.Add(this.dgvChildren);
            this.tabChildren.Location = new System.Drawing.Point(4, 25);
            this.tabChildren.Name = "tabChildren";
            this.tabChildren.Padding = new System.Windows.Forms.Padding(3);
            this.tabChildren.Size = new System.Drawing.Size(1192, 551);
            this.tabChildren.TabIndex = 0;
            this.tabChildren.Text = "Дети";
            this.tabChildren.UseVisualStyleBackColor = true;

            // 
            // tabAwards
            // 
            this.tabAwards.Controls.Add(this.dgvAwards);
            this.tabAwards.Location = new System.Drawing.Point(4, 25);
            this.tabAwards.Name = "tabAwards";
            this.tabAwards.Padding = new System.Windows.Forms.Padding(3);
            this.tabAwards.Size = new System.Drawing.Size(1192, 551);
            this.tabAwards.TabIndex = 1;
            this.tabAwards.Text = "Награды";
            this.tabAwards.UseVisualStyleBackColor = true;

            // 
            // tabStatuses
            // 
            this.tabStatuses.Controls.Add(this.dgvStatuses);
            this.tabStatuses.Location = new System.Drawing.Point(4, 25);
            this.tabStatuses.Name = "tabStatuses";
            this.tabStatuses.Padding = new System.Windows.Forms.Padding(3);
            this.tabStatuses.Size = new System.Drawing.Size(1192, 551);
            this.tabStatuses.TabIndex = 2;
            this.tabStatuses.Text = "Статусы";
            this.tabStatuses.UseVisualStyleBackColor = true;

            // 
            // tabPositions
            // 
            this.tabPositions.Controls.Add(this.dgvPositions);
            this.tabPositions.Location = new System.Drawing.Point(4, 25);
            this.tabPositions.Name = "tabPositions";
            this.tabPositions.Padding = new System.Windows.Forms.Padding(3);
            this.tabPositions.Size = new System.Drawing.Size(1192, 551);
            this.tabPositions.TabIndex = 3;
            this.tabPositions.Text = "Назначения";
            this.tabPositions.UseVisualStyleBackColor = true;

            // 
            // tabExperience
            // 
            this.tabExperience.Controls.Add(this.dgvExperience);
            this.tabExperience.Location = new System.Drawing.Point(4, 25);
            this.tabExperience.Name = "tabExperience";
            this.tabExperience.Padding = new System.Windows.Forms.Padding(3);
            this.tabExperience.Size = new System.Drawing.Size(1192, 551);
            this.tabExperience.TabIndex = 4;
            this.tabExperience.Text = "Стаж";
            this.tabExperience.UseVisualStyleBackColor = true;

            // 
            // dgvChildren
            // 
            this.dgvChildren.AllowUserToAddRows = false;
            this.dgvChildren.AllowUserToDeleteRows = false;
            this.dgvChildren.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChildren.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChildren.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChildren.Location = new System.Drawing.Point(3, 3);
            this.dgvChildren.MultiSelect = false;
            this.dgvChildren.Name = "dgvChildren";
            this.dgvChildren.ReadOnly = true;
            this.dgvChildren.RowHeadersWidth = 51;
            this.dgvChildren.RowTemplate.Height = 24;
            this.dgvChildren.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChildren.Size = new System.Drawing.Size(1186, 545);
            this.dgvChildren.TabIndex = 0;

            // 
            // dgvAwards
            // 
            this.dgvAwards.AllowUserToAddRows = false;
            this.dgvAwards.AllowUserToDeleteRows = false;
            this.dgvAwards.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAwards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAwards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAwards.Location = new System.Drawing.Point(3, 3);
            this.dgvAwards.MultiSelect = false;
            this.dgvAwards.Name = "dgvAwards";
            this.dgvAwards.ReadOnly = true;
            this.dgvAwards.RowHeadersWidth = 51;
            this.dgvAwards.RowTemplate.Height = 24;
            this.dgvAwards.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAwards.Size = new System.Drawing.Size(1186, 545);
            this.dgvAwards.TabIndex = 0;

            // 
            // dgvStatuses
            // 
            this.dgvStatuses.AllowUserToAddRows = false;
            this.dgvStatuses.AllowUserToDeleteRows = false;
            this.dgvStatuses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatuses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatuses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatuses.Location = new System.Drawing.Point(3, 3);
            this.dgvStatuses.MultiSelect = false;
            this.dgvStatuses.Name = "dgvStatuses";
            this.dgvStatuses.ReadOnly = true;
            this.dgvStatuses.RowHeadersWidth = 51;
            this.dgvStatuses.RowTemplate.Height = 24;
            this.dgvStatuses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStatuses.Size = new System.Drawing.Size(1186, 545);
            this.dgvStatuses.TabIndex = 0;

            // 
            // dgvPositions
            // 
            this.dgvPositions.AllowUserToAddRows = false;
            this.dgvPositions.AllowUserToDeleteRows = false;
            this.dgvPositions.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPositions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPositions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPositions.Location = new System.Drawing.Point(3, 3);
            this.dgvPositions.MultiSelect = false;
            this.dgvPositions.Name = "dgvPositions";
            this.dgvPositions.ReadOnly = true;
            this.dgvPositions.RowHeadersWidth = 51;
            this.dgvPositions.RowTemplate.Height = 24;
            this.dgvPositions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPositions.Size = new System.Drawing.Size(1186, 545);
            this.dgvPositions.TabIndex = 0;

            // 
            // dgvExperience
            // 
            this.dgvExperience.AllowUserToAddRows = false;
            this.dgvExperience.AllowUserToDeleteRows = false;
            this.dgvExperience.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvExperience.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvExperience.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvExperience.Location = new System.Drawing.Point(3, 3);
            this.dgvExperience.MultiSelect = false;
            this.dgvExperience.Name = "dgvExperience";
            this.dgvExperience.ReadOnly = true;
            this.dgvExperience.RowHeadersWidth = 51;
            this.dgvExperience.RowTemplate.Height = 24;
            this.dgvExperience.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExperience.Size = new System.Drawing.Size(1186, 545);
            this.dgvExperience.TabIndex = 0;

            // 
            // EmployeeCardForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.panelTop);
            this.Name = "EmployeeCardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Карточка сотрудника";
            this.Load += new System.EventHandler(this.EmployeeCardForm_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPhoto)).EndInit();

            this.tabControl.ResumeLayout(false);
            this.tabChildren.ResumeLayout(false);
            this.tabAwards.ResumeLayout(false);
            this.tabStatuses.ResumeLayout(false);
            this.tabPositions.ResumeLayout(false);
            this.tabExperience.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAwards)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPositions)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExperience)).EndInit();

            this.ResumeLayout(false);
        }

        #endregion
    }
}