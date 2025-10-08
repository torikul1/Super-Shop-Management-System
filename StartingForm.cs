using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShopManagementSystem
{
    public partial class StartingForm : Form
    {
        public StartingForm()
        {
            InitializeComponent();
        }

        private void StartingForm_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Increase progress bar value
            progressBar1.Value += 2; // step size

            // When progress bar reaches 100%
            if (progressBar1.Value >= 100)
            {
                timer1.Stop(); // stop timer

                // Open Login Page
                LoginForm login = new LoginForm();
                login.Show();

                // Hide Starting Page
                this.Hide();
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;
            timer1.Start();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
