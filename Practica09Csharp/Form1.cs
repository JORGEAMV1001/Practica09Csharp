using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Text;
using System.IO.Ports;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica09Csharp
{
    public partial class Form1 : Form
    {
         delegate void setTextDelegate(string value);

        public SerialPort ArduinoPort
        {
            get;
        }
        public Form1()
        {
            InitializeComponent();
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM5";
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DatareceivedHandler);

            this.Btnconectar.Click += Btnconectar_Click_1;
        }

        private void DatareceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
        }

        private void EscribirTxt(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new setTextDelegate(EscribirTxt), dato);
                }
                catch { }
            }
            else
            {
                lbltemperatura.Text = dato;
            }
        }

        private void Btnconectar_Click_1(object sender, EventArgs e)
        {
            Btndesconectar.Enabled = true;

            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                }
                if (int.TryParse(tblim.Text, out int temperatureLimpit))
                {
                    string limitstring = temperatureLimpit.ToString();
                    ArduinoPort.Write(limitstring);
                }
                else
                {
                    MessageBox.Show("Ingrese un valor numérico válido para el límite de temperatura.", "Error de entrada", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lblconexion.Text = "Conectado";
                lblconexion.ForeColor = Color.Green;
            }
            catch
            {
                MessageBox.Show("No se pudo establecer la conexión con el Arduino. Verifique la configuración del puerto.", "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btndesconectar_Click(object sender, EventArgs e)
        {
            Btnconectar.Enabled = true;
            Btndesconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lblconexion.Text = "Desconectado";
            lblconexion.ForeColor = Color.Red;
            lbltemperatura.Text = "00.0";
        }
    }
}