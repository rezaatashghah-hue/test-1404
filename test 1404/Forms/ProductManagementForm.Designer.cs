namespace test_1404.Forms
{
    partial class ProductManagementForm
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
            productDataGridView = new DataGridView();
            label5 = new Label();
            priceProductTextBox = new TextBox();
            label6 = new Label();
            nameTextBox = new TextBox();
            label3 = new Label();
            label4 = new Label();
            inventoryTextBox = new TextBox();
            label2 = new Label();
            modelProdectTextBox = new TextBox();
            addProductButton = new Button();
            label1 = new Label();
            colorComboBox = new ComboBox();
            berandComboBox = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)productDataGridView).BeginInit();
            SuspendLayout();
            // 
            // productDataGridView
            // 
            productDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productDataGridView.Location = new Point(12, 250);
            productDataGridView.Name = "productDataGridView";
            productDataGridView.RowHeadersWidth = 51;
            productDataGridView.Size = new Size(776, 188);
            productDataGridView.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(719, 83);
            label5.Name = "label5";
            label5.Size = new Size(32, 20);
            label5.TabIndex = 39;
            label5.Text = "برند";
            // 
            // priceProductTextBox
            // 
            priceProductTextBox.Location = new Point(546, 26);
            priceProductTextBox.Name = "priceProductTextBox";
            priceProductTextBox.Size = new Size(125, 27);
            priceProductTextBox.TabIndex = 38;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(707, 33);
            label6.Name = "label6";
            label6.Size = new Size(45, 20);
            label6.TabIndex = 37;
            label6.Text = "قیمت";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(280, 80);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(125, 27);
            nameTextBox.TabIndex = 36;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(441, 87);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 35;
            label3.Text = "نام محصول";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(441, 26);
            label4.Name = "label4";
            label4.Size = new Size(33, 20);
            label4.TabIndex = 33;
            label4.Text = "رنگ";
            // 
            // inventoryTextBox
            // 
            inventoryTextBox.Location = new Point(12, 73);
            inventoryTextBox.Name = "inventoryTextBox";
            inventoryTextBox.Size = new Size(125, 27);
            inventoryTextBox.TabIndex = 32;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(173, 80);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 31;
            label2.Text = "موجودی";
            // 
            // modelProdectTextBox
            // 
            modelProdectTextBox.Location = new Point(12, 12);
            modelProdectTextBox.Name = "modelProdectTextBox";
            modelProdectTextBox.Size = new Size(125, 27);
            modelProdectTextBox.TabIndex = 30;
            // 
            // addProductButton
            // 
            addProductButton.Location = new Point(345, 192);
            addProductButton.Name = "addProductButton";
            addProductButton.Size = new Size(94, 29);
            addProductButton.TabIndex = 29;
            addProductButton.Text = "افزودن";
            addProductButton.UseVisualStyleBackColor = true;
            addProductButton.Click += addProductButton_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(173, 19);
            label1.Name = "label1";
            label1.Size = new Size(36, 20);
            label1.TabIndex = 28;
            label1.Text = "مدل";
            // 
            // colorComboBox
            // 
            colorComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            colorComboBox.FormattingEnabled = true;
            colorComboBox.Items.AddRange(new object[] { "قرمز", "نارنجی", "سرمه ای", "سیاه", "آبی", "سفید" });
            colorComboBox.Location = new Point(280, 26);
            colorComboBox.Name = "colorComboBox";
            colorComboBox.Size = new Size(151, 28);
            colorComboBox.TabIndex = 42;
            // 
            // berandComboBox
            // 
            berandComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            berandComboBox.FormattingEnabled = true;
            berandComboBox.Items.AddRange(new object[] { "سامسونگ", "الجی", "شیائومی", "نوکیا", "بلک بری", "اپل" });
            berandComboBox.Location = new Point(546, 84);
            berandComboBox.Name = "berandComboBox";
            berandComboBox.Size = new Size(151, 28);
            berandComboBox.TabIndex = 43;
            // 
            // ProductManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(berandComboBox);
            Controls.Add(colorComboBox);
            Controls.Add(productDataGridView);
            Controls.Add(label5);
            Controls.Add(priceProductTextBox);
            Controls.Add(label6);
            Controls.Add(nameTextBox);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(inventoryTextBox);
            Controls.Add(label2);
            Controls.Add(modelProdectTextBox);
            Controls.Add(addProductButton);
            Controls.Add(label1);
            Name = "ProductManagementForm";
            Text = "ProductManagementForm";
            ((System.ComponentModel.ISupportInitialize)productDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView productDataGridView;
        private Label label5;
        private TextBox priceProductTextBox;
        private Label label6;
        private TextBox nameTextBox;
        private Label label3;
        private Label label4;
        private TextBox inventoryTextBox;
        private Label label2;
        private TextBox modelProdectTextBox;
        private Button addProductButton;
        private Label label1;
        private ComboBox colorComboBox;
        private ComboBox berandComboBox;
    }
}