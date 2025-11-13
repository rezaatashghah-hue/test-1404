namespace test_1404.Forms
{
    partial class UserManagementForm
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
            userDataGridView = new DataGridView();
            sabteUserButton = new Button();
            resetUserButton = new Button();
            nationalCodTextBox = new TextBox();
            label5 = new Label();
            firstNameTextBox = new TextBox();
            label6 = new Label();
            emailTextBox = new TextBox();
            label3 = new Label();
            lastNameTextBox = new TextBox();
            label4 = new Label();
            birthDateTextBox = new TextBox();
            birthData = new Label();
            phoneNumberTextBox = new TextBox();
            label1 = new Label();
            postalCodeTextBox = new TextBox();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)userDataGridView).BeginInit();
            SuspendLayout();
            // 
            // userDataGridView
            // 
            userDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            userDataGridView.Location = new Point(22, 250);
            userDataGridView.Name = "userDataGridView";
            userDataGridView.RowHeadersWidth = 51;
            userDataGridView.Size = new Size(756, 188);
            userDataGridView.TabIndex = 56;
            // 
            // sabteUserButton
            // 
            sabteUserButton.Location = new Point(107, 140);
            sabteUserButton.Name = "sabteUserButton";
            sabteUserButton.Size = new Size(94, 29);
            sabteUserButton.TabIndex = 48;
            sabteUserButton.Text = "ثبت نام";
            sabteUserButton.UseVisualStyleBackColor = true;
            sabteUserButton.Click += sabteUserButton_Click;
            // 
            // resetUserButton
            // 
            resetUserButton.Location = new Point(669, 155);
            resetUserButton.Name = "resetUserButton";
            resetUserButton.Size = new Size(94, 29);
            resetUserButton.TabIndex = 49;
            resetUserButton.Text = "ویرایش";
            resetUserButton.UseVisualStyleBackColor = true;
            resetUserButton.Click += resetUserButton_Click;
            // 
            // nationalCodTextBox
            // 
            nationalCodTextBox.Location = new Point(556, 87);
            nationalCodTextBox.Name = "nationalCodTextBox";
            nationalCodTextBox.Size = new Size(125, 27);
            nationalCodTextBox.TabIndex = 45;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(717, 87);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 55;
            label5.Text = "کد ملی";
            // 
            // firstNameTextBox
            // 
            firstNameTextBox.Location = new Point(556, 26);
            firstNameTextBox.Name = "firstNameTextBox";
            firstNameTextBox.Size = new Size(125, 27);
            firstNameTextBox.TabIndex = 42;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(717, 29);
            label6.Name = "label6";
            label6.Size = new Size(27, 20);
            label6.TabIndex = 54;
            label6.Text = "نام";
            // 
            // emailTextBox
            // 
            emailTextBox.Location = new Point(290, 80);
            emailTextBox.Name = "emailTextBox";
            emailTextBox.Size = new Size(125, 27);
            emailTextBox.TabIndex = 46;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(451, 87);
            label3.Name = "label3";
            label3.Size = new Size(42, 20);
            label3.TabIndex = 53;
            label3.Text = "ایمیل";
            // 
            // lastNameTextBox
            // 
            lastNameTextBox.Location = new Point(290, 19);
            lastNameTextBox.Name = "lastNameTextBox";
            lastNameTextBox.Size = new Size(125, 27);
            lastNameTextBox.TabIndex = 43;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(451, 26);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 52;
            label4.Text = "نام خانوادگی";
            // 
            // birthDateTextBox
            // 
            birthDateTextBox.Location = new Point(22, 73);
            birthDateTextBox.Name = "birthDateTextBox";
            birthDateTextBox.Size = new Size(125, 27);
            birthDateTextBox.TabIndex = 47;
            // 
            // birthData
            // 
            birthData.AutoSize = true;
            birthData.Location = new Point(183, 80);
            birthData.Name = "birthData";
            birthData.Size = new Size(69, 20);
            birthData.TabIndex = 51;
            birthData.Text = "تاریخ تولد";
            // 
            // phoneNumberTextBox
            // 
            phoneNumberTextBox.Location = new Point(22, 12);
            phoneNumberTextBox.Name = "phoneNumberTextBox";
            phoneNumberTextBox.Size = new Size(125, 27);
            phoneNumberTextBox.TabIndex = 44;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(183, 19);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 50;
            label1.Text = "شماره موبایل";
            // 
            // postalCodeTextBox
            // 
            postalCodeTextBox.Location = new Point(290, 142);
            postalCodeTextBox.Name = "postalCodeTextBox";
            postalCodeTextBox.Size = new Size(125, 27);
            postalCodeTextBox.TabIndex = 57;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(451, 155);
            label2.Name = "label2";
            label2.Size = new Size(61, 20);
            label2.TabIndex = 58;
            label2.Text = "کدپستی";
            // 
            // UserManagementForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(postalCodeTextBox);
            Controls.Add(userDataGridView);
            Controls.Add(sabteUserButton);
            Controls.Add(resetUserButton);
            Controls.Add(nationalCodTextBox);
            Controls.Add(label5);
            Controls.Add(firstNameTextBox);
            Controls.Add(label6);
            Controls.Add(emailTextBox);
            Controls.Add(label3);
            Controls.Add(lastNameTextBox);
            Controls.Add(label4);
            Controls.Add(birthDateTextBox);
            Controls.Add(birthData);
            Controls.Add(phoneNumberTextBox);
            Controls.Add(label1);
            Name = "UserManagementForm";
            Text = "UserManagementForm";
            ((System.ComponentModel.ISupportInitialize)userDataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView userDataGridView;
        private Button sabteUserButton;
        private Button resetUserButton;
        private TextBox nationalCodTextBox;
        private Label label5;
        private TextBox firstNameTextBox;
        private Label label6;
        private TextBox emailTextBox;
        private Label label3;
        private TextBox lastNameTextBox;
        private Label label4;
        private TextBox birthDateTextBox;
        private Label birthData;
        private TextBox phoneNumberTextBox;
        private Label label1;
        private TextBox postalCodeTextBox;
        private Label label2;
    }
}