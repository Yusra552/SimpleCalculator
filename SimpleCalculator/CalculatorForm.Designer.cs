namespace SimpleCalculator
{
    partial class CalculatorForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtNum1 = new System.Windows.Forms.TextBox();
            this.txtNum2 = new System.Windows.Forms.TextBox();
            this.lblNum1 = new System.Windows.Forms.Label();
            this.lblNum2 = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSubtract = new System.Windows.Forms.Button();
            this.btnMultiply = new System.Windows.Forms.Button();
            this.btnDivide = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNum1
            // 
            this.txtNum1.Location = new System.Drawing.Point(140, 40);
            this.txtNum1.Size = new System.Drawing.Size(150, 20);
            // 
            // txtNum2
            // 
            this.txtNum2.Location = new System.Drawing.Point(140, 80);
            this.txtNum2.Size = new System.Drawing.Size(150, 20);
            // 
            // lblNum1
            // 
            this.lblNum1.AutoSize = true;
            this.lblNum1.Location = new System.Drawing.Point(70, 43);
            this.lblNum1.Text = "Number 1:";
            // 
            // lblNum2
            // 
            this.lblNum2.AutoSize = true;
            this.lblNum2.Location = new System.Drawing.Point(70, 83);
            this.lblNum2.Text = "Number 2:";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(130, 120);
            this.lblResult.Text = "Result:";
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(30, 160);
            this.btnAdd.Size = new System.Drawing.Size(80, 30);
            this.btnAdd.Text = "Add";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSubtract
            // 
            this.btnSubtract.Location = new System.Drawing.Point(120, 160);
            this.btnSubtract.Size = new System.Drawing.Size(80, 30);
            this.btnSubtract.Text = "Subtract";
            this.btnSubtract.Click += new System.EventHandler(this.btnSubtract_Click);
            // 
            // btnMultiply
            // 
            this.btnMultiply.Location = new System.Drawing.Point(210, 160);
            this.btnMultiply.Size = new System.Drawing.Size(80, 30);
            this.btnMultiply.Text = "Multiply";
            this.btnMultiply.Click += new System.EventHandler(this.btnMultiply_Click);
            // 
            // btnDivide
            // 
            this.btnDivide.Location = new System.Drawing.Point(300, 160);
            this.btnDivide.Size = new System.Drawing.Size(80, 30);
            this.btnDivide.Text = "Divide";
            this.btnDivide.Click += new System.EventHandler(this.btnDivide_Click);
            // 
            // btnHistory
            // 
            this.btnHistory.Location = new System.Drawing.Point(140, 210);
            this.btnHistory.Size = new System.Drawing.Size(120, 35);
            this.btnHistory.Text = "Show History";
            this.btnHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // CalculatorForm
            // 
            this.ClientSize = new System.Drawing.Size(420, 280);
            this.Controls.Add(this.txtNum1);
            this.Controls.Add(this.txtNum2);
            this.Controls.Add(this.lblNum1);
            this.Controls.Add(this.lblNum2);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSubtract);
            this.Controls.Add(this.btnMultiply);
            this.Controls.Add(this.btnDivide);
            this.Controls.Add(this.btnHistory);
            this.Text = "Simple Calculator by Yusra";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox txtNum1;
        private System.Windows.Forms.TextBox txtNum2;
        private System.Windows.Forms.Label lblNum1;
        private System.Windows.Forms.Label lblNum2;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSubtract;
        private System.Windows.Forms.Button btnMultiply;
        private System.Windows.Forms.Button btnDivide;
        private System.Windows.Forms.Button btnHistory;
    }
}
