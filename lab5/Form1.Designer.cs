namespace lab5;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label labelInfo;
    private System.Windows.Forms.Button buttonCreate;
    private System.Windows.Forms.Button buttonSave;
    private System.Windows.Forms.Button buttonLoad;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.labelInfo = new System.Windows.Forms.Label();
        this.buttonCreate = new System.Windows.Forms.Button();
        this.buttonSave = new System.Windows.Forms.Button();
        this.buttonLoad = new System.Windows.Forms.Button();
        this.SuspendLayout();

        this.labelInfo.AutoSize = true;
        this.labelInfo.Location = new System.Drawing.Point(12, 9);
        this.labelInfo.Text = "Щёлкните по фигуре, чтобы узнать её параметры";
        this.labelInfo.Font = new System.Drawing.Font("Segoe UI", 10F);

        this.buttonCreate.Location = new System.Drawing.Point(12, 510);
        this.buttonCreate.Size = new System.Drawing.Size(120, 32);
        this.buttonCreate.Text = "Создать";
        this.buttonCreate.Click += new System.EventHandler(this.buttonCreate_Click);

        this.buttonSave.Location = new System.Drawing.Point(140, 510);
        this.buttonSave.Size = new System.Drawing.Size(120, 32);
        this.buttonSave.Text = "Сохранить";
        this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

        this.buttonLoad.Location = new System.Drawing.Point(268, 510);
        this.buttonLoad.Size = new System.Drawing.Size(120, 32);
        this.buttonLoad.Text = "Загрузить";
        this.buttonLoad.Click += new System.EventHandler(this.buttonLoad_Click);

        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 560);
        this.Controls.Add(this.labelInfo);
        this.Controls.Add(this.buttonCreate);
        this.Controls.Add(this.buttonSave);
        this.Controls.Add(this.buttonLoad);
        this.DoubleBuffered = true;
        this.Text = "ЛР5 — Наследование и полиморфизм";
        this.Paint += new System.Windows.Forms.PaintEventHandler(this.Form1_Paint);
        this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseClick);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
