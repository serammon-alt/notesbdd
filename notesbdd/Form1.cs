using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace notesbdd
{
    public partial class Form1 : Form
    {
        private MongoService _mongo;

        public Form1()
        {
            InitializeComponent();
            _mongo = new MongoService();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarNotas();
        }

        private void CargarNotas()
        {
            dgvNotas.DataSource = null;
            dgvNotas.DataSource = _mongo.ObtenerTodas();
        }

        private List<string> ParseTags(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return new List<string>();
            return input.Split(',').Select(t => t.Trim()).ToList();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtTitulo.Text.Trim() == "" || txtContenido.Text.Trim() == "")
            {
                MessageBox.Show("Título y contenido son obligatorios.");
                return;
            }

            var nota = new Nota
            {
                Titulo = txtTitulo.Text,
                Contenido = txtContenido.Text,
                FechaCreacion = DateTime.Now,
                Tags = ParseTags(txtTags.Text)
            };

            _mongo.Agregar(nota);
            CargarNotas();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvNotas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una nota para editar.");
                return;
            }

            var nota = (Nota)dgvNotas.CurrentRow.DataBoundItem;

            nota.Titulo = txtTitulo.Text;
            nota.Contenido = txtContenido.Text;
            nota.Tags = ParseTags(txtTags.Text);

            _mongo.Actualizar(nota.Id, nota);
            CargarNotas();
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvNotas.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una nota para eliminar.");
                return;
            }

            var nota = (Nota)dgvNotas.CurrentRow.DataBoundItem;

            _mongo.Eliminar(nota.Id);
            CargarNotas();
        }

        private void dgvNotas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvNotas.CurrentRow == null) return;

            var nota = (Nota)dgvNotas.CurrentRow.DataBoundItem;

            txtTitulo.Text = nota.Titulo;
            txtContenido.Text = nota.Contenido;
            txtTags.Text = string.Join(", ", nota.Tags);
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarNotas();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                CargarNotas();
                return;
            }

            dgvNotas.DataSource = _mongo.BuscarPorTitulo(txtBuscar.Text);
        }
    }
}
