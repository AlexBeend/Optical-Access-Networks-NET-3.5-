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
    public partial class GlobalWin : Form
    {

        private void OnCorrectAllow(bool enable)
        {
            btn_realize.Enabled = enable;
            btn_realize.BackColor = SystemColors.Window;
            btn_allow.BackColor = Color.Gray;
            btn_allow.FlatAppearance.BorderColor = Color.LawnGreen;
        }

        private void OnChangeName(string data)
        {
            // Заполнение текста ФИО
            label_name.Text = data;
        }

        private void OnChangeGroup(string data)
        {
            // Заполнение текста учебной группы
            label_group.Text = data;
        }

        public GlobalWin()
        {
            InitializeComponent();
        }

        private void btn_reg_Click(object sender, EventArgs e)
        {
            AuthorizeWin authorize = new AuthorizeWin();
            authorize.ChangeName += OnChangeName;               // <Передача значения ФИО для "label_name">
            authorize.ChangeGroup += OnChangeGroup;             // <Передача значения учебной группы для "label_group">
            authorize.ShowDialog();                             // <Открытие окна авторизации при нажатии на кнопку "Регистрация">

            //   |     Проверка заполнения полей ФИО при регистрации                            |  
            //   |     Если поля заполнены - окно регистрации закрывается (нажатием "ОК");      |
            //  \|/    Кнопки "Теория", "Метод. указания" и "Допуск" становятся активными      \|/

            if (string.IsNullOrEmpty(label_group.Text) || string.IsNullOrEmpty(label_name.Text))
            {
                btn_reg.Enabled = true;
            }
            else
            {
                btn_reg.Enabled = false;                        // <Регистрация>
                btn_theory.Enabled = true;                      // <Теория>
                btn_method.Enabled = true;                      // <Методические указания>
                btn_allow.Enabled = true;                       // <Допуск>
                btn_reg.BackColor = Color.Gray;
                btn_reg.FlatAppearance.BorderColor = Color.LawnGreen;
                btn_method.BackColor = SystemColors.Window;
                btn_theory.BackColor = SystemColors.Window;
                btn_allow.BackColor = SystemColors.Window;
            }
        }

        private void btn_allow_Click(object sender, EventArgs e)
        {
            AllowWin allow = new AllowWin();
            allow.ShowDialog();
            btn_allow.Enabled=false;
            OnCorrectAllow(Enabled);
        }

        private void btn_realize_Click(object sender, EventArgs e)
        {
            RealizeWin realize = new RealizeWin();
            if (Application.OpenForms.OfType<RealizeWin>().Any())
            {
                MessageBox.Show("Выполнение уже начато!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                realize.Show();
            }
        }
    }
}
