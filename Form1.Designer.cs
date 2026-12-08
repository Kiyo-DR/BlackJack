namespace BlackJack
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button button1;
        private Button button2;
        private Label labelTitle;
        private Label labelPlayerScore;
        private Label labelDealerScore;
        private Label labelStatus;
        private Panel panelMoney;
        private Label labelMoneyTitle;
        private Label labelBalance;
        private Label labelBet;
        private Button buttonChip5;
        private Button buttonChip10;
        private Button buttonChip20;
        private Button buttonChip50;
        private Button buttonChip100;
        private Button buttonClearBet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            button1 = new Button();
            button2 = new Button();
            labelTitle = new Label();
            labelPlayerScore = new Label();
            labelDealerScore = new Label();
            labelStatus = new Label();
            panelMoney = new Panel();
            labelMoneyTitle = new Label();
            labelBalance = new Label();
            labelBet = new Label();
            buttonChip5 = new Button();
            buttonChip10 = new Button();
            buttonChip20 = new Button();
            buttonChip50 = new Button();
            buttonChip100 = new Button();
            buttonClearBet = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panelMoney.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.FromArgb(10, 72, 51);
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(46, 307);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(1054, 232);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.FromArgb(10, 72, 51);
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Location = new Point(245, 90);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(860, 150);
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(433, 579);
            button1.Name = "button1";
            button1.Size = new Size(120, 42);
            button1.TabIndex = 0;
            button1.Text = "Deal";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(592, 579);
            button2.Name = "button2";
            button2.Size = new Size(120, 42);
            button2.TabIndex = 1;
            button2.Text = "Stand";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // labelTitle
            // 
            labelTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(255, 9);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(850, 44);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "BLACKJACK";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Click += labelTitle_Click;
            // 
            // labelPlayerScore
            // 
            labelPlayerScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelPlayerScore.ForeColor = Color.White;
            labelPlayerScore.Location = new Point(255, 276);
            labelPlayerScore.Name = "labelPlayerScore";
            labelPlayerScore.Size = new Size(400, 28);
            labelPlayerScore.TabIndex = 3;
            labelPlayerScore.Text = "Player total:";
            // 
            // labelDealerScore
            // 
            labelDealerScore.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelDealerScore.ForeColor = Color.White;
            labelDealerScore.ImageAlign = ContentAlignment.MiddleRight;
            labelDealerScore.Location = new Point(705, 59);
            labelDealerScore.Name = "labelDealerScore";
            labelDealerScore.RightToLeft = RightToLeft.Yes;
            labelDealerScore.Size = new Size(400, 28);
            labelDealerScore.TabIndex = 4;
            labelDealerScore.Text = "Dealer Total:";
            labelDealerScore.Click += labelDealerScore_Click;
            // 
            // labelStatus
            // 
            labelStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelStatus.ForeColor = Color.White;
            labelStatus.Location = new Point(250, 542);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(850, 34);
            labelStatus.TabIndex = 5;
            labelStatus.Text = "Place your bet with the chips, then click Deal.";
            labelStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelMoney
            // 
            panelMoney.BackColor = Color.FromArgb(10, 72, 51);
            panelMoney.BorderStyle = BorderStyle.FixedSingle;
            panelMoney.Controls.Add(labelMoneyTitle);
            panelMoney.Controls.Add(labelBalance);
            panelMoney.Controls.Add(labelBet);
            panelMoney.Location = new Point(12, 20);
            panelMoney.Name = "panelMoney";
            panelMoney.Size = new Size(190, 220);
            panelMoney.TabIndex = 8;
            // 
            // labelMoneyTitle
            // 
            labelMoneyTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelMoneyTitle.ForeColor = Color.White;
            labelMoneyTitle.Location = new Point(15, 18);
            labelMoneyTitle.Name = "labelMoneyTitle";
            labelMoneyTitle.Size = new Size(155, 34);
            labelMoneyTitle.TabIndex = 0;
            labelMoneyTitle.Text = "MONEY";
            labelMoneyTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelBalance
            // 
            labelBalance.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelBalance.ForeColor = Color.Gold;
            labelBalance.Location = new Point(15, 70);
            labelBalance.Name = "labelBalance";
            labelBalance.Size = new Size(155, 45);
            labelBalance.TabIndex = 1;
            labelBalance.Text = "$500";
            labelBalance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelBet
            // 
            labelBet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelBet.ForeColor = Color.White;
            labelBet.Location = new Point(15, 140);
            labelBet.Name = "labelBet";
            labelBet.Size = new Size(155, 28);
            labelBet.TabIndex = 2;
            labelBet.Text = "Bet: $0";
            labelBet.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonChip5
            // 
            buttonChip5.BackColor = Color.FromArgb(18, 91, 65);
            buttonChip5.FlatStyle = FlatStyle.Flat;
            buttonChip5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonChip5.ForeColor = Color.White;
            buttonChip5.Location = new Point(46, 576);
            buttonChip5.Name = "buttonChip5";
            buttonChip5.Size = new Size(58, 58);
            buttonChip5.TabIndex = 9;
            buttonChip5.Tag = "5";
            buttonChip5.Text = "5";
            buttonChip5.UseVisualStyleBackColor = false;
            buttonChip5.Click += Chip_Click;
            // 
            // buttonChip10
            // 
            buttonChip10.BackColor = Color.FromArgb(18, 91, 65);
            buttonChip10.FlatStyle = FlatStyle.Flat;
            buttonChip10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonChip10.ForeColor = Color.White;
            buttonChip10.Location = new Point(112, 576);
            buttonChip10.Name = "buttonChip10";
            buttonChip10.Size = new Size(58, 58);
            buttonChip10.TabIndex = 10;
            buttonChip10.Tag = "10";
            buttonChip10.Text = "10";
            buttonChip10.UseVisualStyleBackColor = false;
            buttonChip10.Click += Chip_Click;
            // 
            // buttonChip20
            // 
            buttonChip20.BackColor = Color.FromArgb(18, 91, 65);
            buttonChip20.FlatStyle = FlatStyle.Flat;
            buttonChip20.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonChip20.ForeColor = Color.White;
            buttonChip20.Location = new Point(178, 576);
            buttonChip20.Name = "buttonChip20";
            buttonChip20.Size = new Size(58, 58);
            buttonChip20.TabIndex = 11;
            buttonChip20.Tag = "20";
            buttonChip20.Text = "20";
            buttonChip20.UseVisualStyleBackColor = false;
            buttonChip20.Click += Chip_Click;
            // 
            // buttonChip50
            // 
            buttonChip50.BackColor = Color.FromArgb(18, 91, 65);
            buttonChip50.FlatStyle = FlatStyle.Flat;
            buttonChip50.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonChip50.ForeColor = Color.White;
            buttonChip50.Location = new Point(244, 576);
            buttonChip50.Name = "buttonChip50";
            buttonChip50.Size = new Size(58, 58);
            buttonChip50.TabIndex = 12;
            buttonChip50.Tag = "50";
            buttonChip50.Text = "50";
            buttonChip50.UseVisualStyleBackColor = false;
            buttonChip50.Click += Chip_Click;
            // 
            // buttonChip100
            // 
            buttonChip100.BackColor = Color.FromArgb(18, 91, 65);
            buttonChip100.FlatStyle = FlatStyle.Flat;
            buttonChip100.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonChip100.ForeColor = Color.White;
            buttonChip100.Location = new Point(310, 576);
            buttonChip100.Name = "buttonChip100";
            buttonChip100.Size = new Size(58, 58);
            buttonChip100.TabIndex = 13;
            buttonChip100.Tag = "100";
            buttonChip100.Text = "100";
            buttonChip100.UseVisualStyleBackColor = false;
            buttonChip100.Click += Chip_Click;
            // 
            // buttonClearBet
            // 
            buttonClearBet.Location = new Point(751, 579);
            buttonClearBet.Name = "buttonClearBet";
            buttonClearBet.Size = new Size(120, 42);
            buttonClearBet.TabIndex = 14;
            buttonClearBet.Text = "Clear Bet";
            buttonClearBet.UseVisualStyleBackColor = true;
            buttonClearBet.Click += buttonClearBet_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 91, 65);
            ClientSize = new Size(1134, 661);
            Controls.Add(buttonClearBet);
            Controls.Add(buttonChip100);
            Controls.Add(buttonChip50);
            Controls.Add(buttonChip20);
            Controls.Add(buttonChip10);
            Controls.Add(buttonChip5);
            Controls.Add(panelMoney);
            Controls.Add(labelStatus);
            Controls.Add(labelDealerScore);
            Controls.Add(labelPlayerScore);
            Controls.Add(labelTitle);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            MinimumSize = new Size(1150, 700);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Blackjack";
            Load += Form1_Load_1;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panelMoney.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
