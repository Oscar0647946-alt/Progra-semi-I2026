using System;
using System.Drawing;
using System.Windows.Forms;

namespace ImpuestosApp
{
    class Program
    {
        // Componentes globales para poder usarlos en el cálculo
        private static TextBox txtActividad;
        private static Label lblDesarrollo;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Crear y configurar la Ventana Principal (Form)
            Form formulario = new Form
            {
                Text = "IMPUESTOS A LAS ACTIVIDADES ECONOMICAS",
                Width = 700,
                Height = 450,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false,
                BackColor = Color.FromArgb(240, 240, 240) // Gris claro de fondo
            };

            // 2. Crear la etiqueta de instrucción (Label)
            Label lblInstruccion = new Label
            {
                Text = "Ingrese el valor de la actividad económica:",
                Location = new Point(50, 45),
                Width = 260,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };

            // 3. Crear el cuadro de texto (TextBox)
            txtActividad = new TextBox
            {
                Location = new Point(315, 42),
                Width = 120,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };

            // 4. Crear el botón Calcular (Button)
            Button btnCalcular = new Button
            {
                Text = "Calcular",
                Location = new Point(455, 40),
                Width = 90,
                Height = 28,
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.White
            };

            // Asociar la acción del clic al botón
            btnCalcular.Click += BtnCalcular_Click;

            // 5. Crear la etiqueta para mostrar el desarrollo de los resultados
            lblDesarrollo = new Label
            {
                Location = new Point(50, 100),
                Width = 580,
                Height = 280,
                Font = new Font("Consolas", 11, FontStyle.Bold), // Letra tipo código para que alinee bien
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Padding = new Padding(15)
            };

            // 6. Agregar todos los elementos creados a la ventana
            formulario.Controls.Add(lblInstruccion);
            formulario.Controls.Add(txtActividad);
            formulario.Controls.Add(btnCalcular);
            formulario.Controls.Add(lblDesarrollo);

            // 7. Lanzar la ventana armada
            Application.Run(formulario);
        }

        // Lógica matemática al presionar el botón Calcular
        private static void BtnCalcular_Click(object sender, EventArgs e)
        {
            lblDesarrollo.Text = ""; // Limpiar resultados previos

            if (double.TryParse(txtActividad.Text, out double actividadEconomica))
            {
                if (actividadEconomica < 1000.01)
                {
                    MessageBox.Show("El monto debe ser mayor o igual a $1,000.01 según el rango establecido.",
                                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Operaciones matemáticas según la fórmula
                double montoRango = actividadEconomica - 1000.01;
                double valorAPagar = (montoRango / 1000.0) * 3.0 + 3.0;

                // Redondear a 2 decimales para formato de dinero
                double rangoRedondeado = Math.Round(montoRango, 2);
                double pagarRedondeado = Math.Round(valorAPagar, 2);

                // Armar el bloque de texto con el formato exacto
                lblDesarrollo.Text =
                    $"Ejemplo:\n" +
                    $"Si un negocio tiene una actividad económica de ${actividadEconomica:N2},\n" +
                    $"su valor a pagar es: ${pagarRedondeado:N2}\n\n" +
                    $"-------------------------------------------------------------\n\n" +
                    $"Fórmula:\n" +
                    $"Monto - desde (rango) = {rangoRedondeado:F2}\n" +
                    $"{rangoRedondeado:F2} / 1000 (valor fijo) * 3 (adicional) + 3 (precio) = {pagarRedondeado:F2}\n\n" +
                    $"-------------------------------------------------------------\n\n" +
                    $"Desarrollo paso a paso:\n" +
                    $"{actividadEconomica} - 1000.01 = {rangoRedondeado:F2}\n" +
                    $"{rangoRedondeado:F2} / 1000 * 3 + 3 = ${pagarRedondeado:F2}";
            }
            else
            {
                MessageBox.Show("Por favor, ingrese un monto numérico válido en el cuadro de texto. Ejemplo: 1875.79",
                                "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
