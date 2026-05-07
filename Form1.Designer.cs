namespace Calculadora
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblOperacion = new Label();
            txtPantalla = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnDecimal = new Button();
            btnCero = new Button();
            btnCambiarSigno = new Button();
            btnIgual = new Button();
            btnTres = new Button();
            btnDos = new Button();
            btnUno = new Button();
            btnSuma = new Button();
            btnSeis = new Button();
            btnCinco = new Button();
            btnCuatro = new Button();
            btnResta = new Button();
            btnNueve = new Button();
            btnOcho = new Button();
            btnSiete = new Button();
            btnMultiplicacion = new Button();
            btnDivision = new Button();
            btnLimpiar = new Button();
            btnBorrar = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblOperacion
            // 
            lblOperacion.ForeColor = SystemColors.GrayText;
            lblOperacion.Location = new Point(12, 9);
            lblOperacion.Name = "lblOperacion";
            lblOperacion.Size = new Size(320, 25);
            lblOperacion.TabIndex = 0;
            lblOperacion.Text = "Listo para calcular";
            lblOperacion.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPantalla
            // 
            txtPantalla.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPantalla.Location = new Point(12, 37);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.Size = new Size(320, 61);
            txtPantalla.TabIndex = 1;
            txtPantalla.Text = "0";
            txtPantalla.TextAlign = HorizontalAlignment.Right;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.Controls.Add(btnDecimal, 2, 4);
            tableLayoutPanel1.Controls.Add(btnCero, 1, 4);
            tableLayoutPanel1.Controls.Add(btnCambiarSigno, 0, 4);
            tableLayoutPanel1.Controls.Add(btnIgual, 3, 3);
            tableLayoutPanel1.Controls.Add(btnTres, 2, 3);
            tableLayoutPanel1.Controls.Add(btnDos, 1, 3);
            tableLayoutPanel1.Controls.Add(btnUno, 0, 3);
            tableLayoutPanel1.Controls.Add(btnSuma, 3, 2);
            tableLayoutPanel1.Controls.Add(btnSeis, 2, 2);
            tableLayoutPanel1.Controls.Add(btnCinco, 1, 2);
            tableLayoutPanel1.Controls.Add(btnCuatro, 0, 2);
            tableLayoutPanel1.Controls.Add(btnResta, 3, 1);
            tableLayoutPanel1.Controls.Add(btnNueve, 2, 1);
            tableLayoutPanel1.Controls.Add(btnOcho, 1, 1);
            tableLayoutPanel1.Controls.Add(btnSiete, 0, 1);
            tableLayoutPanel1.Controls.Add(btnMultiplicacion, 3, 0);
            tableLayoutPanel1.Controls.Add(btnDivision, 2, 0);
            tableLayoutPanel1.Controls.Add(btnLimpiar, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBorrar, 1, 0);
            tableLayoutPanel1.Location = new Point(12, 104);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 5;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Size = new Size(320, 350);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnDecimal
            // 
            btnDecimal.BackColor = Color.WhiteSmoke;
            btnDecimal.Location = new Point(163, 283);
            btnDecimal.Name = "btnDecimal";
            btnDecimal.Size = new Size(71, 62);
            btnDecimal.TabIndex = 17;
            btnDecimal.Text = ".";
            btnDecimal.UseVisualStyleBackColor = false;
            btnDecimal.Click += botonDigito_Click;
            // 
            // btnCero
            // 
            btnCero.BackColor = Color.WhiteSmoke;
            btnCero.Location = new Point(83, 283);
            btnCero.Name = "btnCero";
            btnCero.Size = new Size(71, 62);
            btnCero.TabIndex = 16;
            btnCero.Text = "0";
            btnCero.UseVisualStyleBackColor = false;
            btnCero.Click += botonDigito_Click;
            // 
            // btnCambiarSigno
            // 
            btnCambiarSigno.BackColor = Color.WhiteSmoke;
            btnCambiarSigno.Location = new Point(3, 283);
            btnCambiarSigno.Name = "btnCambiarSigno";
            btnCambiarSigno.Size = new Size(71, 62);
            btnCambiarSigno.TabIndex = 15;
            btnCambiarSigno.Text = "+/-";
            btnCambiarSigno.UseVisualStyleBackColor = false;
            btnCambiarSigno.Click += btnCambiarSigno_Click;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.FromArgb(140, 182, 255);
            btnIgual.Location = new Point(243, 213);
            btnIgual.Name = "btnIgual";
            tableLayoutPanel1.SetRowSpan(btnIgual, 2);
            btnIgual.Size = new Size(71, 132);
            btnIgual.TabIndex = 14;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnTres
            // 
            btnTres.BackColor = Color.WhiteSmoke;
            btnTres.Location = new Point(163, 213);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(71, 62);
            btnTres.TabIndex = 13;
            btnTres.Text = "3";
            btnTres.UseVisualStyleBackColor = false;
            btnTres.Click += botonDigito_Click;
            // 
            // btnDos
            // 
            btnDos.BackColor = Color.WhiteSmoke;
            btnDos.Location = new Point(83, 213);
            btnDos.Name = "btnDos";
            btnDos.Size = new Size(71, 62);
            btnDos.TabIndex = 12;
            btnDos.Text = "2";
            btnDos.UseVisualStyleBackColor = false;
            btnDos.Click += botonDigito_Click;
            // 
            // btnUno
            // 
            btnUno.BackColor = Color.WhiteSmoke;
            btnUno.Location = new Point(3, 213);
            btnUno.Name = "btnUno";
            btnUno.Size = new Size(71, 62);
            btnUno.TabIndex = 11;
            btnUno.Text = "1";
            btnUno.UseVisualStyleBackColor = false;
            btnUno.Click += botonDigito_Click;
            // 
            // btnSuma
            // 
            btnSuma.BackColor = Color.FromArgb(255, 214, 153);
            btnSuma.Location = new Point(243, 143);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(71, 62);
            btnSuma.TabIndex = 10;
            btnSuma.Tag = "+";
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = false;
            btnSuma.Click += BotonOperador_Click;
            // 
            // btnSeis
            // 
            btnSeis.BackColor = Color.WhiteSmoke;
            btnSeis.Location = new Point(163, 143);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(71, 62);
            btnSeis.TabIndex = 9;
            btnSeis.Text = "6";
            btnSeis.UseVisualStyleBackColor = false;
            btnSeis.Click += botonDigito_Click;
            // 
            // btnCinco
            // 
            btnCinco.BackColor = Color.WhiteSmoke;
            btnCinco.Location = new Point(83, 143);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(71, 62);
            btnCinco.TabIndex = 8;
            btnCinco.Text = "5";
            btnCinco.UseVisualStyleBackColor = false;
            btnCinco.Click += botonDigito_Click;
            // 
            // btnCuatro
            // 
            btnCuatro.BackColor = Color.WhiteSmoke;
            btnCuatro.Location = new Point(3, 143);
            btnCuatro.Name = "btnCuatro";
            btnCuatro.Size = new Size(71, 62);
            btnCuatro.TabIndex = 7;
            btnCuatro.Text = "4";
            btnCuatro.UseVisualStyleBackColor = false;
            btnCuatro.Click += botonDigito_Click;
            // 
            // btnResta
            // 
            btnResta.BackColor = Color.FromArgb(255, 214, 153);
            btnResta.Location = new Point(243, 73);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(71, 62);
            btnResta.TabIndex = 6;
            btnResta.Tag = "-";
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = false;
            btnResta.Click += BotonOperador_Click;
            // 
            // btnNueve
            // 
            btnNueve.BackColor = Color.WhiteSmoke;
            btnNueve.Location = new Point(163, 73);
            btnNueve.Name = "btnNueve";
            btnNueve.Size = new Size(71, 62);
            btnNueve.TabIndex = 5;
            btnNueve.Text = "9";
            btnNueve.UseVisualStyleBackColor = false;
            btnNueve.Click += botonDigito_Click;
            // 
            // btnOcho
            // 
            btnOcho.BackColor = Color.WhiteSmoke;
            btnOcho.Location = new Point(83, 73);
            btnOcho.Name = "btnOcho";
            btnOcho.Size = new Size(71, 62);
            btnOcho.TabIndex = 4;
            btnOcho.Text = "8";
            btnOcho.UseVisualStyleBackColor = false;
            btnOcho.Click += botonDigito_Click;
            // 
            // btnSiete
            // 
            btnSiete.BackColor = Color.WhiteSmoke;
            btnSiete.Location = new Point(3, 73);
            btnSiete.Name = "btnSiete";
            btnSiete.Size = new Size(71, 62);
            btnSiete.TabIndex = 3;
            btnSiete.Text = "7";
            btnSiete.UseVisualStyleBackColor = false;
            btnSiete.Click += botonDigito_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.BackColor = Color.FromArgb(255, 214, 153);
            btnMultiplicacion.Location = new Point(243, 3);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(71, 62);
            btnMultiplicacion.TabIndex = 2;
            btnMultiplicacion.Tag = "*";
            btnMultiplicacion.Text = "X";
            btnMultiplicacion.UseVisualStyleBackColor = false;
            btnMultiplicacion.Click += BotonOperador_Click;
            // 
            // btnDivision
            // 
            btnDivision.BackColor = Color.FromArgb(255, 214, 153);
            btnDivision.Location = new Point(163, 3);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(71, 62);
            btnDivision.TabIndex = 1;
            btnDivision.Tag = "/";
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = false;
            btnDivision.Click += BotonOperador_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Gainsboro;
            btnLimpiar.Location = new Point(3, 3);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(71, 62);
            btnLimpiar.TabIndex = 0;
            btnLimpiar.Text = "C";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.BackColor = Color.Gainsboro;
            btnBorrar.Location = new Point(83, 3);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(71, 62);
            btnBorrar.TabIndex = 0;
            btnBorrar.Text = "<-";
            btnBorrar.UseVisualStyleBackColor = false;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(332, 453);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(txtPantalla);
            Controls.Add(lblOperacion);
            Name = "Form1";
            Text = "Calculadora";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOperacion;
        private TextBox txtPantalla;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnLimpiar;
        private Button btnDecimal;
        private Button btnCero;
        private Button btnCambiarSigno;
        private Button btnIgual;
        private Button btnTres;
        private Button btnDos;
        private Button btnUno;
        private Button btnSuma;
        private Button btnSeis;
        private Button btnCinco;
        private Button btnCuatro;
        private Button btnResta;
        private Button btnNueve;
        private Button btnOcho;
        private Button btnMultiplicacion;
        private Button btnSiete;
        private Button btnDivision;
        private Button btnBorrar;
    }
}
