using System;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab9;

public partial class Form1 : Form
{
    private const string HOST = "235.5.5.1";
    private const int PORT = 8001;
    private const int TTL = 20;

    private UdpClient client;
    private IPAddress groupAddress = IPAddress.Parse(HOST);
    private bool alive = false;
    private string userName = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void loginButton_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(userNameTextBox.Text))
        {
            MessageBox.Show("Введите имя пользователя");
            return;
        }
        userName = userNameTextBox.Text.Trim();
        try
        {
            Socket socket = new Socket(AddressFamily.InterNetwork,
                SocketType.Dgram, ProtocolType.Udp);
            socket.SetSocketOption(SocketOptionLevel.Socket,
                SocketOptionName.ReuseAddress, true);
            socket.Bind(new IPEndPoint(IPAddress.Any, PORT));
            client = new UdpClient { Client = socket };

            IPAddress localIp = GetLocalIPv4();
            socket.SetSocketOption(SocketOptionLevel.IP,
                SocketOptionName.MulticastInterface, localIp.GetAddressBytes());
            client.JoinMulticastGroup(groupAddress, localIp);

            alive = true;
            Task.Run((Action)ReceiveMessages);

            SendSystem($"{userName} вошёл на доску объявлений");

            loginButton.Enabled = false;
            userNameTextBox.Enabled = false;
            logoutButton.Enabled = true;
            publishButton.Enabled = true;
            labelStatus.Text = "Подключён";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка входа: " + ex.Message);
        }
    }

    private void logoutButton_Click(object sender, EventArgs e)
    {
        if (!alive || client == null) return;
        SendSystem($"{userName} покинул доску объявлений");
        alive = false;
        System.Threading.Thread.Sleep(200);
        client.DropMulticastGroup(groupAddress);
        client.Close();

        loginButton.Enabled = true;
        userNameTextBox.Enabled = true;
        logoutButton.Enabled = false;
        publishButton.Enabled = false;
        labelStatus.Text = "Отключён";
    }

    private void publishButton_Click(object sender, EventArgs e)
    {
        if (!alive || client == null) return;
        if (string.IsNullOrWhiteSpace(titleTextBox.Text) ||
            string.IsNullOrWhiteSpace(priceTextBox.Text)) return;

        // Упаковываем поля через '|'
        string packed = string.Join("|", "AD", userName, titleTextBox.Text, priceTextBox.Text);
        byte[] data = Encoding.Unicode.GetBytes(packed);
        client.Send(data, data.Length, HOST, PORT);

        titleTextBox.Clear();
        priceTextBox.Clear();
    }

    private void SendSystem(string text)
    {
        if (!alive || client == null) return;
        string packed = string.Join("|", "SYS", text);
        byte[] data = Encoding.Unicode.GetBytes(packed);
        client.Send(data, data.Length, HOST, PORT);
    }

    private void ReceiveMessages()
    {
        if (client == null) return;
        try
        {
            while (alive)
            {
                IPEndPoint remoteIp = null;
                byte[] data = client.Receive(ref remoteIp);
                string packed = Encoding.Unicode.GetString(data);
                string[] parts = packed.Split('|');
                string display;
                if (parts[0] == "AD" && parts.Length >= 4)
                    display = $"[{DateTime.Now:HH:mm:ss}] {parts[1]}: {parts[2]} — {parts[3]} руб.";
                else if (parts[0] == "SYS")
                    display = $"[{DateTime.Now:HH:mm:ss}] → {parts[1]}";
                else continue;

                Invoke(new MethodInvoker(() => adsListBox.Items.Insert(0, display)));
            }
        }
        catch (ObjectDisposedException) { if (!alive) return; throw; }
        catch (SocketException) { if (!alive) return; throw; }
    }

    private IPAddress GetLocalIPv4()
    {
        foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
        {
            if (ni.OperationalStatus != OperationalStatus.Up) continue;
            if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;
            foreach (var addr in ni.GetIPProperties().UnicastAddresses)
                if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    return addr.Address;
        }
        return IPAddress.Loopback;
    }

    private void Form1_FormClosing(object sender, FormClosingEventArgs e)
    {
        if (alive) logoutButton_Click(sender, EventArgs.Empty);
    }
}
