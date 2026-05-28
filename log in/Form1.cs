namespace log_in
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textusr.Text == "Guzaro" && textcontr.Text == "19")
            {
                this.Hide();
                Form3 app = new Form3();
                app.Show();
            }
            else
            {
                MessageBox.Show("datos incorrectos");
            }

        }
    }
}
