namespace lab11;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TextBox loginBox;
    private System.Windows.Forms.TextBox passwordBox;
    private System.Windows.Forms.Button loginButton;
    private System.Windows.Forms.Button loadButton;
    private System.Windows.Forms.Label statusLabel;
    private System.Windows.Forms.ListView listView;
    private System.Windows.Forms.Label labelLogin;
    private System.Windows.Forms.Label labelPassword;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        loginBox = new TextBox(); passwordBox = new TextBox();
        loginButton = new Button(); loadButton = new Button();
        statusLabel = new Label(); listView = new ListView();
        labelLogin = new Label(); labelPassword = new Label();
        SuspendLayout();

        labelLogin.AutoSize = true; labelLogin.Location = new Point(12, 15);
        labelLogin.Text = "Логин:";

        loginBox.Location = new Point(60, 12); loginBox.Size = new Size(140, 23);
        loginBox.Text = "admin";

        labelPassword.AutoSize = true; labelPassword.Location = new Point(220, 15);
        labelPassword.Text = "Пароль:";

        passwordBox.Location = new Point(280, 12); passwordBox.Size = new Size(140, 23);
        passwordBox.PasswordChar = '*'; passwordBox.Text = "password123";

        loginButton.Location = new Point(430, 11); loginButton.Size = new Size(80, 25);
        loginButton.Text = "Войти"; loginButton.Click += loginButton_Click;

        loadButton.Location = new Point(520, 11); loadButton.Size = new Size(140, 25);
        loadButton.Text = "Загрузить"; loadButton.Enabled = false;
        loadButton.Click += loadButton_Click;

        statusLabel.AutoSize = true; statusLabel.Location = new Point(12, 45);
        statusLabel.Text = "Готово";

        listView.Location = new Point(12, 70); listView.Size = new Size(960, 480);
        listView.View = View.Details; listView.FullRowSelect = true;
        listView.GridLines = true;
        listView.Columns.Add("ID", 50);
        listView.Columns.Add("Имя", 100);
        listView.Columns.Add("Фамилия", 100);
        listView.Columns.Add("Цена", 80);
        listView.Columns.Add("Депозит", 70);
        listView.Columns.Add("Заезд", 100);
        listView.Columns.Add("Выезд", 100);
        listView.Columns.Add("Доп. пожелания", 200);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(990, 570);
        Controls.AddRange(new Control[] { labelLogin, loginBox, labelPassword,
            passwordBox, loginButton, loadButton, statusLabel, listView });
        Text = "ЛР11 — Просмотр бронирований (REST API)";
        ResumeLayout(false);
        PerformLayout();
    }
}
