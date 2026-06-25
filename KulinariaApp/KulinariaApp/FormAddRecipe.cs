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
    public partial class FormAddRecipe : Form
    {
        private void LoadRecipesFromXML()
        {
            string filePath = "Recipes.xml";
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    // Загружаем XML и выводим названия в ListBox
                    System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
                    doc.Load(filePath);
                    System.Xml.XmlNodeList recipeNodes = doc.SelectNodes("/recipes/recipe");

                    listBoxRecipes.Items.Clear(); // Очищаем список
                    foreach (System.Xml.XmlNode node in recipeNodes)
                    {
                        string name = node.SelectSingleNode("name")?.InnerText;
                        if (!string.IsNullOrEmpty(name))
                            listBoxRecipes.Items.Add(name);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке XML: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Файл Recipes.xml не найден.");
            }
        }

        public FormAddRecipe()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddEditForm addForm = new AddEditForm(); // ← Открываем форму добавления
            addForm.ShowDialog(); // ← Показываем её как диалоговое окно

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadRecipesFromXML();
        }
    }
}
