using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculoImpuestos
{
    static class Program
    {
        private static TextBox txtActividad;
        private static Label lblDesarrollo;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Crear Ventana Principal
            Form formulario = new Form
            {
                Text = "IMPUESTOS A LAS ACTIVIDADES ECONOMICAS",
                Width = 700,
                Height = 450,
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // 2. Etiqueta de instrucción
            Label lblInstruccion = new Label
            {
                Text = "Ingrese el valor de la actividad económica:",
                Location = new Point(50, 45),
                Width = 260,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };

            // 3. Caja de entrada de texto
            txtActividad = new TextBox
            {
                Location = new Point(315, 42),
                Width = 120,
                Height = 25,
                Font = new Font("Arial", 10, FontStyle.Regular)
            };

            // 4. Botón para Calcular
            Button btnCalcular = new Button
            {
                Text = "Calcular",
                Location = new Point(455, 40),
                Width = 90,
                Height = 28,
                Font = new Font("Arial", 9, FontStyle.Regular),
                BackColor = Color.White
            };
            btnCalcular.Click += BtnCalcular_Click;

            // 5. Cuadro blanco inferior para ver los resultados
            lblDesarrollo = new Label
            {
                Location = new Point(50, 100),
                Width = 580,
                Height = 280,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(40, 40, 40),
                BackColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                Padding = new Padding(15)
            };

            // 6. Cargar los componentes al formulario
            formulario.Controls.Add(lblInstruccion);
            formulario.Controls.Add(txtActividad);
            formulario.Controls.Add(btnCalcular);
            formulario.Controls.Add(lblDesarrollo);

            // 7. Ejecutar la aplicación usando esta ventana armada por código
            Application.Run(formulario);
        }

        private static void BtnCalcular_Click(object sender, EventArgs e)
        {
            lblDesarrollo.Text = "";

            if (double.TryParse(txtActividad.Text, out double actividadEconomica))
            {
                if (actividadEconomica < 1000.01)
                {
                    MessageBox.Show("El monto debe ser mayor o igual a $1,000.01.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                double montoRango = actividadEconomica - 1000.01;
                double valorAPagar = (montoRango / 1000.0) * 3.0 + 3.0;

                double rangoRedondeado = Math.Round(montoRango, 2);
                double pagarRedondeado = Math.Round(valorAPagar, 2);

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
                MessageBox.Show("Por favor, ingrese un monto numérico válido.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
