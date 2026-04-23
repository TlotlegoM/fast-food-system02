namespace fast_food_system
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            rdoCash = new RadioButton();
            rdoCard = new RadioButton();
            Total = new Label();
            btnExit = new Button();
            btnClear = new Button();
            btnCalculate = new Button();
            txtTotal = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            chkChips = new CheckBox();
            chkBurger = new CheckBox();
            chkDrink = new CheckBox();
            chkPizza = new CheckBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rdoCash);
            groupBox1.Controls.Add(rdoCard);
            groupBox1.Location = new Point(586, 115);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 125);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Payment Methods";
            // 
            // rdoCash
            // 
            rdoCash.AutoSize = true;
            rdoCash.Location = new Point(6, 42);
            rdoCash.Name = "rdoCash";
            rdoCash.Size = new Size(61, 24);
            rdoCash.TabIndex = 9;
            rdoCash.TabStop = true;
            rdoCash.Text = "Cash";
            rdoCash.UseVisualStyleBackColor = true;
            // 
            // rdoCard
            // 
            rdoCard.AutoSize = true;
            rdoCard.Location = new Point(6, 85);
            rdoCard.Name = "rdoCard";
            rdoCard.Size = new Size(122, 24);
            rdoCard.TabIndex = 10;
            rdoCard.TabStop = true;
            rdoCard.Text = "Card @ 15.5%";
            rdoCard.UseVisualStyleBackColor = true;
            // 
            // Total
            // 
            Total.AutoSize = true;
            Total.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Total.Location = new Point(64, 284);
            Total.Name = "Total";
            Total.Size = new Size(49, 25);
            Total.TabIndex = 29;
            Total.Text = "Total";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(255, 128, 255);
            btnExit.Location = new Point(354, 345);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(96, 41);
            btnExit.TabIndex = 28;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Yellow;
            btnClear.Location = new Point(210, 345);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(105, 41);
            btnClear.TabIndex = 27;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnCalculate
            // 
            btnCalculate.BackColor = Color.FromArgb(128, 255, 128);
            btnCalculate.ForeColor = SystemColors.ControlText;
            btnCalculate.Location = new Point(64, 345);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(109, 41);
            btnCalculate.TabIndex = 26;
            btnCalculate.Text = "CALCULATE";
            btnCalculate.UseVisualStyleBackColor = false;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(119, 285);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(221, 27);
            txtTotal.TabIndex = 30;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(244, 233);
            label5.Name = "label5";
            label5.Size = new Size(53, 20);
            label5.TabIndex = 25;
            label5.Text = "R35.70";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(244, 186);
            label4.Name = "label4";
            label4.Size = new Size(53, 20);
            label4.TabIndex = 24;
            label4.Text = "R45.30";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(244, 145);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 23;
            label3.Text = "R18.50";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(244, 102);
            label2.Name = "label2";
            label2.Size = new Size(53, 20);
            label2.TabIndex = 22;
            label2.Text = "R75.00";
            // 
            // chkChips
            // 
            chkChips.AutoSize = true;
            chkChips.Location = new Point(57, 233);
            chkChips.Name = "chkChips";
            chkChips.Size = new Size(67, 24);
            chkChips.TabIndex = 21;
            chkChips.Text = "Chips";
            chkChips.UseVisualStyleBackColor = true;
            // 
            // chkBurger
            // 
            chkBurger.AutoSize = true;
            chkBurger.Location = new Point(57, 186);
            chkBurger.Name = "chkBurger";
            chkBurger.Size = new Size(75, 24);
            chkBurger.TabIndex = 20;
            chkBurger.Text = "Burger";
            chkBurger.UseVisualStyleBackColor = true;
            // 
            // chkDrink
            // 
            chkDrink.AutoSize = true;
            chkDrink.Location = new Point(57, 145);
            chkDrink.Name = "chkDrink";
            chkDrink.Size = new Size(66, 24);
            chkDrink.TabIndex = 19;
            chkDrink.Text = "Drink";
            chkDrink.UseVisualStyleBackColor = true;
            // 
            // chkPizza
            // 
            chkPizza.AutoSize = true;
            chkPizza.Location = new Point(57, 102);
            chkPizza.Name = "chkPizza";
            chkPizza.Size = new Size(65, 24);
            chkPizza.TabIndex = 18;
            chkPizza.Text = "Pizza";
            chkPizza.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(52, 32);
            label1.Name = "label1";
            label1.Size = new Size(299, 46);
            label1.TabIndex = 17;
            label1.Text = "Select Your Order";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1216, 450);
            Controls.Add(groupBox1);
            Controls.Add(Total);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotal);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(chkChips);
            Controls.Add(chkBurger);
            Controls.Add(chkDrink);
            Controls.Add(chkPizza);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private RadioButton rdoCash;
        private RadioButton rdoCard;
        private Label Total;
        private Button btnExit;
        private Button btnClear;
        private Button btnCalculate;
        private TextBox txtTotal;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private CheckBox chkChips;
        private CheckBox chkBurger;
        private CheckBox chkDrink;
        private CheckBox chkPizza;
        private Label label1;
    }
}
