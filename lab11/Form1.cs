using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab11;

public partial class Form1 : Form
{
    private const string BASE = "https://restful-booker.herokuapp.com";
    private static readonly HttpClient Http = new HttpClient()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };
    private string token = "";

    public Form1()
    {
        InitializeComponent();
        Http.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private void loginButton_Click(object sender, EventArgs e)
    {
        loginButton.Enabled = false;
        statusLabel.Text = "Авторизация...";

        Task.Run(async () =>
        {
            try
            {
                string body = JsonSerializer.Serialize(
                    new { username = loginBox.Text, password = passwordBox.Text });
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var resp = await Http.PostAsync(BASE + "/auth", content);
                string json = await resp.Content.ReadAsStringAsync();
                var auth = JsonSerializer.Deserialize<AuthResponse>(json);

                if (auth == null || string.IsNullOrEmpty(auth.token) ||
                    auth.token == "Bad credentials")
                    throw new Exception("Неверный логин или пароль");

                token = auth.token;
                Invoke(new MethodInvoker(() =>
                {
                    statusLabel.Text = "Авторизован. Токен: " + token;
                    loadButton.Enabled = true;
                    loginBox.Enabled = false;
                    passwordBox.Enabled = false;
                }));
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(() =>
                {
                    statusLabel.Text = "Ошибка: " + ex.Message;
                    loginButton.Enabled = true;
                }));
            }
        });
    }

    private void loadButton_Click(object sender, EventArgs e)
    {
        loadButton.Enabled = false;
        listView.Items.Clear();
        statusLabel.Text = "Загрузка списка ID...";

        Task.Run(async () =>
        {
            try
            {
                string listJson = await Http.GetStringAsync(BASE + "/booking");
                var ids = JsonSerializer.Deserialize<List<BookingId>>(listJson);
                if (ids == null) return;

                Invoke(new MethodInvoker(() =>
                    statusLabel.Text = $"Найдено {ids.Count} ID. Загружаю..."));

                // Параллельно через Task.WhenAll
                var tasks = new List<Task<(int, Booking?)>>();
                for (int i = 0; i < Math.Min(30, ids.Count); i++)
                {
                    int id = ids[i].bookingid;
                    tasks.Add(FetchBooking(id));
                }
                var results = await Task.WhenAll(tasks);

                int shown = 0;
                foreach (var (id, b) in results)
                {
                    if (b == null) continue;
                    if (shown >= 10) break;
                    shown++;
                    Invoke(new MethodInvoker(() =>
                    {
                        var item = new ListViewItem(id.ToString());
                        item.SubItems.Add(b.firstname);
                        item.SubItems.Add(b.lastname);
                        item.SubItems.Add(b.totalprice + " руб.");
                        item.SubItems.Add(b.depositpaid ? "Да" : "Нет");
                        item.SubItems.Add(b.bookingdates?.checkin ?? "");
                        item.SubItems.Add(b.bookingdates?.checkout ?? "");
                        item.SubItems.Add(b.additionalneeds);
                        listView.Items.Add(item);
                    }));
                }

                Invoke(new MethodInvoker(() =>
                {
                    statusLabel.Text = $"Готово. Показано {shown} из {ids.Count} бронирований.";
                    loadButton.Enabled = true;
                }));
            }
            catch (Exception ex)
            {
                Invoke(new MethodInvoker(() =>
                {
                    statusLabel.Text = "Ошибка: " + ex.Message;
                    loadButton.Enabled = true;
                }));
            }
        });
    }

    private async Task<(int, Booking?)> FetchBooking(int id)
    {
        try
        {
            var resp = await Http.GetAsync($"{BASE}/booking/{id}");
            if (!resp.IsSuccessStatusCode) return (id, null);
            string json = await resp.Content.ReadAsStringAsync();
            if (json.TrimStart().StartsWith("<")) return (id, null);
            return (id, JsonSerializer.Deserialize<Booking>(json));
        }
        catch { return (id, null); }
    }
}

public class AuthResponse { public string token { get; set; } = ""; }
public class BookingId { public int bookingid { get; set; } }
public class BookingDates
{
    public string checkin { get; set; } = "";
    public string checkout { get; set; } = "";
}
public class Booking
{
    public string firstname { get; set; } = "";
    public string lastname { get; set; } = "";
    public int totalprice { get; set; }
    public bool depositpaid { get; set; }
    public BookingDates bookingdates { get; set; }
    public string additionalneeds { get; set; } = "";
}
