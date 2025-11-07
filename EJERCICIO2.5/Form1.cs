using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EJERCICIO2._5
{
    public partial class Form1 : Form
        {
            Pila miPila = new Pila();

            public Form1()
            {
                InitializeComponent();
              
                lblMensaje.Text = "ESPERANDO DATOS.";
            }
            private void ActualizarListBox()
            {
                Pila pilaAuxiliar = new Pila();

                while (!miPila.EstaVacia())
                {
                    pilaAuxiliar.Push(miPila.Pop());
                }

                lbxPila.Items.Clear();

                if (pilaAuxiliar.EstaVacia())
                {
                    lbxPila.Items.Add("PILA VACIA");
                }
                else
                {
                    lbxPila.Items.Add("TOP");

                    while (!pilaAuxiliar.EstaVacia())
                    {
                        int dato = pilaAuxiliar.Pop();
                        miPila.Push(dato);
                        lbxPila.Items.Add($"DATO: {dato}"); 
                    }
                    lbxPila.Items.Add("BASE");
                }
            }
            private void btnPush_Click(object sender, EventArgs e)
            {
                if (int.TryParse(txtValor.Text, out int valor))
                {
                    miPila.Push(valor);
                    lblMensaje.Text = $"INSERTADO: {valor}";

                    ActualizarListBox();

                    txtValor.Clear();
                    txtValor.Focus();
                }
                else
                {
                    MessageBox.Show("INGRESE UN NUMERO VALIDO", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            private void btnPeek_Click(object sender, EventArgs e)
            {
                try
                {
                    int cima = miPila.Peek();
                    lblMensaje.Text = $"CIMA: {cima}";
                }
                catch (InvalidOperationException ex)
                {
                    lblMensaje.Text = $"ERROR: {ex.Message}";
                }
            }
            private void btnPop_Click(object sender, EventArgs e)
            {
                try
                {
                    int extraido = miPila.Pop();
                    lblMensaje.Text = $"EXTRAIDO: {extraido}";

                    ActualizarListBox(); 
                }
                catch (InvalidOperationException ex)
                {
                    lblMensaje.Text = $"ERROR: {ex.Message}";
                }
            }
    }
}
    

