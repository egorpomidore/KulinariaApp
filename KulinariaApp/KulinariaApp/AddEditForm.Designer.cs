namespace KulinariaApp
{
    partial class AddEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBoxName1 = new System.Windows.Forms.Label();
            this.textBoxDescription1 = new System.Windows.Forms.Label();
            this.textBoxIngredients1 = new System.Windows.Forms.Label();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxIngredients = new System.Windows.Forms.TextBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // textBoxName1
            // 
            this.textBoxName1.AutoSize = true;
            this.textBoxName1.Location = new System.Drawing.Point(250, 138);
            this.textBoxName1.Name = "textBoxName1";
            this.textBoxName1.Size = new System.Drawing.Size(57, 13);
            this.textBoxName1.TabIndex = 0;
            this.textBoxName1.Text = "Название";
            this.textBoxName1.Click += new System.EventHandler(this.label1_Click);
            // 
            // textBoxDescription1
            // 
            this.textBoxDescription1.AutoSize = true;
            this.textBoxDescription1.Location = new System.Drawing.Point(250, 167);
            this.textBoxDescription1.Name = "textBoxDescription1";
            this.textBoxDescription1.Size = new System.Drawing.Size(57, 13);
            this.textBoxDescription1.TabIndex = 1;
            this.textBoxDescription1.Text = "Описание";
            this.textBoxDescription1.Click += new System.EventHandler(this.label2_Click);
            // 
            // textBoxIngredients1
            // 
            this.textBoxIngredients1.AutoSize = true;
            this.textBoxIngredients1.Location = new System.Drawing.Point(250, 196);
            this.textBoxIngredients1.Name = "textBoxIngredients1";
            this.textBoxIngredients1.Size = new System.Drawing.Size(75, 13);
            this.textBoxIngredients1.TabIndex = 2;
            this.textBoxIngredients1.Text = "Ингредиенты";
            this.textBoxIngredients1.Click += new System.EventHandler(this.label3_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.Location = new System.Drawing.Point(253, 289);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(307, 37);
            this.buttonCancel.TabIndex = 6;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(253, 246);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(307, 37);
            this.buttonSave.TabIndex = 6;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(425, 135);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(135, 20);
            this.textBoxName.TabIndex = 7;
            this.textBoxName.TextChanged += new System.EventHandler(this.textBoxName_TextChanged);
            // 
            // textBoxIngredients
            // 
            this.textBoxIngredients.Location = new System.Drawing.Point(425, 193);
            this.textBoxIngredients.Name = "textBoxIngredients";
            this.textBoxIngredients.Size = new System.Drawing.Size(135, 20);
            this.textBoxIngredients.TabIndex = 8;
            this.textBoxIngredients.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(425, 164);
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(135, 20);
            this.textBoxDescription.TabIndex = 10;
            // 
            // AddEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBoxDescription);
            this.Controls.Add(this.textBoxIngredients);
            this.Controls.Add(this.textBoxName);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.textBoxIngredients1);
            this.Controls.Add(this.textBoxDescription1);
            this.Controls.Add(this.textBoxName1);
            this.Name = "AddEditForm";
            this.Text = "Ингредиенты";
            this.Load += new System.EventHandler(this.AddEditForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label textBoxName1;
        private System.Windows.Forms.Label textBoxDescription1;
        private System.Windows.Forms.Label textBoxIngredients1;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxIngredients;
        private System.Windows.Forms.TextBox textBoxDescription;
    }
}