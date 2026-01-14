namespace class_06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
			string fullName = textBox1.Text;

			personName p = new personName(fullName);

			textBox2.Text = p.title;
			textBox3.Text = p.firstName;
			textBox4.Text = p.lastName;
		}
    }
}
