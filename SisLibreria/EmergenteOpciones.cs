using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SisLibreria
{
    public partial class EmergenteOpciones : Form
    {
        public EmergenteOpciones()
        {
            InitializeComponent();
        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {
            GroupBox box = sender as GroupBox;

            Color colorFondo = box.Parent != null ? box.Parent.BackColor : this.BackColor;
            e.Graphics.Clear(colorFondo);
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnVenta_Click(object sender, EventArgs e)
        {
            RegistroLibro formAbierto = Application.OpenForms.OfType<RegistroLibro>().FirstOrDefault();

            if (formAbierto != null)
            {
                if (formAbierto.WindowState == FormWindowState.Minimized)
                    formAbierto.WindowState = FormWindowState.Normal;

                formAbierto.BringToFront();
                formAbierto.Focus();
            }
            else
            {
                RegistroLibro newLibro = new RegistroLibro();
                newLibro.Show();
            }
            //RegistroLibro NewLibro = new RegistroLibro();
            //NewLibro.Show();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnRAutor_Click(object sender, EventArgs e)
        {
            RegistroAutor NewAutor = new RegistroAutor();
            NewAutor.Show();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnNuevoGenero_Click(object sender, EventArgs e)
        {
            NuevoGenero Genero = new NuevoGenero();
            Genero.Show();

            DialogResult = DialogResult.OK;
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btnSistema_Click(object sender, EventArgs e)
        {
            Configuraciones sistemas = new Configuraciones();
            sistemas.Show();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnActualizarLibro_Click(object sender, EventArgs e)
        {
            ActualizarLibros abiertoActualizar = Application.OpenForms.OfType<ActualizarLibros>().FirstOrDefault();

            if (abiertoActualizar != null)
            {
                if (abiertoActualizar.WindowState == FormWindowState.Maximized)
                    abiertoActualizar.WindowState = FormWindowState.Normal;

                abiertoActualizar.BringToFront();
                abiertoActualizar.Focus();
            }
            else
            {
                ActualizarLibros ActualizarLibro = new ActualizarLibros();
                ActualizarLibro.Show();
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
