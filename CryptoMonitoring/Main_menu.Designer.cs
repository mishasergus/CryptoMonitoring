namespace CryptoMonitoring
{
    partial class Main_menu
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
            logo = new Button();
            balance = new Label();
            button1 = new Button();
            crypto_list_panel = new Panel();
            SuspendLayout();
            // 
            // logo
            // 
            logo.FlatStyle = FlatStyle.Popup;
            logo.Font = new Font("Showcard Gothic", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            logo.ForeColor = Color.Lime;
            logo.Image = Properties.Resources.banan_logo_img;
            logo.ImageAlign = ContentAlignment.MiddleLeft;
            logo.Location = new Point(12, 12);
            logo.Name = "logo";
            logo.Size = new Size(262, 103);
            logo.TabIndex = 3;
            logo.Text = "BANAN";
            logo.TextImageRelation = TextImageRelation.ImageBeforeText;
            logo.UseVisualStyleBackColor = false;
            // 
            // balance
            // 
            balance.AutoSize = true;
            balance.Font = new Font("Arial Rounded MT Bold", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            balance.ForeColor = Color.Lime;
            balance.Location = new Point(854, 54);
            balance.Name = "balance";
            balance.Size = new Size(31, 32);
            balance.TabIndex = 4;
            balance.Text = "0";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDarkDark;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.Lime;
            button1.Location = new Point(12, 150);
            button1.Name = "button1";
            button1.Size = new Size(945, 43);
            button1.TabIndex = 5;
            button1.Text = "+";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // crypto_list_panel
            // 
            crypto_list_panel.Location = new Point(12, 199);
            crypto_list_panel.Name = "crypto_list_panel";
            crypto_list_panel.Size = new Size(945, 284);
            crypto_list_panel.TabIndex = 6;
            // 
            // Main_menu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(969, 495);
            Controls.Add(crypto_list_panel);
            Controls.Add(button1);
            Controls.Add(balance);
            Controls.Add(logo);
            Name = "Main_menu";
            Text = "Main_menu";
            Load += Main_menu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button logo;
        private Label balance;
        private Button button1;
        private Panel crypto_list_panel;
    }
}