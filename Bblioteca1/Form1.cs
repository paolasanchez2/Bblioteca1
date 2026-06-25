using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Bblioteca1
{
    public partial class Form1 : Form
    {
        // 1. Declaración de variables y controles
        List<Libro> biblioteca = new List<Libro>();
        TextBox txtTitulo, txtAutor, txtFecha;
        ListBox lstLibros;
        Label lblContador;

        public Form1()
        {
            InitializeComponent();
            GenerarInterfaz();
        }

        private void GenerarInterfaz()
        {
            // Configuración del formulario
            this.Text = "Gestión de Biblioteca";
            this.Size = new Size(350, 450);

            // Inicialización de etiquetas y cuadros de texto
            Label lblT = new Label() { Text = "Título:", Location = new Point(20, 5), AutoSize = true };
            txtTitulo = new TextBox() { Location = new Point(20, 20), Width = 280 };

            Label lblA = new Label() { Text = "Autor:", Location = new Point(20, 45), AutoSize = true };
            txtAutor = new TextBox() { Location = new Point(20, 60), Width = 280 };

            Label lblF = new Label() { Text = "Fecha (dd/mm/aaaa):", Location = new Point(20, 85), AutoSize = true };
            txtFecha = new TextBox() { Location = new Point(20, 100), Width = 280 };

            // Botones
            Button btnGuardar = new Button() { Text = "Guardar Libro", Location = new Point(20, 130), Width = 135 };
            Button btnEliminar = new Button() { Text = "Eliminar Selección", Location = new Point(165, 130), Width = 135 };

            // Lista y Contador
            lstLibros = new ListBox() { Location = new Point(20, 160), Width = 280, Height = 150 };
            lblContador = new Label() { Location = new Point(20, 320), Width = 200, Text = "Total de libros: 0" };

            // Lógica del botón Guardar
            btnGuardar.Click += (s, e) => {
                if (string.IsNullOrWhiteSpace(txtTitulo.Text))
                {
                    MessageBox.Show("Por favor, ingresa un título.");
                    return;
                }
                Libro nuevoLibro = new Libro(txtTitulo.Text, txtAutor.Text, txtFecha.Text);
                biblioteca.Add(nuevoLibro);
                lstLibros.Items.Add(nuevoLibro.ObtenerResumen());
                lblContador.Text = $"Total de libros: {biblioteca.Count}";

                // Limpiar campos
                txtTitulo.Clear(); txtAutor.Clear(); txtFecha.Clear();
            };

            // Lógica del botón Eliminar
            btnEliminar.Click += (s, e) => {
                if (lstLibros.SelectedIndex != -1)
                {
                    int index = lstLibros.SelectedIndex;
                    biblioteca.RemoveAt(index);
                    lstLibros.Items.RemoveAt(index);
                    lblContador.Text = $"Total de libros: {biblioteca.Count}";
                }
            };

            // Agregar todo al formulario
            this.Controls.AddRange(new Control[] { lblT, txtTitulo, lblA, txtAutor, lblF, txtFecha, btnGuardar, btnEliminar, lstLibros, lblContador });
        }
    }
}