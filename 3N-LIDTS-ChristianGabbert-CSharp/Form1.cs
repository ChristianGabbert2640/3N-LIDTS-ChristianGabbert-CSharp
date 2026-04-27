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

namespace _3N_LIDTS_ChristianGabbert_CSharp
{
    public partial class Form1 : Form
    {
        delegate void SetTextDelegate(string valor);
        public SerialPort ArduinoPort 
        {
            get;
        }

        public Form1()
        {
            InitializeComponent(); 
            ArduinoPort = new System.IO.Ports.SerialPort();
            ArduinoPort.PortName = "COM4"; //nombre depende al equipo, solo se confirma conectando el arduino
            ArduinoPort.BaudRate = 8;
            ArduinoPort.ReadTimeout = 500;
            ArduinoPort.WriteTimeout = 500;
            ArduinoPort.DataReceived += new SerialDataReceivedEventHandler(DataReceivedHandler);
            this.btn_conectar.Click += btn_conectar_Click;
        }


        private void DataReceivedHandler(object sender, EventArgs e)
        {
            string dato = ArduinoPort.ReadLine();
            lbl_numero_temp.Text = dato;
            EscribirDato(dato);

        }

        private void EscribirDato(string dato)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new SetTextDelegate(EscribirDato));
                }
                catch { }
            }
            else
            {
                lbl_numero_temp.Text = dato;
            }
        }
        private void btn_conectar_Click(object sender, EventArgs e)
        {
            btn_conectar.Enabled = false;
            try
            {
                if (!ArduinoPort.IsOpen)
                    ArduinoPort.Open();
                if(int.TryParse(txt_temperatura.Text, out int TemperaturaLimite)){
                    string LimiteString = TemperaturaLimite.ToString();
                    ArduinoPort.Write(LimiteString);
                }
                else{
                    MessageBox.Show("Ingrese un valor correcto","Waza",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                lbl_conexion.Text = "Conectado";
                lbl_conexion.ForeColor = System.Drawing.Color.Lime;
            }
            catch {
                MessageBox.Show("Exito","Exito",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void btn_desconectar_Click(object sender, EventArgs e)
        {
            btn_conectar.Enabled = true;
            btn_desconectar.Enabled = false;
            if (ArduinoPort.IsOpen)
                ArduinoPort.Close();
            lbl_conexion.Text = "Desconectado";
            lbl_conexion.ForeColor = System.Drawing.Color.Red;
            lbl_numero_temp.Text = "00.0";
        }
    }
}
