using System.Diagnostics.Eventing.Reader;

namespace Flaggbiblotek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (comboBox1.SelectedItem == "Svergie")
            {
                BackgroundImage = Properties.Resources.svergue;
                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                pictureBox3.Visible = true;
                pictureBox1.Image = Properties.Resources.svergiefolk;
                pictureBox2.Image = Properties.Resources.semla;
                pictureBox3.Image = Properties.Resources.kungen;
            }
            if (comboBox1.SelectedItem == "Tyskland")
            {
                BackgroundImage = Properties.Resources.tyskland1;
                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                pictureBox3.Visible = true;
                pictureBox1.Image = Properties.Resources.tyskland;
                pictureBox2.Image = Properties.Resources.frank;
                pictureBox3.Image = Properties.Resources.brezel;
            }
                if (comboBox1.SelectedItem == "england")
                {
                    BackgroundImage = Properties.Resources.flaggaengland;
                    pictureBox1.Visible = true;
                    pictureBox2.Visible = true;
                    pictureBox3.Visible = true;
                    pictureBox1.Image = Properties.Resources.bron;
                    pictureBox2.Image = Properties.Resources.kier;
                    pictureBox3.Image = Properties.Resources.stock;
                }
            
        }
        

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = false;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            pictureBox2.Visible = false;
        }
    }
}
