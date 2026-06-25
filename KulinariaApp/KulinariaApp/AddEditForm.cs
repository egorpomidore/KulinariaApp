using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KulinariaApp
{
    public partial class AddEditForm : Form
    {
        public AddEditForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void AddEditForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Проверяем, заполнено ли поле с названием
            if (string.IsNullOrWhiteSpace(textBoxName.Text)) // ← Здесь должно быть имя твоего TextBox'а
            {
                MessageBox.Show("Пожалуйста, введите название блюда.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Выходим из метода
            }

            // Если всё заполнено - показываем сообщение об успехе
            MessageBox.Show("Рецепт успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close(); // Закрываем форму
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
