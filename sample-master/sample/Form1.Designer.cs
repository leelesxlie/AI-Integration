namespace sample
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
            txtprompt = new TextBox();
            btnask = new Button();
            flpChat = new FlowLayoutPanel();
            lblloading = new Label();
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            btnNewChat = new Button();
            button2 = new Button();
            button3 = new Button();
            label3 = new Label();
            lstChats = new ListBox();
            panel2 = new Panel();
            label6 = new Label();
            pictureBox2 = new PictureBox();
            label5 = new Label();
            label4 = new Label();
            pictureBox1 = new PictureBox();
            label7 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtprompt
            // 
            txtprompt.BackColor = Color.FloralWhite;
            txtprompt.BorderStyle = BorderStyle.FixedSingle;
            txtprompt.Location = new Point(32, 568);
            txtprompt.Multiline = true;
            txtprompt.Name = "txtprompt";
            txtprompt.Size = new Size(736, 89);
            txtprompt.TabIndex = 0;
            txtprompt.TextChanged += txtprompt_TextChanged;
            // 
            // btnask
            // 
            btnask.BackColor = Color.MidnightBlue;
            btnask.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnask.ForeColor = SystemColors.Info;
            btnask.Location = new Point(652, 617);
            btnask.Name = "btnask";
            btnask.Size = new Size(94, 29);
            btnask.TabIndex = 1;
            btnask.Text = "Ask";
            btnask.UseVisualStyleBackColor = false;
            btnask.Click += btnask_Click;
            // 
            // flpChat
            // 
            flpChat.AutoScroll = true;
            flpChat.BackColor = Color.Ivory;
            flpChat.BackgroundImageLayout = ImageLayout.None;
            flpChat.BorderStyle = BorderStyle.FixedSingle;
            flpChat.FlowDirection = FlowDirection.TopDown;
            flpChat.Location = new Point(32, 48);
            flpChat.Name = "flpChat";
            flpChat.Padding = new Padding(10, 10, 10, 25);
            flpChat.Size = new Size(736, 499);
            flpChat.TabIndex = 2;
            flpChat.WrapContents = false;
            flpChat.Paint += flpChat_Paint;
            // 
            // lblloading
            // 
            lblloading.AutoSize = true;
            lblloading.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblloading.ForeColor = Color.MidnightBlue;
            lblloading.Location = new Point(606, 12);
            lblloading.Name = "lblloading";
            lblloading.Size = new Size(160, 23);
            lblloading.TabIndex = 3;
            lblloading.Text = "JelieAI is loading...";
            lblloading.Click += lblloading_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(flpChat);
            panel1.Controls.Add(btnask);
            panel1.Controls.Add(lblloading);
            panel1.Controls.Add(txtprompt);
            panel1.Location = new Point(330, 28);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 697);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Harlow Solid Italic", 13.8F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(74, 22);
            label1.Name = "label1";
            label1.Size = new Size(98, 29);
            label1.TabIndex = 5;
            label1.Text = "JelieAI";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(77, 51);
            label2.Name = "label2";
            label2.Size = new Size(62, 17);
            label2.TabIndex = 6;
            label2.Text = "Assistant";
            label2.Click += label2_Click;
            // 
            // btnNewChat
            // 
            btnNewChat.BackColor = Color.Beige;
            btnNewChat.FlatAppearance.BorderColor = Color.Beige;
            btnNewChat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNewChat.ForeColor = Color.MidnightBlue;
            btnNewChat.Location = new Point(21, 101);
            btnNewChat.Name = "btnNewChat";
            btnNewChat.Size = new Size(295, 44);
            btnNewChat.TabIndex = 7;
            btnNewChat.Text = "+ New Chat";
            btnNewChat.UseVisualStyleBackColor = false;
            btnNewChat.Click += btnNewChat_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Beige;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.MidnightBlue;
            button2.Location = new Point(21, 151);
            button2.Name = "button2";
            button2.Size = new Size(295, 44);
            button2.TabIndex = 8;
            button2.Text = "Save Prompts";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.BackColor = Color.Beige;
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.MidnightBlue;
            button3.Location = new Point(21, 201);
            button3.Name = "button3";
            button3.Size = new Size(295, 44);
            button3.TabIndex = 9;
            button3.Text = "Settings";
            button3.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(19, 278);
            label3.Name = "label3";
            label3.Size = new Size(160, 20);
            label3.TabIndex = 10;
            label3.Text = "Recent Conversations";
            label3.Click += label3_Click;
            // 
            // lstChats
            // 
            lstChats.BackColor = Color.MidnightBlue;
            lstChats.BorderStyle = BorderStyle.FixedSingle;
            lstChats.DrawMode = DrawMode.OwnerDrawFixed;
            lstChats.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lstChats.ForeColor = Color.White;
            lstChats.FormattingEnabled = true;
            lstChats.ItemHeight = 28;
            lstChats.Location = new Point(21, 302);
            lstChats.Margin = new Padding(10);
            lstChats.Name = "lstChats";
            lstChats.Size = new Size(295, 338);
            lstChats.TabIndex = 11;
            lstChats.DrawItem += lstChats_DrawItem;
            lstChats.SelectedIndexChanged += lstChats_SelectedIndexChanged;
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(label6);
            panel2.Controls.Add(pictureBox2);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(21, 665);
            panel2.Name = "panel2";
            panel2.Size = new Size(295, 60);
            panel2.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(251, 15);
            label6.Name = "label6";
            label6.Size = new Size(22, 23);
            label6.TabIndex = 3;
            label6.Text = ">";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.user;
            pictureBox2.Location = new Point(12, 10);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(46, 40);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 2;
            pictureBox2.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(64, 30);
            label5.Name = "label5";
            label5.Size = new Size(62, 17);
            label5.TabIndex = 1;
            label5.Text = "Free plan";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(64, 11);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 0;
            label4.Text = "User ";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = Properties.Resources.robot_PNG18;
            pictureBox1.Location = new Point(21, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(50, 46);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.LightSlateGray;
            label7.Location = new Point(201, 668);
            label7.Name = "label7";
            label7.Size = new Size(423, 17);
            label7.TabIndex = 4;
            label7.Text = "JelieAI may make mistakes. Consider checking important information.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.MidnightBlue;
            ClientSize = new Size(1153, 743);
            Controls.Add(pictureBox1);
            Controls.Add(panel2);
            Controls.Add(lstChats);
            Controls.Add(label3);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnNewChat);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JelieAI Assistant";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtprompt;
        private Button btnask;
        private FlowLayoutPanel flpChat;
        private Label lblloading;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Button btnNewChat;
        private Button button2;
        private Button button3;
        private Label label3;
        private ListBox lstChats;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Label label4;
        private PictureBox pictureBox2;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
