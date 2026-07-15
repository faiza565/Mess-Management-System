using System;
using System.Drawing;
using System.ComponentModel;  // add this
using System.Windows.Forms;

namespace OOPS_project
{
    public class DayBoxPanel : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Date { get; set; }
        public int Breakfast { get; private set; }
        public int Lunch { get; private set; }
        public int Dinner { get; private set; }
        private Label lblDate;

        public DayBoxPanel()
        {
            this.Size = new Size(70, 70);
            this.BorderStyle = BorderStyle.FixedSingle;
            lblDate = new Label();
            lblDate.AutoSize = false;
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            lblDate.Dock = DockStyle.Fill;
            lblDate.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.Controls.Add(lblDate);
        }

        public void SetMeals(int breakfast, int lunch, int dinner)
        {
            Breakfast = breakfast;
            Lunch = lunch;
            Dinner = dinner;
            UpdateColor();
        }

        private void UpdateColor()
        {
            int count = Breakfast + Lunch + Dinner;
            if (count == 3) this.BackColor = Color.LimeGreen;
            else if (count == 2) this.BackColor = Color.Gold;
            else if (count == 1) this.BackColor = Color.Orange;
            else this.BackColor = Color.Tomato;
        }

        public void SetDate(DateTime date)
        {
            Date = date;
            lblDate.Text = date.Day.ToString();
        }
    }
}