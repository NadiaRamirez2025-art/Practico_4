using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Practico4
{
    public partial class Formulario4 : Form
    {
        public Formulario4()
        {
            InitializeComponent();
            InicializarChart();
        }

        private void InicializarChart()
        {
            chart1.Series.Clear();
            chart1.ChartAreas[0].AxisX.Title = "Números";
            chart1.ChartAreas[0].AxisY.Title = "Valores";
        }
        private void btnGenerarFuncion_Click(object sender, EventArgs e)
        {
            int desde = int.Parse(txtDesde.Text);   
            int hasta = int.Parse(txtHasta.Text);  

            txtResultado.Clear();

            while (desde <= hasta)
            {
                txtResultado.AppendText(desde.ToString() + Environment.NewLine);
                desde++;
            }
           

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void GraficarNumeros()
        {
            int desde = int.Parse(txtDesde.Text);
            int hasta = int.Parse(txtHasta.Text);

            if (!int.TryParse(txtDesde.Text, out desde) || !int.TryParse(txtHasta.Text, out hasta))
            {
                MessageBox.Show("Ingrese números enteros válidos.");
                return;
            }
            txtResultado.Clear();
            chart1.Series.Clear();

            if (checkBox1.Checked)
                AgregarSerie("Pares", desde, hasta, n => n % 2 == 0, Color.Blue);

            if (checkBox2.Checked)
                AgregarSerie("Impares", desde, hasta, n => n % 2 != 0, Color.Red);

            if (checkBox3.Checked)
                AgregarSerie("Primos", desde, hasta, EsPrimo, Color.Green);
        }

        private void AgregarSerie(string nombre, int desde, int hasta, Func<int, bool> filtro, Color color)
        {
            var serie = chart1.Series.Add(nombre);
            serie.ChartType = SeriesChartType.Column; // se puede cambiar a Line, Point, etc.
            serie.Color = color;

            for (int i = desde; i <= hasta; i++)
            {
                if (filtro(i))
                {
                    serie.Points.AddXY(i, i);
                    txtResultado.AppendText(i.ToString() + Environment.NewLine);
                }
            }
        }


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            int desde = int.Parse(txtDesde.Text);  
            int hasta = int.Parse(txtHasta.Text);

            if (int.TryParse(txtDesde.Text, out desde) && int.TryParse(txtHasta.Text, out hasta))
            {
                txtResultado.Clear(); 

                while (desde <= hasta)
                {
                    if (desde % 2 == 0) 
                    {
                        txtResultado.AppendText(desde.ToString() + Environment.NewLine);
                    }
                    desde++;
                }
            }

            GraficarNumeros();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            int desde = int.Parse(txtDesde.Text);   
            int hasta = int.Parse(txtHasta.Text);

            if (int.TryParse(txtDesde.Text, out desde) && int.TryParse(txtHasta.Text, out hasta))
            {
                txtResultado.Clear(); 

                while (desde <= hasta)
                {
                    if (desde % 2 != 0) 
                    {
                        txtResultado.AppendText(desde.ToString() + Environment.NewLine);
                    }
                    desde++;
                }
            }
            GraficarNumeros();

        }
        bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(numero); i++)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            int desde = int.Parse(txtDesde.Text);
            int hasta = int.Parse(txtHasta.Text);
            if (int.TryParse(txtDesde.Text, out desde) && int.TryParse(txtHasta.Text, out hasta))
            {
                txtResultado.Clear(); 

                while (desde <= hasta)
                {
                    if (EsPrimo(desde))
                    {
                        txtResultado.AppendText(desde.ToString() + Environment.NewLine);
                    }
                    desde++;
                }
            }
            GraficarNumeros();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void txtDesde_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtHasta_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; 
            }
        }

        private void txtHasta_TextChanged(object sender, EventArgs e)
        {
            
            if (int.TryParse(txtDesde.Text, out int desde) && int.TryParse(txtHasta.Text, out int hasta))
            {
                if (hasta < desde)
                {
                    MessageBox.Show("Error: el valor 'Hasta' debe ser mayor que 'Desde'.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHasta.Focus();
                }
               
            }
        }
    }





}
