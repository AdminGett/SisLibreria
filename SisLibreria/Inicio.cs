using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SisLibreria
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            VentaLibro abiertoVenta = Application.OpenForms.OfType<VentaLibro>().FirstOrDefault();

            if (abiertoVenta != null)
            {
                if (abiertoVenta.WindowState == FormWindowState.Maximized)
                    abiertoVenta.WindowState = FormWindowState.Normal;

                abiertoVenta.BringToFront();
                abiertoVenta.Focus();
            }
            else
            {
                VentaLibro ventaLibro = new VentaLibro();
                ventaLibro.Show();
            }
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 abiertoFM1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();

            if (abiertoFM1 != null)
            {
                if (abiertoFM1.WindowState == FormWindowState.Maximized)
                    abiertoFM1.WindowState = FormWindowState.Normal;

                abiertoFM1.BringToFront();
                abiertoFM1.Focus();
            }
            else
            {
                Form1 inicio = new Form1();
                inicio.Show();
            }
           

            // this.Hide();
        }

        private void Inicio_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            EmergenteOpciones abiertoOpciones = Application.OpenForms.OfType<EmergenteOpciones>().FirstOrDefault();

            if (abiertoOpciones != null)
            {
                if (abiertoOpciones.WindowState == FormWindowState.Maximized)
                    abiertoOpciones.WindowState = FormWindowState.Normal;

                abiertoOpciones.BringToFront();
                abiertoOpciones.Focus();
            }
            else
            {
                EmergenteOpciones opciones = new EmergenteOpciones();
                opciones.Show();
            }
        }
    }
}
