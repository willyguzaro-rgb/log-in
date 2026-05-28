using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace log_in
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void calculo_Click(object sender, EventArgs e)
        {
            float Nota1 = float.Parse(textNota1.Text);
            float Nota2 = float.Parse(textNota1.Text);
            float Nota3 = float.Parse(textNota1.Text);
            float Nota5 = float.Parse(textNota1.Text);
            float promedio = ((Nota1 + Nota2 + Nota3 + Nota5) / 4);
            MessageBox.Show("EL R// es " + promedio);


        }
    }
}
