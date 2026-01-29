namespace Payroll_project_1_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblName;
        private Label lblDept;
        private Label lblDesig;
        private Label lblSalary;
        private Label lblDOJ;

        private TextBox txtName;
        private TextBox txtDept;
        private TextBox txtDesig;
        private TextBox txtSalary;

        private DateTimePicker dtpDOJ;

        private Label lblDeductionTitle;
        private Label lblEmpId;
        private Label lblTax;
        private Label lblPF;
        private Label lblInsurance;

        private TextBox txtEmpId;
        private TextBox txtTax;
        private TextBox txtPF;
        private TextBox txtInsurance;

        private Button btnSaveDeduction;
        private Button btnSave;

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
            lblTitle = new Label();
            lblName = new Label();
            lblDept = new Label();
            lblDesig = new Label();
            lblSalary = new Label();
            lblDOJ = new Label();
            txtName = new TextBox();
            txtDept = new TextBox();
            txtDesig = new TextBox();
            txtSalary = new TextBox();
            dtpDOJ = new DateTimePicker();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(260, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(250, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Employee";
            // 
            // lblName
            // 
            lblName.Location = new Point(150, 80);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 23);
            lblName.TabIndex = 1;
            lblName.Text = "Name:";
            // 
            // lblDept
            // 
            lblDept.Location = new Point(150, 120);
            lblDept.Name = "lblDept";
            lblDept.Size = new Size(100, 23);
            lblDept.TabIndex = 3;
            lblDept.Text = "Department:";
            // 
            // lblDesig
            // 
            lblDesig.Location = new Point(150, 160);
            lblDesig.Name = "lblDesig";
            lblDesig.Size = new Size(100, 23);
            lblDesig.TabIndex = 5;
            lblDesig.Text = "Designation:";
            // 
            // lblSalary
            // 
            lblSalary.Location = new Point(150, 200);
            lblSalary.Name = "lblSalary";
            lblSalary.Size = new Size(100, 23);
            lblSalary.TabIndex = 7;
            lblSalary.Text = "Basic Salary:";
            // 
            // lblDOJ
            // 
            lblDOJ.Location = new Point(150, 240);
            lblDOJ.Name = "lblDOJ";
            lblDOJ.Size = new Size(100, 23);
            lblDOJ.TabIndex = 9;
            lblDOJ.Text = "Date of Joining:";
            lblDOJ.Click += lblDOJ_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(300, 80);
            txtName.Name = "txtName";
            txtName.Size = new Size(250, 27);
            txtName.TabIndex = 2;
            // 
            // txtDept
            // 
            txtDept.Location = new Point(300, 120);
            txtDept.Name = "txtDept";
            txtDept.Size = new Size(250, 27);
            txtDept.TabIndex = 4;
            // 
            // txtDesig
            // 
            txtDesig.Location = new Point(300, 160);
            txtDesig.Name = "txtDesig";
            txtDesig.Size = new Size(250, 27);
            txtDesig.TabIndex = 6;
            // 
            // txtSalary
            // 
            txtSalary.Location = new Point(300, 200);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(250, 27);
            txtSalary.TabIndex = 8;
            // 
            // dtpDOJ
            // 
            dtpDOJ.Location = new Point(300, 240);
            dtpDOJ.Name = "dtpDOJ";
            dtpDOJ.Size = new Size(250, 27);
            dtpDOJ.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(300, 300);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 35);
            btnSave.TabIndex = 11;
            btnSave.Text = "Save Employee";
            btnSave.Click += btnSave_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 422);
            Controls.Add(lblTitle);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblDept);
            Controls.Add(txtDept);
            Controls.Add(lblDesig);
            Controls.Add(txtDesig);
            Controls.Add(lblSalary);
            Controls.Add(txtSalary);
            Controls.Add(lblDOJ);
            Controls.Add(dtpDOJ);
            Controls.Add(btnSave);
            Name = "Form1";
            Text = "Employee Payroll System";
            ResumeLayout(false);
            PerformLayout();

            //// ================= DEDUCTIONS SECTION =================

            //// Title
            //lblDeductionTitle = new Label();
            //lblDeductionTitle.Text = "Add Employee Deductions";
            //lblDeductionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            //lblDeductionTitle.Location = new Point(260, 360);
            //lblDeductionTitle.Size = new Size(300, 30);

            //// Employee ID
            //lblEmpId = new Label();
            //lblEmpId.Text = "Employee ID:";
            //lblEmpId.Location = new Point(150, 410);

            //txtEmpId = new TextBox();
            //txtEmpId.Location = new Point(300, 410);
            //txtEmpId.Size = new Size(250, 27);

            //// Tax
            //lblTax = new Label();
            //lblTax.Text = "Tax:";
            //lblTax.Location = new Point(150, 450);

            //txtTax = new TextBox();
            //txtTax.Location = new Point(300, 450);
            //txtTax.Size = new Size(250, 27);

            //// PF
            //lblPF = new Label();
            //lblPF.Text = "PF:";
            //lblPF.Location = new Point(150, 490);

            //txtPF = new TextBox();
            //txtPF.Location = new Point(300, 490);
            //txtPF.Size = new Size(250, 27);

            //// Insurance
            //lblInsurance = new Label();
            //lblInsurance.Text = "Insurance:";
            //lblInsurance.Location = new Point(150, 530);

            //txtInsurance = new TextBox();
            //txtInsurance.Location = new Point(300, 530);
            //txtInsurance.Size = new Size(250, 27);

            //// Save Deductions Button
            //btnSaveDeduction = new Button();
            //btnSaveDeduction.Text = "Save Deductions";
            //btnSaveDeduction.Location = new Point(300, 580);
            //btnSaveDeduction.Size = new Size(150, 35);
            //btnSaveDeduction.Click += btnSaveDeduction_Click;

            //// Add controls
            //Controls.Add(lblDeductionTitle);
            //Controls.Add(lblEmpId);
            //Controls.Add(txtEmpId);
            //Controls.Add(lblTax);
            //Controls.Add(txtTax);
            //Controls.Add(lblPF);
            //Controls.Add(txtPF);
            //Controls.Add(lblInsurance);
            //Controls.Add(txtInsurance);
            //Controls.Add(btnSaveDeduction);

        }

        #endregion
    }
}
