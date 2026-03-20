using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace trabajadores_2749451
{
    public partial class Form1 : Form
    {
        public void CargarDatos()
        {
            OleDbConnection con = new OleDbConnection(conexion);
            con.Open();

            string query = "SELECT * FROM trabajadores";
            OleDbCommand cmd = new OleDbCommand(query, con);

            OleDbDataAdapter da = new OleDbDataAdapter(cmd);
            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvTrabajadores.DataSource = dt;

            con.Close();
        }

        string conexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\abc\OneDrive\Desktop\practica 10\trabajadores_2749451\trabajadores.BD.accdb";

       

        public Form1()
        {
            InitializeComponent();
      
            CargarDatos();
        }
        

        public void Mostrar()
        {
            
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            OleDbConnection con = new OleDbConnection(conexion);
            con.Open();

            string query = "INSERT INTO trabajadores (nombre, sueldo) VALUES (?, ?)";
            OleDbCommand cmd = new OleDbCommand(query, con);

            cmd.Parameters.AddWithValue("nombre", txtnombre.Text);
            cmd.Parameters.AddWithValue("sueldo", Convert.ToDouble(txtsueldo.Text));

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Guardado en la base 🎉");
        }

        private void btnaplicar_Click(object sender, EventArgs e)
        {

            {
                if (dgvTrabajadores.CurrentRow != null)
                {
                    // 1. Obtener datos de la fila seleccionada
                    int id = Convert.ToInt32(dgvTrabajadores.CurrentRow.Cells["id"].Value);
                    double sueldo = Convert.ToDouble(dgvTrabajadores.CurrentRow.Cells["sueldo"].Value);

                    // 2. Calcular nuevo sueldo
                    double nuevoSueldo = sueldo * 1.10;

                    // 3. Conectar a la base
                    OleDbConnection con = new OleDbConnection(conexion);
                    con.Open();

                    // 4. Actualizar en la base de datos
                    string query = "UPDATE trabajadores SET sueldo = ? WHERE id = ?";
                    OleDbCommand cmd = new OleDbCommand(query, con);

                    cmd.Parameters.AddWithValue("sueldo", nuevoSueldo);
                    cmd.Parameters.AddWithValue("id", id);

                    cmd.ExecuteNonQuery();
                    con.Close();

                    MessageBox.Show("Sueldo actualizado 💰");

                    // 5. Recargar datos
                    CargarDatos();

                } } }
        
        

        private void btnlimpiar_Click(object sender, EventArgs e)
        {
            txtnombre.Clear();
            txtsueldo.Clear();
            txtnombre.Focus();
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {
            
        {
            if (dgvTrabajadores.CurrentRow != null)
            {
                // 1. Obtener el ID
                int id = Convert.ToInt32(dgvTrabajadores.CurrentRow.Cells["id"].Value);

                // 2. Conectar a la base
                OleDbConnection con = new OleDbConnection(conexion);
                con.Open();

                // 3. Eliminar registro
                string query = "DELETE FROM trabajadores WHERE id = ?";
                OleDbCommand cmd = new OleDbCommand(query, con);

                cmd.Parameters.AddWithValue("id", id);

                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Eliminado correctamente 🗑️");

                // 4. Recargar datos
                CargarDatos();
            }
        }
    }
        

        private void dgvTrabajadores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}