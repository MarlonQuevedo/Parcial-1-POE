using System;
using System.Collections.Generic;
using System.Windows.Forms;

        // Autoevaluación: 10
        // Nombre: Marlon Enrique Quevedo Argueta U20240747

namespace Parcial_1_POE
{
    public partial class frmReservas : Form
    {
        Dictionary<string, List<string>> peliculasPorCategoria = new Dictionary<string, List<string>>()
        {
            { "Acción", new List<string> { "Misión Imposible", "Rápidos y Furiosos", "John Wick" } },
            { "Comedia", new List<string> { "Son como niños", "¿Qué pasó ayer?", "La máscara" } },
            { "Terror", new List<string> { "El Conjuro", "It", "Actividad Paranormal" } }
        };

        public frmReservas()
        {
            InitializeComponent();
            btnAgregar.Enabled = false;
            InicializarDataGridView();

            txtDUI.Enter += txtDUI_Enter;
            txtDUI.Leave += txtDUI_Leave;
            txtDUI.KeyPress += txtDUI_KeyPress;
            txtDUI.MaxLength = 10;

            txtNombre.KeyPress += txtNombre_KeyPress;
            txtCantidad.KeyPress += txtCantidad_KeyPress;
        }

        private void frmReservas_Load(object sender, EventArgs e)
        {
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.AddRange(new string[] { "Acción", "Comedia", "Terror" });
            cmbPelicula.Items.Clear();
            txtNombre.Text = "";
            txtDUI.Text = "";
            txtCantidad.Text = "";
            dgvReservas.Rows.Clear();
            btnAgregar.Enabled = false;

        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbPelicula.Items.Clear();
            if (cmbCategoria.SelectedItem != null)
            {
                var categoria = cmbCategoria.SelectedItem.ToString();
                cmbPelicula.Items.AddRange(peliculasPorCategoria[categoria].ToArray());
            }
            ValidarCampos();

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (CamposValidos())
            {
                dgvReservas.Rows.Add(txtNombre.Text, txtDUI.Text, cmbCategoria.SelectedItem, cmbPelicula.SelectedItem, txtCantidad.Text);
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("Por favor, complete todos los campos correctamente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo letras y espacio
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;

        }

        private void txtDUI_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtDUI.Text == "00000000-0")
            {
                txtDUI.Text = "";
                txtDUI.ForeColor = System.Drawing.Color.Black;
            }

            // Solo números y guion
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;

            // Limitar a 9 dígitos
            string texto = txtDUI.Text.Replace("-", "");
            if (char.IsDigit(e.KeyChar) && texto.Length >= 9)
                e.Handled = true;

            //guion
            if (char.IsDigit(e.KeyChar) && texto.Length == 8)
            {
                txtDUI.Text += "-";
                txtDUI.SelectionStart = txtDUI.Text.Length;
            }

        }

        private void txtCantidad_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Solo números
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;

        }

        private void txtNombre_TextChanged(object sender, EventArgs e) => ValidarCampos();
        private void txtDUI_TextChanged(object sender, EventArgs e) => ValidarCampos();
        private void cmbPelicula_SelectedIndexChanged(object sender, EventArgs e) => ValidarCampos();
        private void txtCantidad_TextChanged(object sender, EventArgs e) => ValidarCampos();
        private bool CamposValidos()
        {
            return !string.IsNullOrWhiteSpace(txtNombre.Text)
                && !string.IsNullOrWhiteSpace(txtDUI.Text)
                && cmbCategoria.SelectedItem != null
                && cmbPelicula.SelectedItem != null
                && !string.IsNullOrWhiteSpace(txtCantidad.Text);

        }

        private void ValidarCampos()
        {
            btnAgregar.Enabled = CamposValidos();

        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtDUI.Text = "";
            cmbCategoria.SelectedIndex = -1;
            cmbPelicula.Items.Clear();
            txtCantidad.Text = "";
            btnAgregar.Enabled = false;

        }

        private void InicializarDataGridView()
        {
            dgvReservas.Columns.Clear();
            dgvReservas.Columns.Add("Nombre", "Nombre");
            dgvReservas.Columns.Add("DUI", "DUI");
            dgvReservas.Columns.Add("Categoria", "Categoría");
            dgvReservas.Columns.Add("Pelicula", "Película");
            dgvReservas.Columns.Add("Cantidad", "Cantidad");

        }

        //Mascara para DUI
        private void txtDUI_Enter(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDUI.Text))
            {
                txtDUI.ForeColor = System.Drawing.Color.Gray;
                txtDUI.Text = "00000000-0";
                txtDUI.SelectAll();
            }
            else if (txtDUI.Text == "00000000-0")
            {
                txtDUI.SelectAll();
            }

        }

        //quitar mascara
        private void txtDUI_Leave(object sender, EventArgs e)
        {
            if (txtDUI.Text == "00000000-0")
            {
                txtDUI.Text = "";
                txtDUI.ForeColor = System.Drawing.Color.Black;
            }

        }
    }
} 