namespace WinFormsApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvEmployees;
        private System.Windows.Forms.Panel panelButtons;

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnPhoto;
        private System.Windows.Forms.Button btnAudit;

        private System.Windows.Forms.Button btnChildren;
        private System.Windows.Forms.Button btnStatuses;
        private System.Windows.Forms.Button btnEmployeePositions;

        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnPositions;
        private System.Windows.Forms.Button btnEmployeeCard;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvEmployees = new System.Windows.Forms.DataGridView();
            this.panelButtons = new System.Windows.Forms.Panel();

            this.btnLoad = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnPhoto = new System.Windows.Forms.Button();
            this.btnAudit = new System.Windows.Forms.Button();

            this.btnChildren = new System.Windows.Forms.Button();
            this.btnStatuses = new System.Windows.Forms.Button();
            this.btnEmployeePositions = new System.Windows.Forms.Button();

            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnPositions = new System.Windows.Forms.Button();
            this.btnEmployeeCard = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();

            // 
            // dgvEmployees
            // 
            this.dgvEmployees.AllowUserToAddRows = false;
            this.dgvEmployees.AllowUserToDeleteRows = false;
            this.dgvEmployees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEmployees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmployees.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvEmployees.Location = new System.Drawing.Point(0, 0);
            this.dgvEmployees.MultiSelect = false;
            this.dgvEmployees.Name = "dgvEmployees";
            this.dgvEmployees.ReadOnly = true;
            this.dgvEmployees.RowHeadersWidth = 51;
            this.dgvEmployees.RowTemplate.Height = 24;
            this.dgvEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployees.Size = new System.Drawing.Size(1100, 360);
            this.dgvEmployees.TabIndex = 0;

            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnEmployeeCard);
            this.panelButtons.Controls.Add(this.btnPositions);
            this.panelButtons.Controls.Add(this.btnDepartments);
            this.panelButtons.Controls.Add(this.btnEmployeePositions);
            this.panelButtons.Controls.Add(this.btnStatuses);
            this.panelButtons.Controls.Add(this.btnChildren);
            this.panelButtons.Controls.Add(this.btnAudit);
            this.panelButtons.Controls.Add(this.btnPhoto);
            this.panelButtons.Controls.Add(this.btnDelete);
            this.panelButtons.Controls.Add(this.btnEdit);
            this.panelButtons.Controls.Add(this.btnAdd);
            this.panelButtons.Controls.Add(this.btnLoad);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelButtons.Location = new System.Drawing.Point(0, 360);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Padding = new System.Windows.Forms.Padding(10);
            this.panelButtons.Size = new System.Drawing.Size(1100, 220);
            this.panelButtons.TabIndex = 1;

            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(13, 13);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(160, 40);
            this.btnLoad.TabIndex = 0;
            this.btnLoad.Text = "Обновить";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);

            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(179, 13);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(160, 40);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(345, 13);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(160, 40);
            this.btnEdit.TabIndex = 2;
            this.btnEdit.Text = "Изменить";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(511, 13);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(160, 40);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Удалить";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // 
            // btnPhoto
            // 
            this.btnPhoto.Location = new System.Drawing.Point(677, 13);
            this.btnPhoto.Name = "btnPhoto";
            this.btnPhoto.Size = new System.Drawing.Size(200, 40);
            this.btnPhoto.TabIndex = 4;
            this.btnPhoto.Text = "Загрузить фото";
            this.btnPhoto.UseVisualStyleBackColor = true;
            this.btnPhoto.Click += new System.EventHandler(this.btnPhoto_Click);

            // 
            // btnAudit
            // 
            this.btnAudit.Location = new System.Drawing.Point(883, 13);
            this.btnAudit.Name = "btnAudit";
            this.btnAudit.Size = new System.Drawing.Size(200, 40);
            this.btnAudit.TabIndex = 5;
            this.btnAudit.Text = "Аудит";
            this.btnAudit.UseVisualStyleBackColor = true;
            this.btnAudit.Click += new System.EventHandler(this.btnAudit_Click);

            // 
            // btnChildren
            // 
            this.btnChildren.Location = new System.Drawing.Point(13, 70);
            this.btnChildren.Name = "btnChildren";
            this.btnChildren.Size = new System.Drawing.Size(160, 40);
            this.btnChildren.TabIndex = 6;
            this.btnChildren.Text = "Дети";
            this.btnChildren.UseVisualStyleBackColor = true;
            this.btnChildren.Click += new System.EventHandler(this.btnChildren_Click);

            // 
            // btnStatuses
            // 
            this.btnStatuses.Location = new System.Drawing.Point(179, 70);
            this.btnStatuses.Name = "btnStatuses";
            this.btnStatuses.Size = new System.Drawing.Size(160, 40);
            this.btnStatuses.TabIndex = 7;
            this.btnStatuses.Text = "Статусы";
            this.btnStatuses.UseVisualStyleBackColor = true;
            this.btnStatuses.Click += new System.EventHandler(this.btnStatuses_Click);

            // 
            // btnEmployeePositions
            // 
            this.btnEmployeePositions.Location = new System.Drawing.Point(345, 70);
            this.btnEmployeePositions.Name = "btnEmployeePositions";
            this.btnEmployeePositions.Size = new System.Drawing.Size(160, 40);
            this.btnEmployeePositions.TabIndex = 8;
            this.btnEmployeePositions.Text = "Назначения";
            this.btnEmployeePositions.UseVisualStyleBackColor = true;
            this.btnEmployeePositions.Click += new System.EventHandler(this.btnEmployeePositions_Click);

            // 
            // btnDepartments
            // 
            this.btnDepartments.Location = new System.Drawing.Point(511, 70);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Size = new System.Drawing.Size(160, 40);
            this.btnDepartments.TabIndex = 9;
            this.btnDepartments.Text = "Отделы";
            this.btnDepartments.UseVisualStyleBackColor = true;
            this.btnDepartments.Click += new System.EventHandler(this.btnDepartments_Click);

            // 
            // btnPositions
            // 
            this.btnPositions.Location = new System.Drawing.Point(677, 70);
            this.btnPositions.Name = "btnPositions";
            this.btnPositions.Size = new System.Drawing.Size(160, 40);
            this.btnPositions.TabIndex = 10;
            this.btnPositions.Text = "Должности";
            this.btnPositions.UseVisualStyleBackColor = true;
            this.btnPositions.Click += new System.EventHandler(this.btnPositions_Click);

            // 
            // btnEmployeeCard
            // 
            this.btnEmployeeCard.Location = new System.Drawing.Point(843, 70);
            this.btnEmployeeCard.Name = "btnEmployeeCard";
            this.btnEmployeeCard.Size = new System.Drawing.Size(240, 40);
            this.btnEmployeeCard.TabIndex = 11;
            this.btnEmployeeCard.Text = "Карточка сотрудника";
            this.btnEmployeeCard.UseVisualStyleBackColor = true;
            this.btnEmployeeCard.Click += new System.EventHandler(this.btnEmployeeCard_Click);

            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 580);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.dgvEmployees);
            this.Name = "MainForm";
            this.Text = "Отдел кадров — CourseW";
            this.Load += new System.EventHandler(this.MainForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployees)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion
    }
}
