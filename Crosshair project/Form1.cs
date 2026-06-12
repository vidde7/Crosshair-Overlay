namespace Crosshair_project
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();

            states.Is_Overlay_Visible = true;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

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
    }
}
