namespace lab6;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.TextBox textBoxName;
    private System.Windows.Forms.NumericUpDown numericPriority;
    private System.Windows.Forms.Button buttonAdd;
    private System.Windows.Forms.ComboBox comboBoxFilter;
    private System.Windows.Forms.ListBox listBoxTasks;
    private System.Windows.Forms.ListBox listBoxLog;
    private System.Windows.Forms.Button buttonDelete;
    private System.Windows.Forms.Button buttonDone;
    private System.Windows.Forms.Label labelStats;
    private System.Windows.Forms.Label labelStatus;
    private System.Windows.Forms.CheckBox checkBoxNotify;
    private System.Windows.Forms.Label labelName;
    private System.Windows.Forms.Label labelPriority;
    private System.Windows.Forms.Label labelFilter;
    private System.Windows.Forms.Label labelTasks;
    private System.Windows.Forms.Label labelLog;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        textBoxName = new TextBox();
        numericPriority = new NumericUpDown();
        buttonAdd = new Button();
        comboBoxFilter = new ComboBox();
        listBoxTasks = new ListBox();
        listBoxLog = new ListBox();
        buttonDelete = new Button();
        buttonDone = new Button();
        labelStats = new Label();
        labelStatus = new Label();
        checkBoxNotify = new CheckBox();
        labelName = new Label();
        labelPriority = new Label();
        labelFilter = new Label();
        labelTasks = new Label();
        labelLog = new Label();
        SuspendLayout();

        labelName.AutoSize = true;
        labelName.Location = new Point(12, 15);
        labelName.Text = "Название задачи:";

        textBoxName.Location = new Point(135, 12);
        textBoxName.Size = new Size(250, 23);

        labelPriority.AutoSize = true;
        labelPriority.Location = new Point(12, 45);
        labelPriority.Text = "Приоритет:";

        numericPriority.Location = new Point(135, 42);
        numericPriority.Size = new Size(60, 23);
        numericPriority.Minimum = 1; numericPriority.Maximum = 5; numericPriority.Value = 3;

        buttonAdd.Location = new Point(210, 41);
        buttonAdd.Size = new Size(100, 25);
        buttonAdd.Text = "Добавить";
        buttonAdd.Click += buttonAdd_Click;

        labelFilter.AutoSize = true;
        labelFilter.Location = new Point(420, 15);
        labelFilter.Text = "Фильтр:";

        comboBoxFilter.Location = new Point(480, 12);
        comboBoxFilter.Size = new Size(170, 23);
        comboBoxFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;

        buttonDelete.Location = new Point(420, 41);
        buttonDelete.Size = new Size(80, 25);
        buttonDelete.Text = "Удалить";
        buttonDelete.Click += buttonDelete_Click;

        buttonDone.Location = new Point(510, 41);
        buttonDone.Size = new Size(140, 25);
        buttonDone.Text = "Выполнено";
        buttonDone.Click += buttonDone_Click;

        labelTasks.AutoSize = true;
        labelTasks.Location = new Point(12, 80);
        labelTasks.Text = "Список задач:";

        listBoxTasks.Location = new Point(12, 100);
        listBoxTasks.Size = new Size(400, 260);

        labelLog.AutoSize = true;
        labelLog.Location = new Point(420, 80);
        labelLog.Text = "Журнал событий:";

        listBoxLog.Location = new Point(420, 100);
        listBoxLog.Size = new Size(360, 260);

        checkBoxNotify.AutoSize = true;
        checkBoxNotify.Location = new Point(12, 370);
        checkBoxNotify.Text = "Включить уведомления";
        checkBoxNotify.Checked = true;
        checkBoxNotify.CheckedChanged += checkBoxNotify_CheckedChanged;

        labelStats.AutoSize = true;
        labelStats.Location = new Point(220, 372);
        labelStats.Text = "Всего: 0 | Выполнено: 0 | Осталось: 0";

        labelStatus.AutoSize = true;
        labelStatus.Location = new Point(12, 400);
        labelStatus.Text = "Готово";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 430);
        Controls.AddRange(new Control[] { labelName, textBoxName, labelPriority,
            numericPriority, buttonAdd, labelFilter, comboBoxFilter,
            buttonDelete, buttonDone, labelTasks, listBoxTasks, labelLog,
            listBoxLog, checkBoxNotify, labelStats, labelStatus });
        Text = "ЛР6 — Менеджер задач";
        ResumeLayout(false);
        PerformLayout();
    }
}
