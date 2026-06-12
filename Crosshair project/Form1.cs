namespace Crosshair_project
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();

            states.Is_Overlay_Visible = true;

        }

        Color outerspace = Color.FromArgb(27, 39, 39);
        Color mineralgreen = Color.FromArgb(60, 81, 72);
        Color asparagus = Color.FromArgb(107, 142, 78);
        Color greenspring = Color.FromArgb(178, 197, 178);
        Color geyser = Color.FromArgb(213, 221, 223);



        private void Form1_Load(object sender, EventArgs e)
        {
            BackColor = outerspace;
            groupBox1.BackColor = mineralgreen;
            checkBox1.ForeColor = greenspring;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (states.Is_Overlay_Visible)
            {
                Form2 form2 = new Form2();

                form2.Show();
                form2.TopMost = true;
                this.Hide();
            }
            else
            {
                Form2 form2 = new Form2();

                form2.Hide();
                this.Show();
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            states.Is_RightClick_Enabled = checkBox1.Checked;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
