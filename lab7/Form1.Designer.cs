namespace lab7;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label labelP1;
    private System.Windows.Forms.Label labelP2;
    private System.Windows.Forms.Label labelScore;
    private System.Windows.Forms.Label labelScoreP1;
    private System.Windows.Forms.Label labelScoreP2;
    private System.Windows.Forms.Button buttonReset;
    private System.Windows.Forms.Button buttonNewGame;
    private System.Windows.Forms.RadioButton radio3x3;
    private System.Windows.Forms.RadioButton radio10x10;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        labelP1 = new Label(); labelP2 = new Label();
        labelScore = new Label();
        labelScoreP1 = new Label(); labelScoreP2 = new Label();
        buttonReset = new Button(); buttonNewGame = new Button();
        radio3x3 = new RadioButton(); radio10x10 = new RadioButton();
        SuspendLayout();

        labelP1.AutoSize = true; labelP1.Location = new Point(40, 15);
        labelP1.Text = "Игрок 1";
        labelP1.Font = new Font("Segoe UI", 12F);

        labelScoreP1.AutoSize = true; labelScoreP1.Location = new Point(65, 35);
        labelScoreP1.Text = "0";
        labelScoreP1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        labelScore.AutoSize = true; labelScore.Location = new Point(230, 25);
        labelScore.Text = "Счёт";
        labelScore.Font = new Font("Segoe UI", 18F);

        labelP2.AutoSize = true; labelP2.Location = new Point(420, 15);
        labelP2.Text = "Игрок 2";
        labelP2.Font = new Font("Segoe UI", 12F);

        labelScoreP2.AutoSize = true; labelScoreP2.Location = new Point(445, 35);
        labelScoreP2.Text = "0";
        labelScoreP2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

        radio3x3.AutoSize = true; radio3x3.Location = new Point(20, 75);
        radio3x3.Text = "3×3"; radio3x3.Checked = true;
        radio3x3.CheckedChanged += radio_CheckedChanged;

        radio10x10.AutoSize = true; radio10x10.Location = new Point(80, 75);
        radio10x10.Text = "10×10 (5 в ряд)";
        radio10x10.CheckedChanged += radio_CheckedChanged;

        buttonReset.Location = new Point(60, 540);
        buttonReset.Size = new Size(140, 32);
        buttonReset.Text = "Сбросить счёт";
        buttonReset.Click += buttonReset_Click;

        buttonNewGame.Location = new Point(300, 540);
        buttonNewGame.Size = new Size(140, 32);
        buttonNewGame.Text = "Новая игра";
        buttonNewGame.Click += buttonNewGame_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(520, 590);
        Controls.AddRange(new Control[] {
            labelP1, labelScoreP1, labelScore, labelP2, labelScoreP2,
            radio3x3, radio10x10, buttonReset, buttonNewGame });
        DoubleBuffered = true;
        Text = "ЛР7 — Крестики-нолики";
        Paint += Form1_Paint;
        MouseClick += Form1_MouseClick;
        ResumeLayout(false);
        PerformLayout();
    }
}
