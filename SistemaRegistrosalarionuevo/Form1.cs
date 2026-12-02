using System.Data.SqlClient;
namespace sistemasRegistrosSalario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {





            //PROYECTO: SISTEMAS DE RESGISTRO DE SALARIO 
        }
        decimal[] salariosGuardados = new decimal[10];
        int posicion = 0;

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Variables 
            string nombreEmpleado = txt_Nombre.Text;
            decimal salarioBruto = Convert.ToDecimal(txt_salarioB.Text);
            decimal porcentajeAFP = 0.0725m; //Descuento de AFP (725% = 0.0725)
          
            decimal AFP;

            //primera operacion multiplicacion
            AFP = (salarioBruto * porcentajeAFP);

            txt_AFP.Text = AFP.ToString("N2");

            decimal salarioNeto;

            //segunda operacion resta

            salarioNeto = (salarioBruto - AFP);

            txt_salarioN.Text = salarioNeto.ToString("N2");



            //segunda operacion salarios
            if (posicion < salariosGuardados.Length)
            {
                salariosGuardados[posicion] = salarioNeto;
                posicion++; // Avanza a la siguiente posicion del areglo 
                MessageBox.Show("¡salario guardado en el arreglo con èxito!");
            }
            else
            {
                MessageBox.Show("Ya està lleno, no se pueden guardar màs salarios. ");
            }
            Conexion conexion = new Conexion();


            using (var cn = conexion.Conectar())
            {
                try
                {
                    cn.Open();
                    MessageBox.Show("¡Conexión exitosa con SQL Server!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error de conexión: " + ex.Message);
                }

            }
            using var cn2 = new Conexion().Conectar();

            cn2.Open();
            new SqlCommand(FormattableString.Invariant($"INSERT INTO registroSalario (nombreEmpleado, salarioBruto, porcentajeAFP, AFP, salarioNeto)VALUES ('{nombreEmpleado}', {salarioBruto},{porcentajeAFP}, {AFP},{salarioNeto})"), cn2).ExecuteNonQuery();


        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            //limpiar los datos del formulario para ingrsar otros nuevos datos
            txt_Nombre.Clear();
            txt_salarioB.Clear();
            txt_AFP.Clear();
            txt_salarioN.Clear();
            //Dejar el cursor en el campo Nombre
            txt_Nombre.Focus();

        }

        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        private void AFP_Click(object sender, EventArgs e)
        {

        }

        private void salarioBruto_Click(object sender, EventArgs e)
        {

        }

        private void txt_Nombre_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
