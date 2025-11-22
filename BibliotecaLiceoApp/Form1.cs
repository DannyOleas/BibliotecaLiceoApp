using System;
using System.Collections.Generic;
using System.Data; // Necesario para manejo de datos
using System.Drawing;
using System.Linq; // Necesario para la búsqueda (Where)
using System.Windows.Forms;

namespace BibliotecaLiceoApp
{
    // --- 1. CLASE MODELO (Representa un Libro) ---
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public string Categoria { get; set; }
        public int Stock { get; set; }
    }

    // --- 2. LÓGICA DEL FORMULARIO ---
    public partial class Form1 : Form
    {
        // Lista que actúa como base de datos temporal
        private List<Libro> listaLibros;

        public Form1()
        {
            // Esta línea es CRUCIAL: Conecta con el archivo Designer.cs
            InitializeComponent();

            // Cargamos los datos apenas abre la ventana
            CargarDatosIniciales();
        }

        // Método para crear libros falsos de prueba
        private void CargarDatosIniciales()
        {
            listaLibros = new List<Libro>
            {
                new Libro { Id = 101, Titulo = "Ingeniería de Software", Autor = "Ian Sommerville", Categoria = "Tecnología", Stock = 5 },
                new Libro { Id = 102, Titulo = "Análisis y Diseño de Sistemas", Autor = "Kendall & Kendall", Categoria = "Tecnología", Stock = 3 },
                new Libro { Id = 103, Titulo = "Clean Code", Autor = "Robert C. Martin", Categoria = "Programación", Stock = 0 }, // Stock 0 para probar error
                new Libro { Id = 104, Titulo = "Redes de Computadoras", Autor = "Andrew Tanenbaum", Categoria = "Redes", Stock = 2 },
                new Libro { Id = 105, Titulo = "Base de Datos II", Autor = "Silberschatz", Categoria = "Base de Datos", Stock = 4 },
                new Libro { Id = 106, Titulo = "Metodología de la Investigación", Autor = "Hernández Sampieri", Categoria = "Investigación", Stock = 8 }
            };

            // Mostrar estos libros en la tabla visual
            ActualizarGrilla(listaLibros);
        }

        // Método auxiliar para refrescar la tabla (DataGridView)
        private void ActualizarGrilla(List<Libro> datos)
        {
            gridLibros.DataSource = null;      // Limpiar origen anterior
            gridLibros.DataSource = datos;     // Asignar nuevos datos

            // Ocultar la columna ID para que se vea más limpio (Opcional)
            if (gridLibros.Columns["Id"] != null)
            {
                gridLibros.Columns["Id"].Visible = false;
            }
        }

        // --- EVENTOS (Las acciones del usuario) ---

        // 1. Evento BUSCAR: Se ejecuta cada vez que escribes una letra
        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.ToLower();

            // Filtramos la lista usando LINQ
            var librosFiltrados = listaLibros.Where(x =>
                x.Titulo.ToLower().Contains(busqueda) ||
                x.Autor.ToLower().Contains(busqueda) ||
                x.Categoria.ToLower().Contains(busqueda)
            ).ToList();

            ActualizarGrilla(librosFiltrados);
        }

        // 2. Evento PRESTAR: Se ejecuta al dar clic al botón verde
        private void BtnPrestar_Click(object sender, EventArgs e)
        {
            // Validación 1: ¿El usuario seleccionó algo?
            if (gridLibros.SelectedRows.Count == 0)
            {
                MessageBox.Show("⚠️ Por favor, selecciona un libro de la lista primero.",
                                "Selección requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Obtener el objeto Libro de la fila seleccionada
            Libro libroSeleccionado = (Libro)gridLibros.SelectedRows[0].DataBoundItem;

            // Validación 2: ¿Hay stock disponible? (Regla de Negocio)
            if (libroSeleccionado.Stock > 0)
            {
                // --- FLUJO PRINCIPAL (Éxito) ---
                libroSeleccionado.Stock--; // Restar 1 al inventario
                ActualizarGrilla(listaLibros); // Refrescar la pantalla para ver el cambio

                // Mensaje de confirmación
                string mensaje = $"✅ ¡PRÉSTAMO REGISTRADO!\n\n" +
                                 $"Libro: {libroSeleccionado.Titulo}\n" +
                                 $"Autor: {libroSeleccionado.Autor}\n" +
                                 $"Fecha Límite: {DateTime.Now.AddDays(7).ToShortDateString()}\n\n" +
                                 $"Captura esta pantalla como tu comprobante.";

                MessageBox.Show(mensaje, "Sistema Liceo Cristiano", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // --- FLUJO ALTERNATIVO (Fallo) ---
                MessageBox.Show("❌ Lo sentimos, el stock de este libro está agotado.\nIntenta reservar otra edición.",
                                "No Disponible", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}