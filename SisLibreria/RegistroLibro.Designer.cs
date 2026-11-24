namespace SisLibreria
{
    partial class RegistroLibro
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistroLibro));
            panel1 = new Panel();
            pictureBox2 = new PictureBox();
            cbxUbicacion = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            txbStock = new TextBox();
            TxtAutorLibro = new ComboBox();
            CkxRepacionLibro = new CheckBox();
            CbxGenero = new ComboBox();
            TxtTitulo = new TextBox();
            button2 = new Button();
            label5 = new Label();
            TxtPrecio = new TextBox();
            label4 = new Label();
            label3 = new Label();
            panel3 = new Panel();
            pictureBox1 = new PictureBox();
            label2 = new Label();
            btnCerrar = new Button();
            TxtLBucar = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.FromArgb(45, 66, 91);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pictureBox2);
            panel1.Controls.Add(cbxUbicacion);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txbStock);
            panel1.Controls.Add(TxtAutorLibro);
            panel1.Controls.Add(CkxRepacionLibro);
            panel1.Controls.Add(CbxGenero);
            panel1.Controls.Add(TxtTitulo);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(TxtPrecio);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(TxtLBucar);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(930, 352);
            panel1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.agregar__2_;
            pictureBox2.Location = new Point(788, 250);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(88, 74);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 22;
            pictureBox2.TabStop = false;
            // 
            // cbxUbicacion
            // 
            cbxUbicacion.FormattingEnabled = true;
            cbxUbicacion.Location = new Point(556, 171);
            cbxUbicacion.Name = "cbxUbicacion";
            cbxUbicacion.Size = new Size(141, 28);
            cbxUbicacion.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(556, 148);
            label7.Name = "label7";
            label7.Size = new Size(81, 20);
            label7.TabIndex = 20;
            label7.Text = "Ubicacion:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(556, 214);
            label6.Name = "label6";
            label6.Size = new Size(52, 20);
            label6.TabIndex = 19;
            label6.Text = "Stock:";
            // 
            // txbStock
            // 
            txbStock.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txbStock.Location = new Point(556, 237);
            txbStock.Name = "txbStock";
            txbStock.Size = new Size(141, 27);
            txbStock.TabIndex = 18;
            txbStock.KeyPress += txbStock_KeyPress;
            // 
            // TxtAutorLibro
            // 
            TxtAutorLibro.FormattingEnabled = true;
            TxtAutorLibro.Location = new Point(23, 171);
            TxtAutorLibro.Name = "TxtAutorLibro";
            TxtAutorLibro.Size = new Size(464, 28);
            TxtAutorLibro.TabIndex = 17;
            // 
            // CkxRepacionLibro
            // 
            CkxRepacionLibro.AutoSize = true;
            CkxRepacionLibro.ForeColor = Color.White;
            CkxRepacionLibro.Location = new Point(732, 107);
            CkxRepacionLibro.Name = "CkxRepacionLibro";
            CkxRepacionLibro.Size = new Size(158, 24);
            CkxRepacionLibro.TabIndex = 16;
            CkxRepacionLibro.Text = "¿Ocupa Repararse?";
            CkxRepacionLibro.UseVisualStyleBackColor = true;
            // 
            // CbxGenero
            // 
            CbxGenero.FormattingEnabled = true;
            CbxGenero.Location = new Point(23, 236);
            CbxGenero.Name = "CbxGenero";
            CbxGenero.Size = new Size(464, 28);
            CbxGenero.TabIndex = 15;
            // 
            // TxtTitulo
            // 
            TxtTitulo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TxtTitulo.Location = new Point(23, 104);
            TxtTitulo.Name = "TxtTitulo";
            TxtTitulo.Size = new Size(460, 27);
            TxtTitulo.TabIndex = 13;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(84, 122, 169);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.White;
            button2.Location = new Point(732, 166);
            button2.Name = "button2";
            button2.Size = new Size(144, 33);
            button2.TabIndex = 12;
            button2.Text = "Registrar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(556, 81);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 11;
            label5.Text = "Precio:";
            // 
            // TxtPrecio
            // 
            TxtPrecio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TxtPrecio.Location = new Point(556, 104);
            TxtPrecio.Name = "TxtPrecio";
            TxtPrecio.Size = new Size(141, 27);
            TxtPrecio.TabIndex = 10;
            TxtPrecio.KeyPress += TxtPrecio_KeyPress;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(23, 148);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 9;
            label4.Text = "Autor:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(23, 81);
            label3.Name = "label3";
            label3.Size = new Size(54, 20);
            label3.TabIndex = 7;
            label3.Text = "Titulo:";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(70, 103, 142);
            panel3.Controls.Add(pictureBox1);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(btnCerrar);
            panel3.Location = new Point(-1, -1);
            panel3.Name = "panel3";
            panel3.Size = new Size(933, 50);
            panel3.TabIndex = 5;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.libro;
            pictureBox1.Location = new Point(15, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(29, 34);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 19;
            pictureBox1.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Franklin Gothic Medium", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(50, 9);
            label2.Name = "label2";
            label2.Size = new Size(140, 29);
            label2.TabIndex = 0;
            label2.Text = "Nuevo Libro";
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.Red;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Franklin Gothic Medium", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(888, 9);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(31, 31);
            btnCerrar.TabIndex = 18;
            btnCerrar.Text = "X";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // TxtLBucar
            // 
            TxtLBucar.AutoSize = true;
            TxtLBucar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TxtLBucar.ForeColor = Color.White;
            TxtLBucar.Location = new Point(23, 213);
            TxtLBucar.Name = "TxtLBucar";
            TxtLBucar.Size = new Size(127, 20);
            TxtLBucar.TabIndex = 2;
            TxtLBucar.Text = "Genero Literario:";
            // 
            // RegistroLibro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 354);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "RegistroLibro";
            Load += RegistroLibro_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox CbxGenero;
        private Label label1;
        private ComboBox comboBox2;
        private Label TxtLBucar;
        private Panel panel3;
        private Label label2;
        private Label label3;
        private TextBox TxtBusqueda;
        private Label label4;
        private TextBox textBox1;
        private Label label5;
        private TextBox TxtPrecio;
        private Button button2;
        private CheckBox CkxRepacionLibro;
        private ComboBox TxtAutorLibro;
        private TextBox TxtTitulo;
        private PictureBox pictureBox1;
        private Button btnCerrar;
        private Label label7;
        private Label label6;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private PictureBox pictureBox2;
        private ComboBox cbxUbicacion;
        private TextBox txbStock;
    }
}