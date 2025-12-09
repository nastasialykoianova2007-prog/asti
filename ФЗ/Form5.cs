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
    public partial class Form5 : Form
    {
        OleDbConnection conn = new OleDbConnection(@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FC.accdb");
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string FIO = textBox1.Text;
            string T = textBox2.Text;
            string D = textBox3.Text;
            string ins = "INSERT INTO Сотрудники VALUES ('" + FIO + "', '" + T + "', '" + D + "')";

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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
