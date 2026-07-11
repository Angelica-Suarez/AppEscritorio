using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppEscritorio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public bool esVocal(char c)
        {
            string vocales = "aeiou";
            return vocales.Contains(c);
            
           // return c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u';
        }
        public int contarVocales(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return 0;
            int count = 0;
            texto = texto.Trim();
            texto = texto.ToLower();
            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                if (esVocal(c))
                    count++;

            }

            return count;
        }
        public int contarPalabras(string texto)
        {
            /*if (string.IsNullOrEmpty(texto))
                return 0;
            texto = texto.Trim();
            string[] palabras = texto.Split(',');
            return palabras.Length;*/
            int count = 0;
            bool enPalabra = false;

            texto = texto.Trim();

            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];

                if (c != ' ' && c != '\t' && c != '\n' && c != '\r')
                {
                    if (!enPalabra)
                    {
                        count++;
                        enPalabra = true;
                    }
                }
                else
                {
                    enPalabra = false;
                }
            }

            return count;
        }
        public string contarCadenas(string texto)
        {
			 if (string.IsNullOrEmpty(texto))
				 return 0;
			
			 texto = texto.Trim();
			return texto.Length;
		}
		 
        public string invertirTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return "";

            string invertido = "";

            for (int i = texto.Length - 1; i >= 0; i--)
            {
                invertido += texto[i];
            }

            return invertido;
        }
        private void opcion1ToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void btnCalcular_Click(object sender, EventArgs e)
        {

            string valor1 = txt1.Text;

            string valor2 = txt2.Text;

            try
            {
                decimal d1 = Decimal.Parse(valor1);
                decimal d2 = Decimal.Parse(valor2);

                decimal promedio =(d1+d2)/2;
                MessageBox.Show($"El promedio es {promedio}");
            }
            catch (Exception ex) {

                MessageBox.Show(ex.Message);
            }
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn2_Click(object sender, EventArgs e)
        { 
            string texto = richTxt.Text;

            if (radioButton1.Checked)
            {
                int n = contarVocales(texto);
                MessageBox.Show($"Existen {n} vocales en el texto");
            }
            else if (radioButton2.Checked)
            {
                int n = contarPalabras(texto);
                MessageBox.Show($"Existen {n} palabras en el texto");
            }
            else if(radioButton3.Checked)
            {
                int n = contarCadenas(texto);
                MessageBox.Show($"Existen {n} cadenas en el texto");
            }
            else if (radioButton4.Checked)
            {
                string resultado = invertirTexto(texto);
                MessageBox.Show(resultado);
            }
        }
        private void mkBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
