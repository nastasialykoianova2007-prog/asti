using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Фитнес_зал
{
    public partial class Form3 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FC.accdb");
        public Form3()
        {
            InitializeComponent();
            InitializeComboBox();
        }
        private void InitializeComboBox()
        {
            comboBox1.Items.Add("ПРО (месяц)");
            comboBox1.Items.Add("ПРО (год)");
            comboBox1.Items.Add("Студенческий");
            comboBox1.Items.Add("Семейный");
            comboBox1.Items.Add("Базовый (месяц)");
            comboBox1.Items.Add("Базовый (год)");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string F = textBox1.Text;
            string I = textBox2.Text;
            string O = textBox3.Text;
            string T = textBox4.Text;
            string A = comboBox1.SelectedItem.ToString();

            string ins = "INSERT INTO Клиенты VALUES ('" + F + "', '" + I + "', '" + O + "', '" + T + "', '" + A + "')";

            conn.Open();

            OleDbCommand dbCommand = new OleDbCommand(ins, conn);

            try
            {
                if (dbCommand.ExecuteNonQuery() != 1)
                {
                    MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
                }
                else
                {
                    MessageBox.Show("Данные добавлены", "Внимание!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
