using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    public partial class frm_usuario : Form
    {

        Conexion objConexion = new Conexion();
        DataSet ds = new DataSet();
        int posicion = 0;
        string modoAccion = "";

        TextBox txtIdUsuario = new TextBox();
        TextBox txtUsuario = new TextBox();
        TextBox txtClave = new TextBox();
        TextBox txtConfirmarClave = new TextBox();
        TextBox txtNombre = new TextBox();
        TextBox txtDireccion = new TextBox();
        TextBox txtTelefono = new TextBox();

        Button btnAgregar = new Button();
        Button btnModificar = new Button();
        Button btnEliminar = new Button();
        Button btnPrimero = new Button();
        Button btnAnterior = new Button();
        Button btnSiguiente = new Button();
        Button btnUltimo = new Button();

        public frm_usuario()
        {
            InitializeComponent();
            CrearInterfazGrafica();
            CargarDatos();
        }

        private void frm_usuario_Load(object sender, EventArgs e) { }

        private void CrearInterfazGrafica()
        {
            // DISEÑO MODO OSCURO PARA OSCAR
            this.Text = "Gestión de Usuarios | USSS078126";
            this.Size = new Size(500, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(45, 45, 48); // Fondo oscuro
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            string[] etiquetas = { "ID Usuario:", "Usuario:", "Clave:", "Confirmar Clave:", "Nombre:", "Dirección:", "Teléfono:" };
            TextBox[] cajas = { txtIdUsuario, txtUsuario, txtClave, txtConfirmarClave, txtNombre, txtDireccion, txtTelefono };

            txtIdUsuario.ReadOnly = true;
            txtClave.PasswordChar = '•';
            txtConfirmarClave.PasswordChar = '•';

            int top = 30;
            for (int i = 0; i < etiquetas.Length; i++)
            {
                Label lbl = new Label() { Text = etiquetas[i], Location = new Point(40, top), AutoSize = true };
                cajas[i].Location = new Point(180, top - 3);
                cajas[i].Size = new Size(250, 27);
                cajas[i].BackColor = Color.FromArgb(30, 30, 30);
                cajas[i].ForeColor = Color.White;
                cajas[i].BorderStyle = BorderStyle.FixedSingle;

                this.Controls.Add(lbl);
                this.Controls.Add(cajas[i]);
                top += 40;
            }

            // Estilo de botones
            ConfigurarBoton(btnAgregar, "Nuevo", 40, top + 15, 120, 35);
            btnAgregar.Click += btnAgregar_Click;

            ConfigurarBoton(btnModificar, "Modificar", 175, top + 15, 120, 35);
            btnModificar.Click += btnModificar_Click;

            ConfigurarBoton(btnEliminar, "Eliminar", 310, top + 15, 120, 35);
            btnEliminar.Click += btnEliminar_Click;

            ConfigurarBoton(btnPrimero, "<<", 40, top + 65, 90, 35);
            btnPrimero.Click += (s, e) => Navegar(0);

            ConfigurarBoton(btnAnterior, "<", 145, top + 65, 90, 35);
            btnAnterior.Click += (s, e) => Navegar(posicion - 1);

            ConfigurarBoton(btnSiguiente, ">", 250, top + 65, 90, 35);
            btnSiguiente.Click += (s, e) => Navegar(posicion + 1);

            ConfigurarBoton(btnUltimo, ">>", 355, top + 65, 75, 35);
            btnUltimo.Click += (s, e) => {
                if (ds.Tables["usuarios_usss078126"] != null && ds.Tables["usuarios_usss078126"].Rows.Count > 0)
                    Navegar(ds.Tables["usuarios_usss078126"].Rows.Count - 1);
            };

            HabilitarControles(false);
        }

        private void ConfigurarBoton(Button btn, string texto, int x, int y, int ancho, int alto)
        {
            btn.Text = texto;
            btn.Location = new Point(x, y);
            btn.Size = new Size(ancho, alto);
            btn.BackColor = Color.FromArgb(0, 122, 204); // Azul corporativo
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            this.Controls.Add(btn);
        }

        private void HabilitarControles(bool editando)
        {
            txtUsuario.ReadOnly = !editando;
            txtClave.ReadOnly = !editando;
            txtConfirmarClave.ReadOnly = !editando;
            txtNombre.ReadOnly = !editando;
            txtDireccion.ReadOnly = !editando;
            txtTelefono.ReadOnly = !editando;

            btnPrimero.Enabled = !editando;
            btnAnterior.Enabled = !editando;
            btnSiguiente.Enabled = !editando;
            btnUltimo.Enabled = !editando;
        }

        private void CargarDatos()
        {
            ds = objConexion.obtenerDatos();
            if (ds.Tables["usuarios_usss078126"] != null && ds.Tables["usuarios_usss078126"].Rows.Count > 0)
            {
                MostrarRegistro(posicion);
            }
        }

        private void MostrarRegistro(int index)
        {
            if (ds.Tables["usuarios_usss078126"] == null || ds.Tables["usuarios_usss078126"].Rows.Count == 0) return;

            posicion = index;
            DataRow row = ds.Tables["usuarios_usss078126"].Rows[posicion];

            txtIdUsuario.Text = row["idUsuario"].ToString();
            txtUsuario.Text = row["usuario"].ToString();
            txtClave.Text = row["clave"].ToString();
            txtConfirmarClave.Text = row["clave"].ToString();
            txtNombre.Text = row["nombre"].ToString();
            txtDireccion.Text = row["direccion"].ToString();
            txtTelefono.Text = row["telefono"].ToString();
        }

        private void Navegar(int nuevaPosicion)
        {
            if (ds.Tables["usuarios_usss078126"] == null) return;
            int total = ds.Tables["usuarios_usss078126"].Rows.Count;
            if (total == 0) return;

            if (nuevaPosicion >= 0 && nuevaPosicion < total)
            {
                MostrarRegistro(nuevaPosicion);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (btnAgregar.Text == "Nuevo")
            {
                txtIdUsuario.Clear(); txtUsuario.Clear(); txtClave.Clear();
                txtConfirmarClave.Clear(); txtNombre.Clear(); txtDireccion.Clear(); txtTelefono.Clear();

                modoAccion = "nuevo";
                HabilitarControles(true);
                btnAgregar.Text = "Guardar";
                btnModificar.Text = "Cancelar";
                btnEliminar.Enabled = false;
                txtUsuario.Focus();
            }
            else if (btnAgregar.Text == "Guardar")
            {
                if (txtUsuario.Text.Length < 6 || txtUsuario.Text.Length > 16) { MessageBox.Show("El usuario debe tener entre 6 y 16 caracteres."); return; }
                if (txtClave.Text != txtConfirmarClave.Text) { MessageBox.Show("Contraseñas no coinciden."); return; }
                if (!txtClave.Text.Any(char.IsLetter) || !txtClave.Text.Any(char.IsDigit)) { MessageBox.Show("La clave debe contener al menos una letra y un número."); return; }

                String[] datos = { txtIdUsuario.Text, txtUsuario.Text, txtClave.Text, txtNombre.Text, txtDireccion.Text, txtTelefono.Text };
                string respuesta = objConexion.mantenimiento_usuarios_usss078126(datos, modoAccion);

                if (respuesta == "1")
                {
                    MessageBox.Show("Operación realizada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnAgregar.Text = "Nuevo"; btnModificar.Text = "Modificar"; btnEliminar.Enabled = true;
                    HabilitarControles(false);
                    CargarDatos();
                    if (modoAccion == "nuevo") Navegar(ds.Tables["usuarios_usss078126"].Rows.Count - 1);
                }
                else
                {
                    MessageBox.Show("Error al guardar: " + respuesta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (btnModificar.Text == "Modificar")
            {
                if (string.IsNullOrEmpty(txtIdUsuario.Text)) return;
                modoAccion = "modificar";
                HabilitarControles(true);
                btnAgregar.Text = "Guardar";
                btnModificar.Text = "Cancelar";
                btnEliminar.Enabled = false;
            }
            else if (btnModificar.Text == "Cancelar")
            {
                btnAgregar.Text = "Nuevo"; btnModificar.Text = "Modificar"; btnEliminar.Enabled = true;
                HabilitarControles(false);
                MostrarRegistro(posicion);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtIdUsuario.Text)) return;

            if (MessageBox.Show("¿Está seguro de eliminar este usuario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                String[] datos = { txtIdUsuario.Text, "", "", "", "", "" };
                string respuesta = objConexion.mantenimiento_usuarios_usss078126(datos, "eliminar");

                if (respuesta == "1")
                {
                    MessageBox.Show("Usuario eliminado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarDatos();
                    Navegar(0);
                }
                else
                {
                    MessageBox.Show("Error al eliminar: " + respuesta, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}