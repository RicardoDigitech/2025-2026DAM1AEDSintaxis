using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAM_1A_ED_Sintaxis
{
    public partial class Form1 : Form
    {

        //private int contador = 0;
        private int numeroIntentos = 0;
        private Random gen = new Random();

        public Form1()
        {
            InitializeComponent();

            // SINTAXIS
            /*
            // Variables enteras
            int numerosGenerales = 1;
            long numerosLargos = 1;
            short numerosCortos = 1;

            int numeroSeparado;
            numeroSeparado = 1;

            // Variables reales
            float numeroConDecimales = 1.1f;
            double numeroDecimalGrande = 1.1;

            // Variables char
            char caracter = '%';

            // Variables lógicas
            bool logica1 = true;
            bool logica2 = false;

            // Variables de texto
            String textoJava = "Java";
            string textoCSharp = "CSharp";

            // Conversiones
            string numeroFormatoTexto = "123";
            int numeroFormatoNumero;
            numeroFormatoNumero =
                Convert.ToInt32(numeroFormatoTexto);

            float x = 1.1f;
            int y;
            y = (int)x;

            // Operadores aritméticos
            float suma = x + y;
            float resta = x - y;
            float multiplicacion = x * y;
            float division = x / y;
            float modulo = x % y;

            // Operadores relacionales
            bool menor = x < y;
            bool menorIgual = x <= y;
            bool mayor = x > y;
            bool mayorIgual = x >= y;
            bool igual = x == y;
            bool distinto = x != y;

            // Operadores lógicos
            bool and = igual && igual;
            bool or = igual || igual;
            bool not = !igual;

            // Condicionales
            if (and == not)
            {
                MessageBox.Show("Hola");
            }
            else if (and == or)
            {
                MessageBox.Show("---");
            }
            else
            {
                MessageBox.Show("???");
            }

            switch (numerosGenerales)
            {
                case 10:
                    MessageBox.Show("Diez");
                    break;
                case 25:
                    MessageBox.Show("===");
                    break;
                case 99:
                    MessageBox.Show("···");
                    break;
                case 20:
                case 40:
                case 60:
                    MessageBox.Show("!!!");
                    break;
                default:
                    MessageBox.Show("///");
                    break;
            }

            // Bucles
            while (igual == igual)
            {
                MessageBox.Show("Me repito");
            }

            do
            {
                MessageBox.Show("Me repito otra vez");
            } while (igual == igual);

            for (int i = 0; i < 10; i++)
            {
                MessageBox.Show(Convert.ToString(i));
            }
            */
            // --------

            numeroIntentos++;
            int numero = gen.Next(0, 99);
            lblEdad.Text = numero + " año(s)";
        }

        private void btnCorrecto_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "He necesitado estos intentos: "
                + numeroIntentos);
        }

        private void btnIncorrecto_Click(object sender, EventArgs e)
        {
            numeroIntentos++;
            int numero = gen.Next(0, 99);
            lblEdad.Text = numero + " año(s)";
        }
    }
}
