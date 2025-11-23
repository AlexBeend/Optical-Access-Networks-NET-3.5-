using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Optical_Access_Networks__NET_3._5_
{
    public partial class AuthorizeWin : Form
    {

        public event Action<string> ChangeName;             // Переменные для передачи заполняемых значений "textBox_name" и "textBox_group"
        public event Action<string> ChangeGroup;            // для дальнейшей обработки в "GlobalWin" 

        public AuthorizeWin()
        {
            InitializeComponent();
        }

        private void button_ok_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox_name.Text) && !string.IsNullOrEmpty(textBox_group.Text))
            {
                MessageBox.Show("Заполните свои ФИО!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_name.BackColor = Color.LightPink;
                textBox_group.BackColor = SystemColors.Window;
            }
            else if (string.IsNullOrEmpty(textBox_group.Text) && !string.IsNullOrEmpty(textBox_name.Text))
            {
                MessageBox.Show("Заполните номер группы!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_group.BackColor = Color.LightPink;
                textBox_name.BackColor = SystemColors.Window;
            }
            else if (string.IsNullOrEmpty(textBox_group.Text) && string.IsNullOrEmpty(textBox_name.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox_name.BackColor = Color.LightPink;
                textBox_group.BackColor = Color.LightPink;
            }
            else
            {
                ChangeName?.Invoke(textBox_name.Text);                      // Заполнение переменных строковыми значениями
                ChangeGroup?.Invoke(textBox_group.Text);                    // из заполняемых полей "textBox"
                this.Close();
            }
        }

        private void textBox_name_TextChanged(object sender, EventArgs e)
        {
            textBox_name.BackColor = SystemColors.Window;                   // Установка цвета по умолчанию для "textBox_name"
        }

        private void textBox_group_TextChanged(object sender, EventArgs e)
        {
            textBox_group.BackColor = SystemColors.Window;                  // Установка цвета по умолчанию для "textBox_group"
        }

    }
}
