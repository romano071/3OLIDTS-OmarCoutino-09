using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;

namespace _3OLIDTS_OmarCoutino_09
{
    public partial class Form1 : Form
    {
        delegate void SetTexDelegate(string value);

        public SerialPort ArduinoPort { get; }
        public Form1()
        {
            InitializeComponent();
            this.btnDesconectar.Enabled = false;
            this.btnDesconectar.BackColor = System.Drawing.Color.Gray;
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM8"; //Determinado directamente por cada equipo
            ArduinoPort.BaudRate = 9600;
            ArduinoPort.DataBits = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btnConectar.Click += btnConectar_Click;

        }

        private void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            EscribirTxt(dato);
            //throw new NotImplementedException();
        }

        private void EscribirTxt(string dato)
        {
            if (InvokeRequired){
                try
                {
                    Invoke(new SetTexDelegate(EscribirTxt), dato);
                }
                catch{
                    System.Console.WriteLine("Error");
                }
            }else {
                lbTemperatura.Text = dato;
            }
        }

        private void btnConectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = false;
            btnDesconectar.Enabled = true;
            try {
                if (ArduinoPort.IsOpen){
                    ArduinoPort.Close();
                }
                if (int.TryParse(tbLimiteTemp.Text, out int temperaturaLimit)) {
                    string LimiteString = temperaturaLimit.ToString();
                    ArduinoPort.Write(LimiteString);
                } else{
                    MessageBox.Show("Ingrese los valores numericos en el limite de temperatura", "Error del valor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                lbConexion.Text = "Conexion OK";
                lbConexion.ForeColor = System.Drawing.Color.Lime;
            }catch {
                MessageBox.Show("Configure el puerto de comunicacion correcto o desconecte", "Error de puerto de comunicacion", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void btnDesconectar_Click(object sender, EventArgs e)
        {
            btnConectar.Enabled = false;
            btnDesconectar.Enabled = true;
            if (ArduinoPort.IsOpen)
            {
                ArduinoPort.Close();
            }
            lbConexion.Text = "Desconectado";
            lbConexion.ForeColor = System.Drawing.Color.Red;
            lbTemperatura.Text = "00.00";
        }
    }
}
