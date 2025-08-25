using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UC12_Calculadora
{
    public partial class Form1 : Form
    {
        double n1 = 0;
        double n2 = 0;
        double resultado = 0;
        string operacao = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0") {
                textBoxdisplay.Text += "1";
            } else
            {
                textBoxdisplay.Text = "1";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "2";
            }
            else
            {
                textBoxdisplay.Text = "2";
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "3";
            }
            else
            {
                textBoxdisplay.Text = "3";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "4";
            }
            else
            {
                textBoxdisplay.Text = "4";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "5";
            }
            else
            {
                textBoxdisplay.Text = "5";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "6";
            }
            else
            {
                textBoxdisplay.Text = "6";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "7";
            }
            else
            {
                textBoxdisplay.Text = "7";
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "8";
            }
            else
            {
                textBoxdisplay.Text = "8";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "9";
            }
            else
            {
                textBoxdisplay.Text = "9";
            }
        }

        private void button0_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text != "0")
            {
                textBoxdisplay.Text += "0";
            }
            else
            {
                textBoxdisplay.Text = "0";
            }
        }

        private void buttonvirgula_Click(object sender, EventArgs e)
        {
            if (!textBoxdisplay.Text.Contains(",")) {
                textBoxdisplay.Text += ",";
            }
        }

        private void buttonc_Click(object sender, EventArgs e)
        {
            textBoxdisplay.Text = "0";
            labeldisplay.Text = "";

            n1 = 0;
            n2 = 0;
            resultado = 0;
            operacao = string.Empty;
        }

        private void buttonsoma_Click(object sender, EventArgs e)
        {
            operacao = "+";
            n1 = Convert.ToDouble(textBoxdisplay.Text);
            textBoxdisplay.Text = "0";
            labeldisplay.Text = n1.ToString() + " + ";
        }

        private void buttonigual_Click(object sender, EventArgs e)
        {
            n2 = Convert.ToDouble(textBoxdisplay.Text);
            switch (operacao) 
            { 
                case "+":
                    labeldisplay.Text = labeldisplay.Text + n2.ToString() + " = ";
                    resultado = n1 + n2; 
                    break;

                case "-":
                    labeldisplay.Text = labeldisplay.Text + n2.ToString() + " = ";
                    resultado = n1 - n2;
                    break;
                case "*":
                    labeldisplay.Text = labeldisplay.Text + n2.ToString() + " = ";
                    resultado = n1 * n2;
                    break;
                case "/":
                    labeldisplay.Text = labeldisplay.Text + n2.ToString() + " = ";
                    resultado = n1 / n2;
                    break;
            }
            textBoxdisplay.Text = resultado.ToString();
        }

        private void buttonsub_Click(object sender, EventArgs e)
        {
            operacao = "-";
            n1 = Convert.ToDouble(textBoxdisplay.Text);
            textBoxdisplay.Text = "0";
            labeldisplay.Text = n1.ToString() + " - ";
        }

        private void buttonmulti_Click(object sender, EventArgs e)
        {
            operacao = "*";
            n1 = Convert.ToDouble(textBoxdisplay.Text);
            textBoxdisplay.Text = "0";
            labeldisplay.Text = n1.ToString() + " * ";

        }

        private void buttondiv_Click(object sender, EventArgs e)
        {
            operacao = "/";
            n1 = Convert.ToDouble(textBoxdisplay.Text);
            textBoxdisplay.Text = "0";
            labeldisplay.Text = n1.ToString() + " / ";
        }

        private void buttonce_Click(object sender, EventArgs e)
        {
            if (textBoxdisplay.Text.Length > 0)
            { 
                textBoxdisplay.Text = textBoxdisplay.Text.Substring(0, textBoxdisplay.Text.Length - 1);
                
            }
        }
    }
}
