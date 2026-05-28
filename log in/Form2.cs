using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace log_in
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            float Nota1 = float.Parse(textNota1.Text);
            float Nota2 = float.Parse(textNota2.Text);
            float Nota3 = float.Parse(textNota3.Text);
            float promedio = ((Nota1 + Nota2 + Nota3) / 3);
            MessageBox.Show("EL R// es" + promedio);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
