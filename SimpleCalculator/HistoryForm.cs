using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            listHistory.Items.Clear();
            foreach (var entry in CalculatorData.History)
            {
                listHistory.Items.Add(entry);
            }
        }
    }
}
