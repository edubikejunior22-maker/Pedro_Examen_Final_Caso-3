using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Pedro_Examen_Final
{
    public partial class frmPrestamos : Form
    {
       
        private const decimal MORA_POR_DIA = 25m;       
        private const int DIAS_MIN = 1;                 
        private const int DIAS_MAX = 15;                
        private const int LONGITUD_CODIGO = 4;          
        private const string TEXTO_RESULTADO_INICIAL = "Retraso: 0 días   Mora: RD$ 0.00";

       
        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

        
        private decimal totalMora = 0m;        
        private bool prestamoActivo = false;   
        private DateTime fechaLimite;          

        public frmPrestamos()
        {
            InitializeComponent();
        }

        
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            
            if (!ValidarPrestamo())
            {
                MessageBox.Show("Hay campos inválidos. Revise los íconos de error.", "Datos inválidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

          
            int dias = int.Parse(txtDias.Text.Trim());
            fechaLimite = dtpPrestamo.Value.Date.AddDays(dias);
            lblFechaLimite.Text = "Fecha límite: " + fechaLimite.ToString("dd/MM/yyyy", Cultura);
            lblResultado.Text = TEXTO_RESULTADO_INICIAL;

            
            prestamoActivo = true;
            BloquearDatos(true);
        }

        
        private void btnDevolver_Click(object sender, EventArgs e)
        {
           
            if (!prestamoActivo)
            {
                MessageBox.Show("No hay ningún préstamo registrado para devolver.", "Sin préstamo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                epValidacion.SetError(dtpDevolucion, "La devolución no puede ser anterior a la fecha del préstamo.");
                MessageBox.Show("Hay campos inválidos. Revise los íconos de error.", "Datos inválidos",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            epValidacion.SetError(dtpDevolucion, "");

            
            DialogResult respuesta = MessageBox.Show("¿Confirma la devolución del libro?", "Confirmar devolución",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
            {
                return;
            }

           
            int diasRetraso = (dtpDevolucion.Value.Date - fechaLimite).Days;
            if (diasRetraso < 0)
            {
                diasRetraso = 0;
            }
            decimal mora = diasRetraso * MORA_POR_DIA;

            
            if (diasRetraso > 0)
            {
                MessageBox.Show("El libro se entrega con retraso.", "Entrega tardía",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

           
            totalMora += mora;
            lblResultado.Text = "Retraso: " + diasRetraso + " días   Mora: " + Moneda(mora);

            MessageBox.Show("Días de retraso: " + diasRetraso + "\nMora a pagar: " + Moneda(mora) +
                "\nMora acumulada: " + Moneda(totalMora), "Resultado de la devolución",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            prestamoActivo = false;
            BloquearDatos(false);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

       

        
        private bool ValidarPrestamo()
        {
            bool valido = true;

            
            if (!EsNombreValido(txtEstudiante.Text.Trim()))
            {
                epValidacion.SetError(txtEstudiante, "Escriba un nombre sin números ni símbolos.");
                valido = false;
            }
            else
            {
                epValidacion.SetError(txtEstudiante, "");
            }

            
            if (!EsCodigoValido(txtCodigo.Text.Trim()))
            {
                epValidacion.SetError(txtCodigo, "El código debe tener " + LONGITUD_CODIGO + " dígitos.");
                valido = false;
            }
            else
            {
                epValidacion.SetError(txtCodigo, "");
            }

         
            if (txtTitulo.Text.Trim() == "")
            {
                epValidacion.SetError(txtTitulo, "Escriba el título del libro.");
                valido = false;
            }
            else
            {
                epValidacion.SetError(txtTitulo, "");
            }

            
            int dias;
            if (!int.TryParse(txtDias.Text.Trim(), out dias) || dias < DIAS_MIN || dias > DIAS_MAX)
            {
                epValidacion.SetError(txtDias, "Debe ser un entero entre " + DIAS_MIN + " y " + DIAS_MAX + ".");
                valido = false;
            }
            else
            {
                epValidacion.SetError(txtDias, "");
            }

            return valido;
        }

        
        private bool EsNombreValido(string texto)
        {
            if (texto == "")
            {
                return false;
            }

            foreach (char c in texto)
            {
                if (!char.IsLetter(c) && c != ' ')
                {
                    return false;
                }
            }
            return true;
        }

        
        private bool EsCodigoValido(string texto)
        {
            if (texto.Length != LONGITUD_CODIGO)
            {
                return false;
            }

            foreach (char c in texto)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }

        
        private void BloquearDatos(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            dtpPrestamo.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
        }

        
        private string Moneda(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", Cultura);
        }
    }
}