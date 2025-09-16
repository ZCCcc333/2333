namespace WinFormsApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text = "¬õ";
            pictureBox1.BackColor = Color.Red;
            pictureBox1.BackgroundImage = Properties.Resources.¬õ;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "2333";

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            label1.Text = "ºñ";
            pictureBox1.BackColor = Color.Green;
            pictureBox1.BackgroundImage = Properties.Resources.ºñ;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text = "¶À";
            pictureBox1.BackColor = Color.Yellow;
            pictureBox1.BackgroundImage = Properties.Resources.¶À;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

      

