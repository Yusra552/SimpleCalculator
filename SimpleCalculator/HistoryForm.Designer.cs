namespace SimpleCalculator
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listHistory = new System.Windows.Forms.ListBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // listHistory
            // 
            this.listHistory.Location = new System.Drawing.Point(30, 60);
            this.listHistory.Size = new System.Drawing.Size(300, 200);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(100, 25);
            this.lblTitle.Text = "Calculation History";
            // 
            // HistoryForm
            // 
            this.ClientSize = new System.Drawing.Size(370, 290);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.listHistory);
            this.Text = "History - Simple Calculator by Yusra";
            this.Load += new System.EventHandler(this.HistoryForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ListBox listHistory;
        private System.Windows.Forms.Label lblTitle;
    }
}
