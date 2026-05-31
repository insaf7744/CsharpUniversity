namespace lab10;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label labelTask;
    private System.Windows.Forms.Button buttonRun;
    private System.Windows.Forms.DataGridView gridResults;
    private System.Windows.Forms.Label labelStatus;
    private System.Windows.Forms.Label labelResult;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        labelTask = new Label(); buttonRun = new Button();
        gridResults = new DataGridView();
        labelStatus = new Label(); labelResult = new Label();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();

        labelTask.AutoSize = true; labelTask.Location = new Point(12, 15);
        labelTask.Text = "Вариант 8: числа-палиндромы (≤ 10 000 000), чей квадрат — тоже палиндром";
        labelTask.Font = new Font("Segoe UI", 10F);

        buttonRun.Location = new Point(12, 50); buttonRun.Size = new Size(200, 32);
        buttonRun.Text = "Запустить замеры";
        buttonRun.Click += buttonRun_Click;

        labelResult.AutoSize = true; labelResult.Location = new Point(230, 58);
        labelResult.Text = "";

        gridResults.Location = new Point(12, 100); gridResults.Size = new Size(640, 300);
        gridResults.AllowUserToAddRows = false;
        gridResults.RowHeadersVisible = false;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        labelStatus.AutoSize = true; labelStatus.Location = new Point(12, 410);
        labelStatus.Text = "Готово";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(670, 440);
        Controls.AddRange(new Control[] { labelTask, buttonRun, labelResult,
            gridResults, labelStatus });
        Text = "ЛР10 — Многопоточное программирование (TPL)";
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
