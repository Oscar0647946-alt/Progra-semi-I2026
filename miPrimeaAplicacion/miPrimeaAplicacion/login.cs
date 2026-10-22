using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    public partial class login : Form
    {
        /* =========================================================================
         Usuario: oscar_admin
         * Clave: Admin2026
         * ========================================================================= */

        Conexion objConexion = new Conexion();

        // Controles de la interfaz
        TextBox txtUser = new TextBox();
        TextBox txtPass = new TextBox();
        Button btnEntrar = new Button();
        Button btnSalir = new Button();

        public login()
        {
            InitializeComponent();
            ConfigurarDisenoOscuro();
        }

        // Método vacío para evitar errores del diseñador
        private void login_Load(object sender, EventArgs e) { }

        private void ConfigurarDisenoOscuro()
        {
            // DISEÑO MODO OSCURO PARA OSCAR
            this.Text = "Login - USSS078126";
            this.Size = new Size(350, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48); // Fondo oscuro
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            // Título
            Label lblTitulo = new Label();
            lblTitulo.Text = "INICIAR SESIÓN";
            lblTitulo.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(100, 30);
            this.Controls.Add(lblTitulo);

            // Campo Usuario
            Label lblUser = new Label() { Text = "Usuario:", Location = new Point(40, 90), AutoSize = true };
            txtUser.Location = new Point(40, 120);
            txtUser.Size = new Size(250, 27);
            txtUser.BackColor = Color.FromArgb(30, 30, 30);
            txtUser.ForeColor = Color.White;
            txtUser.BorderStyle = BorderStyle.FixedSingle;

            // Campo Contraseña
            Label lblPass = new Label() { Text = "Contraseña:", Location = new Point(40, 160), AutoSize = true };
            txtPass.Location = new Point(40, 190);
            txtPass.Size = new Size(250, 27);
            txtPass.BackColor = Color.FromArgb(30, 30, 30);
            txtPass.ForeColor = Color.White;
            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.PasswordChar = '•'; // Ocultar contraseña

            // Botón Ingresar (Azul)
            btnEntrar.Text = "Ingresar";
            btnEntrar.Location = new Point(40, 250);
            btnEntrar.Size = new Size(115, 40);
            btnEntrar.BackColor = Color.FromArgb(0, 122, 204);
            btnEntrar.ForeColor = Color.White;
            btnEntrar.FlatStyle = FlatStyle.Flat;
            btnEntrar.FlatAppearance.BorderSize = 0;
            btnEntrar.Click += BtnEntrar_Click;

            // Botón Salir (Rojo)
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(175, 250);
            btnSalir.Size = new Size(115, 40);
            btnSalir.BackColor = Color.FromArgb(192, 57, 43);
            btnSalir.ForeColor = Color.White;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += (s, e) => Application.Exit();

            // Agregar controles a la ventana
            this.Controls.Add(lblTitulo);
            this.Controls.Add(lblUser);
            this.Controls.Add(txtUser);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(btnEntrar);
            this.Controls.Add(btnSalir);
        }

        private void BtnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUser.Text.Trim();
            string clave = txtPass.Text.Trim();

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Por favor, ingrese sus credenciales.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /* =========================================================================
             * LÓGICA DE VALIDACIÓN CON LA TABLA DEL ALUMNO (USSS078126)
             * ========================================================================= */
            DataSet ds = objConexion.obtenerDatos();
            bool autorizado = false;

            if (ds.Tables["usuarios_usss078126"] != null)
            {
                foreach (DataRow fila in ds.Tables["usuarios_usss078126"].Rows)
                {
                    // Compara lo escrito con los datos de la tabla
                    if (fila["usuario"].ToString() == usuario && fila["clave"].ToString() == clave)
                    {
                        autorizado = true;
                        break;
                    }
                }
            }

            if (autorizado)
            {
                MessageBox.Show("Bienvenido al sistema, Oscar.", "Login Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frm_usuario formularioUsuarios = new frm_usuario();
                formularioUsuarios.Show();
                this.Hide(); // Oculta la ventana de login
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}