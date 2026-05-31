using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace lab8;

public partial class Form1 : Form
{
    private List<NewsItem> news = new List<NewsItem>();
    private const string DB_PATH = "news.db";

    public Form1()
    {
        InitializeComponent();
        InitDb();
    }

    private void InitDb()
    {
        if (!File.Exists(DB_PATH))
        {
            SQLiteConnection.CreateFile(DB_PATH);
            using var conn = new SQLiteConnection($"Data Source={DB_PATH}");
            conn.Open();
            string sql = @"CREATE TABLE news (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                title TEXT, description TEXT, link TEXT, pubDate TEXT)";
            new SQLiteCommand(sql, conn).ExecuteNonQuery();
        }
    }

    private void buttonLoad_Click(object sender, EventArgs e)
    {
        try
        {
            labelStatus.Text = "Загрузка...";
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(textBoxUrl.Text);
            req.Timeout = 10000;
            HttpWebResponse resp = (HttpWebResponse)req.GetResponse();
            Stream stream = resp.GetResponseStream();
            StreamReader reader = new StreamReader(stream);
            string xml = reader.ReadToEnd();
            reader.Close(); resp.Close();

            textBoxRaw.Text = xml;
            ParseXml(xml);
            labelStatus.Text = $"Загружено новостей: {news.Count}";
        }
        catch (Exception ex)
        {
            labelStatus.Text = "Ошибка: " + ex.Message;
        }
    }

    private void ParseXml(string xml)
    {
        news.Clear();
        listBoxNews.Items.Clear();

        XmlDocument doc = new XmlDocument();
        doc.LoadXml(xml);

        XmlNodeList items = doc.GetElementsByTagName("item");
        foreach (XmlNode item in items)
        {
            NewsItem n = new NewsItem();
            foreach (XmlNode ch in item.ChildNodes)
            {
                if (ch.Name == "title") n.Title = ch.InnerText;
                else if (ch.Name == "description") n.Description = ch.InnerText;
                else if (ch.Name == "link") n.Link = ch.InnerText;
                else if (ch.Name == "pubDate") n.PubDate = ch.InnerText;
            }
            news.Add(n);
            listBoxNews.Items.Add(n.Title);
        }
    }

    private void buttonSaveDb_Click(object sender, EventArgs e)
    {
        using var conn = new SQLiteConnection($"Data Source={DB_PATH}");
        conn.Open();

        new SQLiteCommand("DELETE FROM news", conn).ExecuteNonQuery();

        using var tr = conn.BeginTransaction();
        foreach (var n in news)
        {
            var cmd = new SQLiteCommand(
                "INSERT INTO news (title, description, link, pubDate) VALUES (@t, @d, @l, @p)", conn);
            cmd.Parameters.AddWithValue("@t", n.Title);
            cmd.Parameters.AddWithValue("@d", n.Description);
            cmd.Parameters.AddWithValue("@l", n.Link);
            cmd.Parameters.AddWithValue("@p", n.PubDate);
            cmd.ExecuteNonQuery();
        }
        tr.Commit();
        labelStatus.Text = $"Записано в БД: {news.Count} новостей";
    }

    private void buttonReadDb_Click(object sender, EventArgs e)
    {
        using var conn = new SQLiteConnection($"Data Source={DB_PATH}");
        conn.Open();
        var cmd = new SQLiteCommand("SELECT title, pubDate, link FROM news", conn);
        var reader = cmd.ExecuteReader();
        StringBuilder sb = new StringBuilder();
        int count = 0;
        while (reader.Read())
        {
            count++;
            sb.AppendLine($"[{reader["pubDate"]}] {reader["title"]}");
            sb.AppendLine($"    {reader["link"]}");
        }
        textBoxDb.Text = sb.ToString();
        labelStatus.Text = $"Прочитано из БД: {count} новостей";
    }
}

public class NewsItem
{
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Link { get; set; } = "";
    public string PubDate { get; set; } = "";
}
