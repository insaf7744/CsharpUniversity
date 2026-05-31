namespace lab8;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TextBox textBoxUrl;
    private System.Windows.Forms.Button buttonLoad;
    private System.Windows.Forms.TextBox textBoxRaw;
    private System.Windows.Forms.ListBox listBoxNews;
    private System.Windows.Forms.Button buttonSaveDb;
    private System.Windows.Forms.Button buttonReadDb;
    private System.Windows.Forms.TextBox textBoxDb;
    private System.Windows.Forms.Label labelUrl;
    private System.Windows.Forms.Label labelRaw;
    private System.Windows.Forms.Label labelNews;
    private System.Windows.Forms.Label labelDb;
    private System.Windows.Forms.Label labelStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        textBoxUrl = new TextBox(); buttonLoad = new Button();
        textBoxRaw = new TextBox(); listBoxNews = new ListBox();
        buttonSaveDb = new Button(); buttonReadDb = new Button();
        textBoxDb = new TextBox(); labelUrl = new Label();
        labelRaw = new Label(); labelNews = new Label();
        labelDb = new Label(); labelStatus = new Label();
        SuspendLayout();

        labelUrl.AutoSize = true; labelUrl.Location = new Point(12, 15);
        labelUrl.Text = "URL RSS-ленты:";

        textBoxUrl.Location = new Point(120, 12); textBoxUrl.Size = new Size(450, 23);
        textBoxUrl.Text = "https://lenta.ru/rss/news";

        buttonLoad.Location = new Point(580, 11); buttonLoad.Size = new Size(180, 25);
        buttonLoad.Text = "Загрузить ленту"; buttonLoad.Click += buttonLoad_Click;

        labelRaw.AutoSize = true; labelRaw.Location = new Point(12, 45);
        labelRaw.Text = "Содержимое ленты (XML):";

        textBoxRaw.Location = new Point(12, 65); textBoxRaw.Size = new Size(370, 200);
        textBoxRaw.Multiline = true; textBoxRaw.ScrollBars = ScrollBars.Vertical;
        textBoxRaw.ReadOnly = true; textBoxRaw.Font = new Font("Consolas", 9F);

        labelNews.AutoSize = true; labelNews.Location = new Point(400, 45);
        labelNews.Text = "Разобранные новости:";

        listBoxNews.Location = new Point(400, 65); listBoxNews.Size = new Size(360, 200);

        buttonSaveDb.Location = new Point(12, 280); buttonSaveDb.Size = new Size(180, 30);
        buttonSaveDb.Text = "Записать в БД"; buttonSaveDb.Click += buttonSaveDb_Click;

        buttonReadDb.Location = new Point(200, 280); buttonReadDb.Size = new Size(180, 30);
        buttonReadDb.Text = "Считать из БД"; buttonReadDb.Click += buttonReadDb_Click;

        labelDb.AutoSize = true; labelDb.Location = new Point(12, 320);
        labelDb.Text = "Содержимое БД:";

        textBoxDb.Location = new Point(12, 340); textBoxDb.Size = new Size(748, 180);
        textBoxDb.Multiline = true; textBoxDb.ScrollBars = ScrollBars.Vertical;
        textBoxDb.ReadOnly = true;

        labelStatus.AutoSize = true; labelStatus.Location = new Point(12, 530);
        labelStatus.Text = "Готово";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(780, 560);
        Controls.AddRange(new Control[] { labelUrl, textBoxUrl, buttonLoad,
            labelRaw, textBoxRaw, labelNews, listBoxNews, buttonSaveDb,
            buttonReadDb, labelDb, textBoxDb, labelStatus });
        Text = "ЛР8 — HTTP, XML и БД";
        ResumeLayout(false);
        PerformLayout();
    }
}
