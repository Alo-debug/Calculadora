namespace Calculadora
{
    public partial class Form1 : Form
    {
        public bool iniciarNuevaEntrada = true;
        private string? operacionPendiente;
        private decimal acumular;
        public Form1()
        {
            InitializeComponent();
        }
        public void botonDigito_Click(object sender, EventArgs args)
        {
            if (sender is not Button boton)
            {
                return;
            }
            AgregarPantalla(boton.Text);

        }
        private void AgregarPantalla(string valor)
        {
            if (iniciarNuevaEntrada)
            {
                txtPantalla.Text = valor == "." ? "0." : valor;
                iniciarNuevaEntrada = false;
                return;
            }
            //para vereficar que no se agregue mas de un punto decimal
            if (valor == "." && txtPantalla.Text.Contains('.', StringComparison.Ordinal))
            {
                return;
            }
            if ((txtPantalla.Text == "0" || txtPantalla.Text == "-0") && valor != ".")
            {
                //verificar si el valor es un punto decimal, si es asi se agrega al texto, de lo contrario se reemplaza el 0 o -0 por el nuevo valor
                txtPantalla.Text = txtPantalla.Text.StartsWith("-", StringComparison.Ordinal) ? $"-{valor}" : valor;
                return;
            }
            txtPantalla.Text += valor;
        }
        private void BotonOperador_Click(object sender, EventArgs agrs)
        {
            if (sender is not Button boton || boton.Tag is not string operadorSeleccionado)
            {
                return;

            }
            if (!ObtenerValorPantalla(out var valorActual))
            {
                return;
            }
            if (operacionPendiente != null && !iniciarNuevaEntrada)
            {
                if (!AplicarOperacionPendiente(valorActual, out var resultadoIntermedio))
                {
                    return;
                }
                acumular = resultadoIntermedio;
                txtPantalla.Text = acumular.ToString("0.#############");
            }
            else
            {
                acumular = valorActual;
            }
            operacionPendiente = operadorSeleccionado;
            iniciarNuevaEntrada = true;
            lblOperacion.Text = $"{acumular.ToString("0.#############")}{operadorSeleccionado}";
        }

        private bool AplicarOperacionPendiente(decimal valorActual, out decimal resultadoIntermedio)
        {
            resultadoIntermedio = acumular;
            switch (operacionPendiente)
            {
                case "+":
                    resultadoIntermedio = acumular + valorActual;
                    return true;
                case "-":
                    resultadoIntermedio = acumular - valorActual;
                    return true;
                case "*":
                    resultadoIntermedio = acumular * valorActual;
                    return true;
                case "/":
                    if (valorActual == 0)
                    {
                        MessageBox.Show("No se puede dividir por cero.", "Operacion no valida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        //TODO:Limíar pantalla
                        return false;
                    }
                    resultadoIntermedio = acumular / valorActual;
                    return true;
                default:
                    return false;
            }
        }

        private bool ObtenerValorPantalla(out decimal valor)
        {
            //paso por referencia
            return decimal.TryParse(txtPantalla.Text, out valor);
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            //que no quede una operacion pendiente
            if (operacionPendiente is null || !ObtenerValorPantalla(out var valor))
            {
                return;
            }
            if (iniciarNuevaEntrada)
            {
                valor = acumular;
            }

            var valorAnterior = acumular;
            if (!AplicarOperacionPendiente(valor, out var resultado))
            {
                return;
            }
            txtPantalla.Text = FormatearValor(resultado);
            lblOperacion.Text = $"{FormatearValor(valorAnterior)}{operacionPendiente}{FormatearValor(valor)}=";
            acumular = resultado;
            operacionPendiente = null;
            iniciarNuevaEntrada = true;

        }
        private static string FormatearValor(decimal valor)
        {
            return valor.ToString("0.#############");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (iniciarNuevaEntrada)
            {
                return;
            }
            if (txtPantalla.Text.Length == 1 || (txtPantalla.Text.Length == 2 && txtPantalla.Text.StartsWith("-")))
            {
                txtPantalla.Text = "0";
                iniciarNuevaEntrada = true;
                return;
            }
            txtPantalla.Text = txtPantalla.Text[..^1];

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            acumular = 0;
            operacionPendiente = null;
            txtPantalla.Text = "0";
            lblOperacion.Text = "Lista para calcular";
        }

        private void btnCambiarSigno_Click(object sender, EventArgs e)
        {
            txtPantalla.Text = txtPantalla.Text.StartsWith("-", StringComparison.Ordinal) ? txtPantalla.Text[1..] : $"-{txtPantalla.Text}";
        }
    }
}
