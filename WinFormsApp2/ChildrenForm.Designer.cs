namespace WinFormsApp2
{
    partial class ChildrenForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvChildren;
        private System.Windows.Forms.DataGridView dgvLinks;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnAddChild;
        private System.Windows.Forms.Button btnDeleteChild;
        private System.Windows.Forms.Button btnLink;
        private System.Windows.Forms.Button btnUnlink;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Label lblChildren;
        private System.Windows.Forms.Label lblLinks;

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
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnUnlink = new System.Windows.Forms.Button();
            this.btnLink = new System.Windows.Forms.Button();
            this.btnDeleteChild = new System.Windows.Forms.Button();
            this.btnAddChild = new System.Windows.Forms.Button();

            this.lblChildren = new System.Windows.Forms.Label();
            this.lblLinks = new System.Windows.Forms.Label();

            this.dgvChildren = new System.Windows.Forms.DataGridView();
            this.dgvLinks = new System.Windows.Forms.DataGridView();

            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinks)).BeginInit();
            this.SuspendLayout();

            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnUnlink);
            this.panelTop.Controls.Add(this.btnLink);
            this.panelTop.Controls.Add(this.btnDeleteChild);
            this.panelTop.Controls.Add(this.btnAddChild);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Padding = new System.Windows.Forms.Padding(10);
            this.panelTop.Size = new System.Drawing.Size(1100, 60);
            this.panelTop.TabIndex = 0;

            // 
            // btnAddChild
            // 
            this.btnAddChild.Location = new System.Drawing.Point(13, 13);
            this.btnAddChild.Name = "btnAddChild";
            this.btnAddChild.Size = new System.Drawing.Size(160, 34);
            this.btnAddChild.TabIndex = 0;
            this.btnAddChild.Text = "Добавить ребёнка";
            this.btnAddChild.UseVisualStyleBackColor = true;
            this.btnAddChild.Click += new System.EventHandler(this.btnAddChild_Click);

            // 
            // btnDeleteChild
            // 
            this.btnDeleteChild.Location = new System.Drawing.Point(179, 13);
            this.btnDeleteChild.Name = "btnDeleteChild";
            this.btnDeleteChild.Size = new System.Drawing.Size(160, 34);
            this.btnDeleteChild.TabIndex = 1;
            this.btnDeleteChild.Text = "Удалить ребёнка";
            this.btnDeleteChild.UseVisualStyleBackColor = true;
            this.btnDeleteChild.Click += new System.EventHandler(this.btnDeleteChild_Click);

            // 
            // btnLink
            // 
            this.btnLink.Location = new System.Drawing.Point(345, 13);
            this.btnLink.Name = "btnLink";
            this.btnLink.Size = new System.Drawing.Size(200, 34);
            this.btnLink.TabIndex = 2;
            this.btnLink.Text = "Привязать к сотруднику";
            this.btnLink.UseVisualStyleBackColor = true;
            this.btnLink.Click += new System.EventHandler(this.btnLink_Click);

            // 
            // btnUnlink
            // 
            this.btnUnlink.Location = new System.Drawing.Point(551, 13);
            this.btnUnlink.Name = "btnUnlink";
            this.btnUnlink.Size = new System.Drawing.Size(200, 34);
            this.btnUnlink.TabIndex = 3;
            this.btnUnlink.Text = "Отвязать (удалить связь)";
            this.btnUnlink.UseVisualStyleBackColor = true;
            this.btnUnlink.Click += new System.EventHandler(this.btnUnlink_Click);

            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(757, 13);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 34);
            this.btnRefresh.TabIndex = 4;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // lblChildren
            // 
            this.lblChildren.AutoSize = true;
            this.lblChildren.Location = new System.Drawing.Point(12, 70);
            this.lblChildren.Name = "lblChildren";
            this.lblChildren.Size = new System.Drawing.Size(131, 16);
            this.lblChildren.TabIndex = 1;
            this.lblChildren.Text = "Список детей (Child)";

            // 
            // dgvChildren
            // 
            this.dgvChildren.AllowUserToAddRows = false;
            this.dgvChildren.AllowUserToDeleteRows = false;
            this.dgvChildren.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChildren.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChildren.Location = new System.Drawing.Point(12, 90);
            this.dgvChildren.MultiSelect = false;
            this.dgvChildren.Name = "dgvChildren";
            this.dgvChildren.ReadOnly = true;
            this.dgvChildren.RowHeadersWidth = 51;
            this.dgvChildren.RowTemplate.Height = 24;
            this.dgvChildren.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvChildren.Size = new System.Drawing.Size(520, 520);
            this.dgvChildren.TabIndex = 2;

            // 
            // lblLinks
            // 
            this.lblLinks.AutoSize = true;
            this.lblLinks.Location = new System.Drawing.Point(560, 70);
            this.lblLinks.Name = "lblLinks";
            this.lblLinks.Size = new System.Drawing.Size(245, 16);
            this.lblLinks.TabIndex = 3;
            this.lblLinks.Text = "Связи EmployeeChildLink (родитель-ребёнок)";

            // 
            // dgvLinks
            // 
            this.dgvLinks.AllowUserToAddRows = false;
            this.dgvLinks.AllowUserToDeleteRows = false;
            this.dgvLinks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLinks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLinks.Location = new System.Drawing.Point(563, 90);
            this.dgvLinks.MultiSelect = false;
            this.dgvLinks.Name = "dgvLinks";
            this.dgvLinks.ReadOnly = true;
            this.dgvLinks.RowHeadersWidth = 51;
            this.dgvLinks.RowTemplate.Height = 24;
            this.dgvLinks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLinks.Size = new System.Drawing.Size(525, 520);
            this.dgvLinks.TabIndex = 4;

            // 
            // ChildrenForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 630);
            this.Controls.Add(this.dgvLinks);
            this.Controls.Add(this.lblLinks);
            this.Controls.Add(this.dgvChildren);
            this.Controls.Add(this.lblChildren);
            this.Controls.Add(this.panelTop);
            this.Name = "ChildrenForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Дети и связи с сотрудниками";
            this.Load += new System.EventHandler(this.ChildrenForm_Load);

            this.panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChildren)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLinks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}