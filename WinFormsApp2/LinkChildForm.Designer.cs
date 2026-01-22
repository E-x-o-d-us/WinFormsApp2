namespace WinFormsApp2
{
    partial class LinkChildForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.Label lblChild;

        private System.Windows.Forms.ComboBox cbEmployee;
        private System.Windows.Forms.ComboBox cbChild;

        private System.Windows.Forms.Button btnLink;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblEmployee = new System.Windows.Forms.Label();
            this.lblChild = new System.Windows.Forms.Label();
            this.cbEmployee = new System.Windows.Forms.ComboBox();
            this.cbChild = new System.Windows.Forms.ComboBox();
            this.btnLink = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(20, 25);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(86, 16);
            this.lblEmployee.TabIndex = 0;
            this.lblEmployee.Text = "Сотрудник:";

            // 
            // cbEmployee
            // 
            this.cbEmployee.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmployee.FormattingEnabled = true;
            this.cbEmployee.Location = new System.Drawing.Point(130, 22);
            this.cbEmployee.Name = "cbEmployee";
            this.cbEmployee.Size = new System.Drawing.Size(320, 24);
            this.cbEmployee.TabIndex = 1;

            // 
            // lblChild
            // 
            this.lblChild.AutoSize = true;
            this.lblChild.Location = new System.Drawing.Point(20, 65);
            this.lblChild.Name = "lblChild";
            this.lblChild.Size = new System.Drawing.Size(62, 16);
            this.lblChild.TabIndex = 2;
            this.lblChild.Text = "Ребёнок:";

            // 
            // cbChild
            // 
            this.cbChild.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbChild.FormattingEnabled = true;
            this.cbChild.Location = new System.Drawing.Point(130, 62);
            this.cbChild.Name = "cbChild";
            this.cbChild.Size = new System.Drawing.Size(320, 24);
            this.cbChild.TabIndex = 3;

            // 
            // btnLink
            // 
            this.btnLink.Location = new System.Drawing.Point(130, 110);
            this.btnLink.Name = "btnLink";
            this.btnLink.Size = new System.Drawing.Size(160, 38);
            this.btnLink.TabIndex = 4;
            this.btnLink.Text = "Привязать";
            this.btnLink.UseVisualStyleBackColor = true;
            this.btnLink.Click += new System.EventHandler(this.btnLink_Click);

            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(290, 110);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(160, 38);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            // 
            // LinkChildForm
            // 
            this.AcceptButton = this.btnLink;
            this.CancelButton = this.btnCancel;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 170);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnLink);
            this.Controls.Add(this.cbChild);
            this.Controls.Add(this.lblChild);
            this.Controls.Add(this.cbEmployee);
            this.Controls.Add(this.lblEmployee);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LinkChildForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Привязать ребёнка к сотруднику";
            this.Load += new System.EventHandler(this.LinkChildForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}