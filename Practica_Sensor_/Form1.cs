using System;
using System.IO.Ports;
using System.Windows.Forms;

namespace Practica_Sensor_
{
    public partial class Form1 : Form
    {
        bool ledEncendido = false; // Estado actual del LED

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string[] puertos = SerialPort.GetPortNames();
            cmbPuertos.Items.AddRange(puertos);

            if (puertos.Length > 0)
                cmbPuertos.SelectedIndex = 0;

            txtEstado.Text = "Desconectado";
            txtEstadoLED.Text = "Desconocido";
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!serialPort1.IsOpen)
                {
                    serialPort1.PortName = cmbPuertos.SelectedItem.ToString();
                    serialPort1.BaudRate = 9600;
                    serialPort1.Open();
                    txtEstado.Text = "Conectado (" + serialPort1.PortName + ")";
                    timer1.Enabled = true;
                    btnConectar.Text = "Desconectar";
                }
                else
                {
                    serialPort1.Close();
                    txtEstado.Text = "Desconectado";
                    timer1.Enabled = false;
                    btnConectar.Text = "Conectar";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            try
            {
                string data = serialPort1.ReadExisting();

                if (data.Contains("L:"))
                {
                    int start = data.IndexOf("L:") + 2;
                    string value = data.Substring(start).Trim();
                    txtValor.Text = value;

                    int luz = Convert.ToInt32(value);

                    // Determina el estado del LED según el valor del LDR
                    if (luz < 400)
                    {
                        txtEstadoLED.Text = "LED Encendido";
                        ledEncendido = true;
                    }
                    else
                    {
                        txtEstadoLED.Text = "LED Apagado";
                        ledEncendido = false;
                    }
                }
            }
            catch { }
        }

        private void btnAutomatico_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write("A");
                txtEstado.Text = "Modo automático activado";
            }
        }

        private void btnManual_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write("M");
                txtEstado.Text = "Modo manual activado";
            }
        }

        private void btnEncender_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write("1");
                txtEstado.Text = "LED Encendido (manual)";
                txtEstadoLED.Text = "LED Encendido";
                ledEncendido = true;
            }
        }

        private void btnApagar_Click(object sender, EventArgs e)
        {
            if (serialPort1.IsOpen)
            {
                serialPort1.Write("0");
                txtEstado.Text = "LED Apagado (manual)";
                txtEstadoLED.Text = "LED Apagado";
                ledEncendido = false;
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();
        }
    }
}