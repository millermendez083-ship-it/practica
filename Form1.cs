using System;
using System.Windows.Forms;

namespace tareaentrega
{
    public partial class Form1 : Form
    {
        int contador = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // 1. LOGIN
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string usuario = InputBox.Show(
                "Ingrese el nombre de usuario:",
                "Control de Login");

            string contraseña = InputBox.Show(
                "Ingrese la contraseña:",
                "Control de Login");

            if (usuario == "admin" && contraseña == "1234")
            {
                MessageBox.Show(
                    "¡Bienvenido!",
                    "Login correcto");
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos.",
                    "Error");
            }
        }

        // 2. CONVERSOR DE TEMPERATURA
        private void btnTemperatura_Click(object sender, EventArgs e)
        {
            string texto = InputBox.Show(
                "Ingrese la temperatura:",
                "Conversor de Temperatura");

            double temperatura;

            if (!double.TryParse(texto, out temperatura))
            {
                MessageBox.Show(
                    "Ingrese un número válido.",
                    "Error");

                return;
            }

            DialogResult opcion = MessageBox.Show(
                "¿Convertir de Celsius a Fahrenheit?\n\n" +
                "Sí = Celsius a Fahrenheit\n" +
                "No = Fahrenheit a Celsius",
                "Conversión",
                MessageBoxButtons.YesNo);

            double resultado;

            if (opcion == DialogResult.Yes)
            {
                resultado = (temperatura * 9 / 5) + 32;

                MessageBox.Show(
                    temperatura + " °C = " +
                    resultado.ToString("F2") + " °F",
                    "Resultado");
            }
            else
            {
                resultado = (temperatura - 32) * 5 / 9;

                MessageBox.Show(
                    temperatura + " °F = " +
                    resultado.ToString("F2") + " °C",
                    "Resultado");
            }
        }

        // 3. CONTADOR DE CLICS
        private void btnContador_Click(object sender, EventArgs e)
        {
            contador++;

            // Actualizar la etiqueta en la interfaz con el número actual
            if (this.label1 != null)
            {
                this.label1.Text = contador.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // vacío intencional
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Inicializar valor de la etiqueta
            if (this.label1 != null)
            {
                this.label1.Text = contador.ToString();
            }
        }

        // 4. CALCULADORA DE IMC
        private void btnIMC_Click(object sender, EventArgs e)
        {
            string pesoTexto = InputBox.Show(
                "Ingrese su peso en kg:",
                "Calculadora de IMC");

            string alturaTexto = InputBox.Show(
                "Ingrese su altura en metros:",
                "Calculadora de IMC");

            double peso;
            double altura;

            if (!double.TryParse(pesoTexto, out peso) ||
                !double.TryParse(alturaTexto, out altura))
            {
                MessageBox.Show(
                    "Ingrese valores numéricos válidos.",
                    "Error");

                return;
            }

            if (peso <= 0 || altura <= 0)
            {
                MessageBox.Show(
                    "El peso y la altura deben ser mayores que 0.",
                    "Error");

                return;
            }

            double imc = peso / (altura * altura);

            string categoria;

            if (imc < 18.5)
            {
                categoria = "Bajo peso";
            }
            else if (imc < 25)
            {
                categoria = "Peso normal";
            }
            else if (imc < 30)
            {
                categoria = "Sobrepeso";
            }
            else
            {
                categoria = "Obesidad";
            }

            MessageBox.Show(
                "IMC: " + imc.ToString("F2") +
                "\nCategoría: " + categoria,
                "Resultado");
        }
    }
}

