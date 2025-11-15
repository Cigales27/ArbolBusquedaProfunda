using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace arbol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Nodo q1 = new Nodo();
            q1.Nombre = 1;
            Nodo q2 = new Nodo();
            q2.Nombre = 2;
            Nodo q3 = new Nodo();
            q3.Nombre = 3;
            Nodo q4 = new Nodo();
            q4.Nombre = 4;
            Nodo q5 = new Nodo();
            q5.Nombre = 5;
            Nodo q6 = new Nodo();
            q6.Nombre = 6;
            Nodo q7 = new Nodo();
            q7.Nombre = 7;
            Nodo q8 = new Nodo();
            q8.Nombre = 8;
            Nodo q9 = new Nodo();
            q9.Nombre = 9;
            Nodo q10 = new Nodo();
            q10.Nombre = 10;
            Nodo q11 = new Nodo();
            q11.Nombre = 11;
            Nodo q12 = new Nodo();
            q12.Nombre = 12;
            Nodo q13 = new Nodo();
            q13.Nombre = 13;
            Nodo q14 = new Nodo();
            q14.Nombre = 14;

            q1.AgregarEstado(q2);
            q1.AgregarEstado(q3);
            q1.AgregarEstado(q4);

            q2.AgregarEstado(q5);
            q2.AgregarEstado(q6);

            q5.AgregarEstado(q10);
            q5.AgregarEstado(q11);
            q5.AgregarEstado(q12);

            q3.AgregarEstado(q7);
            q7.AgregarEstado(q13);
            q4.AgregarEstado(q8);
            q4.AgregarEstado(q9);
            q9.AgregarEstado(q14);

            Nodo resultado = q1.BusquedaCapa(q1, 7);

            if (resultado != null)
            {
                MessageBox.Show("Nodo encontrado: " + resultado.Nombre);
            }
            else
            {
                MessageBox.Show("Nodo no encontrado");
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Nodo q1 = new Nodo();
            q1.Nombre = 1;
            Nodo q2 = new Nodo();
            q2.Nombre = 2;
            Nodo q3 = new Nodo();
            q3.Nombre = 3;
            Nodo q4 = new Nodo();
            q4.Nombre = 4;
            Nodo q5 = new Nodo();
            q5.Nombre = 5;
            Nodo q6 = new Nodo();
            q6.Nombre = 6;
            Nodo q7 = new Nodo();
            q7.Nombre = 7;
            Nodo q8 = new Nodo();
            q8.Nombre = 8;
            Nodo q9 = new Nodo();
            q9.Nombre = 9;
            Nodo q10 = new Nodo();
            q10.Nombre = 10;
            Nodo q11 = new Nodo();
            q11.Nombre = 11;
            Nodo q12 = new Nodo();
            q12.Nombre = 12;
            Nodo q13 = new Nodo();
            q13.Nombre = 13;
            Nodo q14 = new Nodo();
            q14.Nombre = 14;

            q1.AgregarEstado(q2);
            q1.AgregarEstado(q3);
            q1.AgregarEstado(q4);

            q2.AgregarEstado(q5);
            q2.AgregarEstado(q6);

            q5.AgregarEstado(q10);
            q5.AgregarEstado(q11);
            q5.AgregarEstado(q12);

            q3.AgregarEstado(q7);
            q7.AgregarEstado(q13);
            q4.AgregarEstado(q8);
            q4.AgregarEstado(q9);
            q9.AgregarEstado(q14);

            Nodo resultado = q1.BuscarEstado(q1, 7);

            if (resultado != null)
            {
                MessageBox.Show("Nodo encontrado: " + resultado.Nombre);
            }
            else
            {
                MessageBox.Show("Nodo no encontrado");

            }
        }

    }
}