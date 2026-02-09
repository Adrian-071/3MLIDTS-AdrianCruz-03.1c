using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLIDTS_AdrianCruz_03._1c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (rbCelsius.Checked) 
            {
                txtCelcius.ReadOnly = false; 
                txtFahrenheit.ReadOnly = true; 
                txtKelvin.ReadOnly = true;

                if (!float.TryParse(txtCelcius.Text, out float celsius))
                {
                    MessageBox.Show("Ingrese un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; 
                }
                
                float fahrenheit = (celsius * 9.0f / 5.0f) + 32; 
                float kelvin = celsius + 273; 
                txtFahrenheit.Text = fahrenheit.ToString("0.00"); 
                txtKelvin.Text = kelvin.ToString("0.00");
            } 
            else if (rbFahrenheit.Checked) 
            {
                txtCelcius.ReadOnly = true;
                txtFahrenheit.ReadOnly = false;
                txtKelvin.ReadOnly = true; 
                if (!float.TryParse(txtFahrenheit.Text, out float fahrenheit)) 
                {
                    MessageBox.Show("Ingrese un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
                }
                float celsius = (fahrenheit - 32) * 5.0f / 9.0f;
                float kelvin = celsius + 273;
                txtCelcius.Text = celsius.ToString("0.00");
                txtKelvin.Text = kelvin.ToString("0.00"); 
            }
            else if (rbKelvin.Checked) 
            {
                txtCelcius.ReadOnly = true;
                txtFahrenheit.ReadOnly = true;
                txtKelvin.ReadOnly = false;
                if (!float.TryParse(txtKelvin.Text, out float kelvin))
                {
                    MessageBox.Show("Ingrese un número válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; 
                }
                float celsius = kelvin - 273;
                float fahrenheit = (celsius * 9.0f / 5.0f) + 32;
                txtCelcius.Text = celsius.ToString("0.00");
                txtFahrenheit.Text = fahrenheit.ToString("0.00");
            }
            else { MessageBox.Show("Seleccione una unidad de entrada (Celsius/Fahrenheit/Kelvin).", "Temperatura Seleccionada", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelcius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear(); 
            txtCelcius.ReadOnly = false; 
            txtFahrenheit.ReadOnly = false; 
            txtKelvin.ReadOnly = false;
            rbCelsius.Checked = false;
            rbFahrenheit.Checked = false; 
            rbKelvin.Checked = false;
        }

       
    }
}