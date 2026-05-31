namespace lab9;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TextBox userNameTextBox;
    private System.Windows.Forms.Button loginButton;
    private System.Windows.Forms.Button logoutButton;
    private System.Windows.Forms.TextBox titleTextBox;
    private System.Windows.Forms.TextBox priceTextBox;
    private System.Windows.Forms.Button publishButton;
    private System.Windows.Forms.ListBox adsListBox;
    private System.Windows.Forms.Label labelUser;
    private System.Windows.Forms.Label labelTitle;
    private System.Windows.Forms.Label labelPrice;
    private System.Windows.Forms.Label labelAds;
    private System.Windows.Forms.Label labelStatus;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        userNameTextBox = new TextBox();
        loginButton = new Button(); logoutButton = new Button();
        titleTextBox = new TextBox(); priceTextBox = new TextBox();
        publishButton = new Button(); adsListBox = new ListBox();
        labelUser = new Label(); labelTitle = new Label();
        labelPrice = new Label(); labelAds = new Label();
        labelStatus = new Label();
        SuspendLayout();

        labelUser.AutoSize = true; labelUser.Location = new Point(12, 15);
        labelUser.Text = "Имя пользователя:";

        userNameTextBox.Location = new Point(135, 12); userNameTextBox.Size = new Size(200, 23);

        loginButton.Location = new Point(345, 11); loginButton.Size = new Size(80, 25);
        loginButton.Text = "Войти"; loginButton.Click += loginButton_Click;

        logoutButton.Location = new Point(435, 11); logoutButton.Size = new Size(80, 25);
        logoutButton.Text = "Выйти"; logoutButton.Enabled = false;
        logoutButton.Click += logoutButton_Click;

        labelTitle.AutoSize = true; labelTitle.Location = new Point(12, 50);
        labelTitle.Text = "Заголовок:";

        titleTextBox.Location = new Point(135, 47); titleTextBox.Size = new Size(200, 23);

        labelPrice.AutoSize = true; labelPrice.Location = new Point(355, 50);
        labelPrice.Text = "Цена:";

        priceTextBox.Location = new Point(400, 47); priceTextBox.Size = new Size(80, 23);

        publishButton.Location = new Point(495, 46); publishButton.Size = new Size(140, 25);
        publishButton.Text = "Опубликовать"; publishButton.Enabled = false;
        publishButton.Click += publishButton_Click;

        labelAds.AutoSize = true; labelAds.Location = new Point(12, 85);
        labelAds.Text = "Объявления и события:";

        adsListBox.Location = new Point(12, 105); adsListBox.Size = new Size(640, 300);

        labelStatus.AutoSize = true; labelStatus.Location = new Point(12, 415);
        labelStatus.Text = "Готово";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(670, 445);
        Controls.AddRange(new Control[] { labelUser, userNameTextBox, loginButton,
            logoutButton, labelTitle, titleTextBox, labelPrice, priceTextBox,
            publishButton, labelAds, adsListBox, labelStatus });
        Text = "ЛР9 — Доска объявлений (UDP multicast)";
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }
}
