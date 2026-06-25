namespace KulinariaApp
{
    partial class FormAddRecipe
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.Найти = new System.Windows.Forms.Button();
            this.Добавить = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.listBoxRecipes = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // Найти
            // 
            this.Найти.Location = new System.Drawing.Point(559, 33);
            this.Найти.Name = "Найти";
            this.Найти.Size = new System.Drawing.Size(148, 35);
            this.Найти.TabIndex = 1;
            this.Найти.Text = "Найти";
            this.Найти.UseVisualStyleBackColor = true;
            this.Найти.Click += new System.EventHandler(this.button1_Click);
            // 
            // Добавить
            // 
            this.Добавить.Location = new System.Drawing.Point(607, 358);
            this.Добавить.Name = "Добавить";
            this.Добавить.Size = new System.Drawing.Size(100, 37);
            this.Добавить.TabIndex = 2;
            this.Добавить.Text = "Добавить";
            this.Добавить.UseVisualStyleBackColor = true;
            this.Добавить.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(159, 41);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(394, 20);
            this.textBox1.TabIndex = 5;
            // 
            // listBoxRecipes
            // 
            this.listBoxRecipes.FormattingEnabled = true;
            this.listBoxRecipes.Location = new System.Drawing.Point(159, 87);
            this.listBoxRecipes.Name = "listBoxRecipes";
            this.listBoxRecipes.Size = new System.Drawing.Size(442, 303);
            this.listBoxRecipes.TabIndex = 6;
            // 
            // FormAddRecipe
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.listBoxRecipes);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.Добавить);
            this.Controls.Add(this.Найти);
            this.Name = "FormAddRecipe";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button Найти;
        private System.Windows.Forms.Button Добавить;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ListBox listBoxRecipes;
    }
}

