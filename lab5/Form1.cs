using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace lab5;

public partial class Form1 : Form
{
    private List<Shape> shapes = new List<Shape>();
    private Random rnd = new Random();
    private Shape selected = null;

    public Form1()
    {
        InitializeComponent();
        CreateRandomShapes(8);
    }

    private void CreateRandomShapes(int count)
    {
        shapes.Clear();
        Color[] palette = { Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple };
        for (int i = 0; i < count; i++)
        {
            int type = rnd.Next(3);
            int x = rnd.Next(60, 700);
            int y = rnd.Next(60, 430);
            int size = rnd.Next(40, 90);
            Color color = palette[rnd.Next(palette.Length)];
            Shape s;
            if (type == 0) s = new MySquare(x, y, color, size);
            else if (type == 1) s = new MyCircle(x, y, color, size);
            else s = new MyTriangle(x, y, color, size);
            shapes.Add(s);
        }
        Invalidate();
    }

    private void Form1_Paint(object sender, PaintEventArgs e)
    {
        foreach (Shape s in shapes) s.Draw(e.Graphics, s == selected);
        if (selected != null)
        {
            string text = $"{selected.Name}: площадь = {selected.Area():F2}";
            e.Graphics.DrawString(text, new Font("Segoe UI", 11, FontStyle.Bold),
                Brushes.Black, selected.X - 50, selected.Y + selected.Size / 2 + 6);
        }
    }

    private void Form1_MouseClick(object sender, MouseEventArgs e)
    {
        selected = null;
        for (int i = shapes.Count - 1; i >= 0; i--)
        {
            if (shapes[i].Contains(e.X, e.Y))
            {
                selected = shapes[i];
                labelInfo.Text = $"{selected.Name}, площадь = {selected.Area():F2}";
                break;
            }
        }
        Invalidate();
    }

    private void buttonCreate_Click(object sender, EventArgs e) => CreateRandomShapes(8);

    private void buttonSave_Click(object sender, EventArgs e)
    {
        using StreamWriter sw = new StreamWriter("shapes.txt");
        foreach (Shape s in shapes) sw.WriteLine(s.Serialize());
        MessageBox.Show($"Сохранено {shapes.Count} фигур");
    }

    private void buttonLoad_Click(object sender, EventArgs e)
    {
        if (!File.Exists("shapes.txt")) { MessageBox.Show("Файл не найден"); return; }
        shapes.Clear();
        foreach (string line in File.ReadAllLines("shapes.txt"))
        {
            string[] p = line.Split(';');
            int x = int.Parse(p[1]), y = int.Parse(p[2]);
            Color c = Color.FromName(p[3]);
            int sz = int.Parse(p[4]);
            if (p[0] == "Квадрат") shapes.Add(new MySquare(x, y, c, sz));
            else if (p[0] == "Круг") shapes.Add(new MyCircle(x, y, c, sz));
            else shapes.Add(new MyTriangle(x, y, c, sz));
        }
        Invalidate();
    }
}

public abstract class Shape
{
    public int X { get; set; }
    public int Y { get; set; }
    public Color Color { get; set; }
    public int Size { get; set; }
    public string Name { get; protected set; } = "";

    protected Shape(int x, int y, Color color, int size)
    {
        X = x; Y = y; Color = color; Size = size;
    }

    public abstract void Draw(Graphics g, bool highlighted);
    public abstract double Area();
    public abstract bool Contains(int px, int py);

    public string Serialize() => $"{Name};{X};{Y};{Color.Name};{Size}";
}

public class MySquare : Shape
{
    public MySquare(int x, int y, Color c, int s) : base(x, y, c, s) { Name = "Квадрат"; }

    public override void Draw(Graphics g, bool hl)
    {
        Pen pen = new Pen(Color, hl ? 5 : 2);
        g.DrawRectangle(pen, X - Size / 2, Y - Size / 2, Size, Size);
    }

    public override double Area() => Size * Size;
    public override bool Contains(int px, int py)
        => Math.Abs(px - X) <= Size / 2 && Math.Abs(py - Y) <= Size / 2;
}

public class MyCircle : Shape
{
    public MyCircle(int x, int y, Color c, int s) : base(x, y, c, s) { Name = "Круг"; }

    public override void Draw(Graphics g, bool hl)
    {
        Pen pen = new Pen(Color, hl ? 5 : 2);
        g.DrawEllipse(pen, X - Size / 2, Y - Size / 2, Size, Size);
    }

    public override double Area() => Math.PI * (Size / 2.0) * (Size / 2.0);
    public override bool Contains(int px, int py)
    {
        double r = Size / 2.0;
        return (px - X) * (px - X) + (py - Y) * (py - Y) <= r * r;
    }
}

public class MyTriangle : Shape
{
    public MyTriangle(int x, int y, Color c, int s) : base(x, y, c, s) { Name = "Треугольник"; }

    public override void Draw(Graphics g, bool hl)
    {
        Pen pen = new Pen(Color, hl ? 5 : 2);
        Point[] pts = {
            new Point(X, Y - Size / 2),
            new Point(X - Size / 2, Y + Size / 2),
            new Point(X + Size / 2, Y + Size / 2)
        };
        g.DrawPolygon(pen, pts);
    }

    public override double Area() => 0.5 * Size * Size;
    public override bool Contains(int px, int py)
        => Math.Abs(px - X) <= Size / 2 && Math.Abs(py - Y) <= Size / 2;
}
