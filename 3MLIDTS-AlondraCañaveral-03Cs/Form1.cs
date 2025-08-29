using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AlondraCañaveral_03Cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {

            MessageBox.Show("Presiono el boton LIMPIAR");
            // txCelcius.Text = "0.0";
            //txtFarenheit.Text = "0.0";
            //txtKelcin.Text = "0.0";

            txCelsius.Clear();
            txtKelvin.Clear();
            txtFarenheit.Clear();
        }

        private void btnCalcular_Click_1(object sender, EventArgs e)
        {

            // MessageBox.Show("Presiono el boton CALCULAR");
            if (txCelsius.Text != "" || txtFarenheit.Text != "" || txtKelvin.Text != "")
            {
                //MessageBox.Show("Celcius");
                if (!string.IsNullOrEmpty(txCelsius.Text))
                {
                    MessageBox.Show("Celcius");
                    float Ce = float.Parse(txCelsius.Text); //Obtenemos el valor de los TXT
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    txtFarenheit.Text = Fa.ToString();

                    float Ke = Ce + 273.15f;
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtFarenheit.Text))
                {
                    MessageBox.Show("Farenheit");
                    float fa = float.Parse(txtFarenheit.Text);
                    float Ce = (fa - 32) * 5.0f / 9.0f;
                    txCelsius.Text = Ce.ToString();
                    float Ke = Ce + 273.15f;
                    txtKelvin.Text = Ke.ToString();
                }
                else if (!string.IsNullOrEmpty(txtKelvin.Text))
                {
                    MessageBox.Show("Kelvin");
                    float ke = float.Parse(txtKelvin.Text);
                    float Ce = (ke - 273.15f);
                    txCelsius.Text = Ce.ToString();
                    float Fa = (Ce * 9.0f / 5.0f) + 32;
                    txtFarenheit.Text = Fa.ToString();
                }
            }
            else
            {
                MessageBox.Show("Ingrese valores para el calculo de la temperatura");
            }
        }
    }
}