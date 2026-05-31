using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lab6;

public partial class Form1 : Form
{
    private delegate void NotifyHandler(string message);
    private NotifyHandler notify;

    private TaskManager manager = new TaskManager();

    public Form1()
    {
        InitializeComponent();

        comboBoxFilter.Items.AddRange(new[] {
            "Все задачи", "Выполненные", "Невыполненные", "Высокий приоритет (4-5)" });
        comboBoxFilter.SelectedIndex = 0;

        notify = LogToList;
        notify += UpdateStatus;

        manager.TaskChanged += (s, e) =>
            notify?.Invoke($"{e.Action}: {e.Task.Name}");

        UpdateStats();
    }

    private void buttonAdd_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(textBoxName.Text))
        {
            MessageBox.Show("Введите название задачи");
            return;
        }
        manager.Add(new TaskItem(textBoxName.Text, (int)numericPriority.Value));
        textBoxName.Clear();
        ApplyFilter();
        UpdateStats();
    }

    private void buttonDelete_Click(object sender, EventArgs e)
    {
        if (listBoxTasks.SelectedItem is TaskItem t)
        {
            manager.Remove(t);
            ApplyFilter();
            UpdateStats();
        }
    }

    private void buttonDone_Click(object sender, EventArgs e)
    {
        if (listBoxTasks.SelectedItem is TaskItem t)
        {
            manager.ToggleDone(t);
            ApplyFilter();
            UpdateStats();
        }
    }

    private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void checkBoxNotify_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBoxNotify.Checked)
        {
            notify = LogToList;
            notify += UpdateStatus;
        }
        else
            notify = null;
    }

    private void ApplyFilter()
    {
        Func<TaskItem, bool> filter = comboBoxFilter.SelectedIndex switch
        {
            1 => t => t.IsDone,
            2 => t => !t.IsDone,
            3 => t => t.Priority >= 4,
            _ => t => true,
        };

        var sorted = manager.Tasks
            .Where(filter)
            .OrderBy(t => t.IsDone)
            .ThenByDescending(t => t.Priority)
            .ToList();

        listBoxTasks.Items.Clear();
        foreach (var t in sorted) listBoxTasks.Items.Add(t);
    }

    private void UpdateStats()
    {
        Func<int> total = () => manager.Tasks.Count;
        Func<int> done = () => manager.Tasks.Count(t => t.IsDone);
        Action<string> show = msg => labelStats.Text = msg;
        show($"Всего: {total()} | Выполнено: {done()} | Осталось: {total() - done()}");
    }

    private void LogToList(string msg)
    {
        listBoxLog.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
    }

    private void UpdateStatus(string msg)
    {
        labelStatus.Text = msg;
    }
}

public class TaskItem
{
    public string Name { get; set; }
    public int Priority { get; set; }
    public bool IsDone { get; set; }
    public DateTime CreatedAt { get; set; }

    public TaskItem(string name, int priority)
    {
        Name = name; Priority = priority;
        IsDone = false; CreatedAt = DateTime.Now;
    }

    public override string ToString()
        => $"{(IsDone ? "[V]" : "[ ]")} [{Priority}] {Name}";
}

public class TaskEventArgs : EventArgs
{
    public TaskItem Task { get; }
    public string Action { get; }
    public TaskEventArgs(TaskItem t, string a) { Task = t; Action = a; }
}

public class TaskManager
{
    public List<TaskItem> Tasks { get; } = new();
    public event EventHandler<TaskEventArgs> TaskChanged;

    public void Add(TaskItem t)
    {
        Tasks.Add(t);
        TaskChanged?.Invoke(this, new TaskEventArgs(t, "Добавлена"));
    }

    public void Remove(TaskItem t)
    {
        Tasks.Remove(t);
        TaskChanged?.Invoke(this, new TaskEventArgs(t, "Удалена"));
    }

    public void ToggleDone(TaskItem t)
    {
        t.IsDone = !t.IsDone;
        TaskChanged?.Invoke(this, new TaskEventArgs(t, t.IsDone ? "Выполнена" : "Возвращена"));
    }
}
